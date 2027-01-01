# STATUS

> Regra: este arquivo é atualizado na mesma PR de cada entrega integrada. Ele descreve o que está provado, não o que está planejado. Planejamento vive no [ROADMAP.md](ROADMAP.md).

**Última atualização:** 01/01/2027 — fundação documental publicada e refinada após revisão integral da documentação.

## O que está integrado

- Documentação inicial completa: visão, produto, requisitos do MVP, arquitetura, modelo de dados, contrato de runtime de IA, segurança, fluxo de trabalho, plano de testes, ADRs 001–004, templates de issue (etapa) e de PR.
- Decisão registrada de reaproveitar conceitos do CHDevFlow sem herdar seu código nem sua estrutura (ADR-001).
- Refinamento pós-revisão (01/01/2027): painel nunca exposto e formulário em listener separado; fábrica é quem faz push/abre Draft PR e runtime nunca recebe credencial do GitHub; questionamento do M2 sem IA (checklist + heurísticas); aceite do cliente registrado pelo engenheiro no MVP; inconsistências entre documentos corrigidas.

## Limites reais (o que ainda NÃO existe)

- **Sem código.** Nenhuma funcionalidade descrita nos documentos está implementada.
- Sem formulário de cliente, sem questionamento guiado, sem painel, sem despacho para IA CLI, sem medição de cota.
- Stack e persistência são decisões documentadas (ADR-002), ainda não validadas por implementação.
- Nenhum runtime de IA foi homologado neste repositório; capacidades e cotas citadas são hipóteses a verificar na fatia correspondente.

## Próximo passo

Fechar a stack em ADR-005 (linguagem/framework, SQLite, runner único de testes) e então abrir a Fatia 1 do [ROADMAP.md](ROADMAP.md): a fábrica como projeto 1 de si mesma — esqueleto executável mínimo capaz de cadastrar um projeto e registrar requisitos. Pendências de higiene do repositório: criar a label `etapa` e decidir licença/privacidade do repo público.
