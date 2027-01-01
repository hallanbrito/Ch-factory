# STATUS

> Regra: este arquivo é atualizado na mesma PR de cada entrega integrada. Ele descreve o que está provado, não o que está planejado. Planejamento vive no [ROADMAP.md](ROADMAP.md).

**Última atualização:** 01/01/2027 — Marco 1 (esqueleto executável) implementado na branch `feat/marco1-esqueleto`, aguardando gate humano na Draft PR da issue #3. Ainda **não** está na `main`.

## O que está integrado

- Documentação inicial completa e ADRs 001–005, LICENSE *All Rights Reserved*, label `etapa`.
- **Marco 1 (nesta PR):** monólito modular .NET 10 (Minimal API) com assemblies `Projects` e `Requirements` (entidades/`DbContext` `internal`), host só em `127.0.0.1:5080`, EF Core/SQLite em WAL com migração inicial versionada por módulo (Cliente, Projeto, Requisito/Resposta, Evento por módulo).
- RF-01: cadastrar, editar e arquivar Cliente e Projeto (objetivo em uma frase, repositório `owner/repo` opcional validado).
- RF-02: cadastrar perguntas, registrar respostas e listar pendentes (`perguntado`), sem apagar registros.
- UI Angular fina (standalone + signals) operando RF-01/RF-02, servida pelo host após o build.
- Um comando para subir (`run.sh`/`run.ps1`) e um para testar (`test.sh`/`test.ps1`); versões fixadas em `global.json` (.NET) e `.nvmrc`/`engines` (Node).
- Testes xUnit de integração com SQLite temporário e migrações reais + teste do frontend, provados localmente (evidências na PR).

## Limites reais (o que ainda NÃO existe)

- **CI ainda não provado:** o workflow `.github/workflows/ci.yml` está pronto, mas a escrita dele pela integração do GitHub é recusada; falta o upload manual do arquivo pelo engenheiro e o primeiro check verde. Por isso o item de CI do Marco 1 no ROADMAP segue desmarcado.
- Sem formulário público do cliente, sem questionamento guiado, sem etapas/DAG, sem despacho para IA CLI, sem medição de cota (Marcos 2–5).
- Sem autenticação (painel só em loopback, por decisão) e sem deploy.
- Nenhum runtime de IA foi homologado; capacidades e cotas citadas são hipóteses a verificar na fatia correspondente.

## Próximo passo

Gate humano da Draft PR do Marco 1 (issue #3): revisar, subir o `.github/workflows/ci.yml` manualmente, confirmar o CI verde e mergear. Depois, abrir a primeira fatia do Marco 2 (formulário do cliente em listener separado, com ADR-006).
