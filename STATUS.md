# STATUS

> Regra: este arquivo é atualizado na mesma PR de cada entrega integrada. Ele descreve o que está provado, não o que está planejado. Planejamento vive no [ROADMAP.md](ROADMAP.md).

**Última atualização:** 01/01/2027 — stack definida (ADR-005), licença de portfólio e higiene do repositório concluídas.

## O que está integrado

- Documentação inicial completa: visão, produto, requisitos do MVP, arquitetura, modelo de dados, contrato de runtime de IA, segurança, fluxo de trabalho, plano de testes, ADRs 001–005, templates de issue (etapa) e de PR.
- Decisão registrada de reaproveitar conceitos do CHDevFlow sem herdar seu código nem sua estrutura (ADR-001).
- Refinamento pós-revisão (01/01/2027): painel nunca exposto e formulário em listener separado; fábrica é quem faz push/abre Draft PR e runtime nunca recebe credencial do GitHub; questionamento do M2 sem IA (checklist + heurísticas); aceite do cliente registrado pelo engenheiro no MVP; inconsistências entre documentos corrigidas.
- Stack técnica fechada em [ADR-005](docs/adr/ADR-005-stack-dotnet-angular.md): C# / .NET 10 (ASP.NET Core Minimal API, monólito modular), SQLite em modo WAL via EF Core, Angular como UI fina e `xUnit`.
- Higiene do repositório concluída: label `etapa` criada, descrição configurada e [LICENSE](LICENSE) explícita (*All Rights Reserved* para portfólio público).

## Limites reais (o que ainda NÃO existe)

- **Sem código.** Nenhuma funcionalidade descrita nos documentos está implementada.
- Sem formulário de cliente, sem questionamento guiado, sem painel, sem despacho para IA CLI, sem medição de cota.
- Stack e persistência são decisões documentadas (ADR-002 e ADR-005), ainda não validadas por implementação.
- Nenhum runtime de IA foi homologado neste repositório; capacidades e cotas citadas são hipóteses a verificar na fatia correspondente.

## Próximo passo

Abrir a Issue da **Fatia 1** do [ROADMAP.md](ROADMAP.md) usando o template `.github/ISSUE_TEMPLATE/etapa.yml`: a fábrica como projeto 1 de si mesma — esqueleto executável mínimo (.NET 10 + EF Core/SQLite + Angular fino + CI `xUnit`) capaz de cadastrar Cliente/Projeto, registrar requisitos e mostrar o que falta responder.
