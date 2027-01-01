# 03 — Arquitetura

Decisões de fundo estão nos ADRs; este documento descreve a forma pretendida. No Marco 1 estão implementados os módulos `Projects` e `Requirements` como assemblies separados (`src/Modules/`), o host Minimal API (`src/ChFactory.Api`, só `127.0.0.1`) e a UI Angular fina (`frontend/`). Os demais módulos ainda não existem (ver [STATUS.md](../STATUS.md)).

## Forma geral

**Monólito modular local-first** (ADR-002): uma aplicação, módulos com fronteiras explícitas, um banco SQLite, interface web local. Sem microsserviços, sem três pacotes com fronteiras borradas — foi um dos erros do CHDevFlow.

```
┌────────────────────────────────────────────────────┐
│ Interface web local (engenheiro)  │ Formulário     │
│                                   │ público (link) │
├────────────────────────────────────────────────────┤
│ Módulos                                            │
│  clientes/projetos │ requisitos/questionamento     │
│  etapas (DAG)      │ execuções/runtimes            │
│  cota/consumo      │ histórico GitHub              │
├────────────────────────────────────────────────────┤
│ SQLite (estado)    │ Eventos internos (registro)   │
├────────────────────────────────────────────────────┤
│ Adapters: GitHub API │ Runtimes IA CLI (sandbox)   │
└────────────────────────────────────────────────────┘
```

## Módulos e fronteiras

- **clientes/projetos** — cadastro e objetivo do projeto. Não conhece IA e não chama a API do GitHub; guarda apenas a referência opcional de repositório (owner/repo).
- **requisitos** — formulário, respostas, rodadas de questionamento, completude. Não conhece execução. No M2 o questionamento é checklist + heurísticas determinísticas com curadoria do engenheiro, sem IA (RF-04).
- **etapas** — plano de entrega e DAG de dependências; validação de ciclo/órfã fail-closed (herança do Control Center do CHDevFlow).
- **execuções/runtimes** — dispara/para/retoma execuções pelo contrato de [05-CONTRATO-RUNTIME-IA.md](05-CONTRATO-RUNTIME-IA.md); cada runtime é um adapter.
- **cota/consumo** — registra consumo por execução e agrega por runtime; "desconhecido" é valor válido.
- **histórico GitHub** — sincroniza commits/PRs/issues por repositório e projeta o futuro (etapas restantes).

Regra de fronteira: módulos se falam por serviços internos e eventos registrados; nenhum módulo acessa a tabela de outro diretamente. Adapter externo (GitHub, runtime) nunca vaza tipo próprio para dentro do domínio.

## Interface e formulário público

Dois listeners separados, sempre: o painel do engenheiro escuta só em `127.0.0.1` e **nunca é exposto**; o formulário do cliente roda em porta própria e só é exposto sob demanda (túnel temporário ou LAN/presencial), porque sem isso o cliente remoto não alcança o link — e expor a mesma porta exporia o painel sem login. A topologia fina (túnel × relay) é decisão do M2, registrada em ADR-006 antes de o formulário entrar.

## Persistência

SQLite desde o dia 1 (ADR-002), com migrações versionadas. Backup com o app aberto usa `VACUUM INTO`/Online Backup — copiar só o arquivo `.db` em modo WAL pode gerar backup inconsistente. Estado não vive em JSON solto, snapshot manual nem só no GitHub — outro erro do CHDevFlow que não se repete. GitHub é integração e fonte do histórico de código; a fábrica é fonte do estado do processo (requisitos, etapas, execuções, cota).

## Eventos

Toda transição importante (resposta recebida, etapa aprovada, execução disparada/parada, PR vinculada, aceite) gera um evento registrado com data, ator (engenheiro, cliente, runtime, sistema) e referência. É a base da linha do tempo do projeto e da auditoria — sem virar um sistema de custódia antes de existir produto.

## Integração GitHub

Via API oficial, com o menor escopo possível (ADR-004): ler histórico, criar issue a partir de etapa, vincular PR. Merge nunca é feito pela fábrica.

## Sandbox de execução

Runtime de IA executa isolado conforme ADR-003 e [06-SEGURANCA.md](06-SEGURANCA.md): workspace próprio por execução, limites de recurso, rede conforme política da etapa, cleanup em cancelamento/timeout.

## O que deliberadamente não há

Fila distribuída, cache externo, autenticação multiusuário, API pública. Se um dia forem necessários, entram como fatia com ADR próprio — não como pré-requisito.
## Persistência por módulo (decisão da Fatia 1)

Cada módulo tem seu próprio `DbContext` no **mesmo arquivo SQLite**, com tabelas prefixadas pelo módulo (`projetos_*`, `requisitos_*`) e histórico de migrações separado (`__EFMigrationsHistory_Projects`, `__EFMigrationsHistory_Requirements`). Entidades e `DbContext` são `internal`; módulos se falam só por contratos públicos (ex.: `IProjectCatalog`, pelo qual `Requirements` valida o projeto sem tocar nas tabelas de `Projects` — o vínculo `Requisito.ProjetoId` é lógico, sem FK física entre módulos). `Evento` existe por módulo (`projetos_eventos`, `requisitos_eventos`), sem tabela compartilhada.
