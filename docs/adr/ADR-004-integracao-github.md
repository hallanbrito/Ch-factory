# ADR-004 — Integração com o GitHub

**Estado:** aceito em 29/12/2026.

## Contexto

O GitHub é onde o código, as issues e os PRs dos projetos vivem. A fábrica precisa ler histórico (commits, PRs, merges, issues), criar issue a partir de etapa e vincular PRs — sem virar dona do repositório nem fazer merge pelo engenheiro. No CHDevFlow, a dependência de snapshot manual e do Project como "banco" foi fonte de fragilidade.

## Decisão

- Integração pela **API oficial do GitHub**, com o **menor escopo** que atenda aos repositórios dos projetos.
- A fábrica é fonte do estado do processo (requisitos, etapas, execuções, cota); o GitHub é fonte do histórico de código. Sincronização é registrada com data — dado velho aparece como velho, nunca como atual.
- Vínculos guardam owner/repo/número/URL; conteúdo não é copiado para dentro da fábrica além do necessário para a linha do tempo.
- **Merge nunca é feito pela fábrica.** Nem deploy. Gates humanos são inegociáveis ([06-SEGURANCA.md](../06-SEGURANCA.md)).

## Consequências

Histórico e futuro por repositório (RF-13/RF-14) sem depender de snapshot manual, e sem a fábrica virar um segundo GitHub. Limites de taxa da API são tratados como estado visível (última sincronização), não como erro silencioso.
