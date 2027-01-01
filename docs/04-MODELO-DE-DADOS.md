# 04 — Modelo de dados

Entidades conceituais do MVP. O esquema físico (SQLite) nasce na Fatia 1 e este documento é atualizado na mesma PR que o mudar.

## Entidades

**Cliente** — quem encomenda. Campos: nome, contato, observações, criado_em, arquivado_em.

**Projeto** — um app em construção. Pertence a um Cliente. Campos: nome, objetivo (uma frase), repositório GitHub (owner/repo, opcional), estado, criado_em.

**Requisito/Resposta** — item do levantamento. Pertence a um Projeto. Campos: pergunta, resposta, origem (formulário, rodada de questionamento, engenheiro), estado, criado_em, respondido_em.

**Etapa** — fatia de entrega. Pertence a um Projeto. Campos: título, objetivo, escopo, exclusões, critério de aceite, estado, perfil de execução, baseline (branch/commit de partida), issue GitHub vinculada (opcional), ordem sugerida. Dependências entre etapas formam o DAG.

**Execução** — uma tentativa de realizar uma Etapa. Campos: etapa, tipo de executor (`runtime` ou `manual`), runtime (opcional; vazio em execução manual do engenheiro), branch, workspace, estado, início/fim, motivo do encerramento, PR resultante (opcional), logs/evidências.

**Runtime/IA** — uma IA CLI instalada e configurada. Campos: nome de exibição, perfil de trabalho que atende, comando/adapter, capacidades declaradas, limites conhecidos.

**Cota/Consumo** — registro de uso. Pertence a uma Execução e a um Runtime. Campos: tipo (tokens, chamadas, tempo, créditos), quantidade ou `desconhecido`, janela de reset quando conhecida, medido_em.

**Evidência** — prova vinculada a uma Etapa, com execução opcional: resultado de testes, link de PR, screenshot, nota de revisão, aceite do cliente. Assim etapa manual e aceite também têm evidência.

**Evento** — registro imutável de transição: entidade, tipo, ator, data, detalhes mínimos.

## Relacionamentos

```
Cliente 1─N Projeto 1─N Requisito/Resposta
                │
                ├─N Etapa N─N Etapa (dependências, DAG)
                │     │
                │     ├─N Evidência (execução opcional)
                │     └─N Execução N─0..1 Runtime
                │              └─N Cota/Consumo
                └─N Evento
```

## Estados

- **Projeto:** `levantamento → plano_aprovado → em_construcao → entregue` (ou `arquivado`).
- **Requisito:** `perguntado → respondido → aprovado` ou `lacuna_aceita`.
- **Etapa:** `planejada → pronta → em_execucao → em_revisao → aceita` (ou `bloqueada`, `cancelada`). Etapa só fica `pronta` quando suas dependências estão `aceitas`.
- **Execução:** `disparada → rodando → concluida | cancelada | falhou | interrompida`. Estado terminal é sempre explícito, com motivo.

## Regras

- Nenhuma entidade é apagada de verdade no fluxo normal: arquiva-se/cancela-se, para o histórico continuar contando a história. Exceção LGPD: a pedido do titular, dados pessoais são anonimizados/redigidos, preservando o esqueleto histórico e um evento de exclusão.
- Consumo desconhecido grava-se como desconhecido — nunca como zero.
- Vínculos com GitHub guardam owner/repo/número/URL; o conteúdo continua no GitHub.
- Dados pessoais do cliente: só o necessário para o projeto, conforme [06-SEGURANCA.md](06-SEGURANCA.md).
## Esquema físico do Marco 1 (implementado)

SQLite (WAL), um arquivo, `DbContext` por módulo com migrações versionadas próprias:

| Tabela | Módulo | Observação |
|---|---|---|
| `projetos_clientes` | Projects | Cliente; arquivamento em `ArquivadoEm`, sem exclusão |
| `projetos_projetos` | Projects | Projeto; FK para `projetos_clientes` (mesmo módulo), `Estado` inicial `levantamento` |
| `projetos_eventos` | Projects | Evento de auditoria do módulo |
| `requisitos_requisitos` | Requirements | Requisito/Resposta; `ProjetoId` é vínculo lógico (sem FK entre módulos), `Estado` inicial `perguntado` |
| `requisitos_eventos` | Requirements | Evento de auditoria do módulo |

Históricos de migração separados: `__EFMigrationsHistory_Projects` e `__EFMigrationsHistory_Requirements`. IDs são GUIDs; datas `DateTimeOffset` em UTC.
