# ADR-001 — Reuso do CHDevFlow: conceitos sim, código não

**Estado:** aceito em 29/12/2026.

## Contexto

O CHDevFlow (399 commits, 68 issues, 60 PRs entre out–nov/2026) provou conceitos valiosos — fatia verificável com gate humano, STATUS vivo, despacho de missão para IA pela UI com cancelamento, DAG de dependências — mas travou: governança/segurança consumiram ~70% do esforço antes de uso real, não havia persistência nem cliente no fluxo, e a transição para "fábrica" (branch `factory/v2`) nunca pousou. Um estudo somente-leitura completo fundamenta esta decisão.

## Decisão

O Ch-factory é um repositório novo que **reaproveita conceitos e lições, não código nem estrutura**:

Reaproveitado:
- Etapa como fatia verificável com objetivo, escopo, exclusões, critério de aceite e evidências (evolução da Fatia W).
- STATUS.md vivo, atualizado na mesma PR; honestidade de estado ("desconhecido" explícito, inclusive para cota).
- DAG de dependências com validação fail-closed.
- Despacho/cancelamento/decisão humana como fluxo central de execução.
- Runtime fake para testes; contratos estritos entre fábrica e IA.
- Backlog em lista única; só a próxima fatia vira issue.

Descartado:
- Código e estrutura de três pacotes + scripts com fronteiras borradas.
- Estado em JSON/snapshot/Project sem banco de dados.
- Acoplamento a ferramentas nomeadas; manifesto manual; códigos internos sem glossário.
- Linha de custódia/atestação antes de existir produto em uso.

## Consequências

Começamos do zero em código, mas não em aprendizado. O CHDevFlow permanece como referência histórica, sem manutenção. Se um trecho dele um dia for portado, será por fatia, com teste e registro em ADR novo (ADR aceito não se edita).
