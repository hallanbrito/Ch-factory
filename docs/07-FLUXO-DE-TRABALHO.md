# 07 — Fluxo de trabalho

Como o trabalho nasce, roda e termina — na fábrica e neste repositório. Herda a Fatia W do CHDevFlow, sem a burocracia que a sufocou.

## A etapa (fatia)

Toda unidade de trabalho é uma **etapa**: fatia vertical verificável com objetivo, escopo, exclusões, dependências, critério de aceite e evidências exigidas. Etapa grande demais se divide; etapa sem critério de aceite não nasce. O template está em `.github/ISSUE_TEMPLATE/etapa.yml`.

## Ciclo

1. **Planejar** — etapa entra no plano do projeto (DAG de dependências).
2. **Pronta** — dependências aceitas; baseline registrado (branch/commit de partida).
3. **Executar** — engenheiro dispara para um runtime de IA ou executa manualmente; logs e consumo registrados.
4. **Revisar** — PR com evidências; engenheiro revisa. Ajuste volta para execução, não para conversa solta.
5. **Aceitar** — merge por decisão humana; aceite do cliente quando a etapa é entrega visível; STATUS do projeto atualizado.

## Regras anti-erro-do-passado

- **Só a próxima fatia vira issue.** Ideias futuras vivem em [backlog.md](backlog.md) — uma lista, sem exceção. (No CHDevFlow, 22 issues de futuro nasceram num dia e morreram 11 dias depois.)
- **Branch/PR esquecida vira decisão.** Draft sem movimento além do limite combinado é integrado, fechado ou replanejado explicitamente — nunca apodrece em silêncio.
- **STATUS na mesma PR.** Entrega que não atualiza o STATUS não está entregue.
- **Evidência antes de declaração.** "Funciona" exige teste, log ou demonstração registrados; sem evidência, o estado é "não provado".
- **Governança proporcional.** Processo novo só entra se uma fatia real doeu sem ele.

## Definição de pronto (etapa)

- [ ] Critério de aceite demonstrado com evidência.
- [ ] Testes relevantes passando em CI.
- [ ] Documentação afetada atualizada na mesma PR.
- [ ] STATUS.md atualizado.
- [ ] Consumo/cota da execução registrado (ou "desconhecido" explícito).
