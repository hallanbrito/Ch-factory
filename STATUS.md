# STATUS

> Regra: este arquivo é atualizado na mesma PR de cada entrega integrada. Ele descreve o que está provado, não o que está planejado. Planejamento vive no [ROADMAP.md](ROADMAP.md).

**Última atualização:** 29/12/2026 — fundação documental.

## O que está integrado

- Documentação inicial completa: visão, produto, requisitos do MVP, arquitetura, modelo de dados, contrato de runtime de IA, segurança, fluxo de trabalho, plano de testes, ADRs 001–004, templates de issue (etapa) e de PR.
- Decisão registrada de reaproveitar conceitos do CHDevFlow sem herdar seu código nem sua estrutura (ADR-001).

## Limites reais (o que ainda NÃO existe)

- **Sem código.** Nenhuma funcionalidade descrita nos documentos está implementada.
- Sem formulário de cliente, sem questionamento guiado, sem painel, sem despacho para IA CLI, sem medição de cota.
- Stack e persistência são decisões documentadas (ADR-002), ainda não validadas por implementação.
- Nenhum runtime de IA foi homologado neste repositório; capacidades e cotas citadas são hipóteses a verificar na fatia correspondente.

## Próximo passo

Fatia 1 do [ROADMAP.md](ROADMAP.md): a fábrica como projeto 1 de si mesma — esqueleto executável mínimo (monólito modular + SQLite) capaz de cadastrar um projeto e registrar requisitos, para então preencher o "formulário" da própria fábrica e gerar suas etapas. A issue dessa fatia é a próxima a ser criada, a partir do template de etapa.
