# ADR-003 — Isolamento e runtimes de IA

**Estado:** aceito em 29/12/2026.

## Contexto

A fábrica dispara IAs CLI que editam código na máquina do engenheiro. No CHDevFlow, o despacho foi provado em laboratório (PR #123) e houve prova de sandbox Docker com controles fortes (PR #128, nunca integrada). Ao mesmo tempo, endurecimento infinito antes do uso real foi o que travou o projeto. É preciso isolamento real sem paralisia.

## Decisão

- Cada execução roda em **workspace e branch próprios**, com limites de tempo e recurso, rede conforme política da etapa (padrão restrita) e cleanup em cancelamento/timeout.
- O nível de isolamento (processo contido × container) é proporcional ao runtime e à etapa, declarado pelo adapter e visível ao engenheiro antes de disparar. A prova da [PR #128 do CHDevFlow](https://github.com/hallanbrito/CHDevFlow/pull/128) é a referência de controles quando container for usado: imagem com digest fixado, não-root, cap-drop, testes negativos. Rede: `none` para modelos locais e para rodar testes; runtime de IA na nuvem tem saída restrita só para a API do provedor dele — nunca rede aberta.
- Runtime só é "suportado" após execução real de ponta a ponta registrada; antes, "experimental" (ver [05-CONTRATO-RUNTIME-IA.md](../05-CONTRATO-RUNTIME-IA.md)).
- Cancelamento é operação de primeira classe: parar precisa funcionar sempre, mesmo com runtime travado.

## Consequências

Segurança verificável por testes negativos, sem exigir a fortaleza completa antes da primeira fatia útil. Etapas mais sensíveis podem exigir isolamento mais forte por política explícita.
