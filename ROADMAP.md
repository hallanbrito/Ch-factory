# ROADMAP

Marcos por **critério de aceite**, sem datas prometidas. Só a próxima fatia vira issue; o resto é intenção ordenada. Ideias fora desta lista vivem em [docs/backlog.md](docs/backlog.md).

## Marco 0 — Fundação documental ✅

- [x] Documentação inicial completa e ADRs 001–004 aceitos.
- [x] Templates de issue de etapa e de PR no repositório.

## Marco 1 — A fábrica como projeto 1 (esqueleto executável)

Primeira fatia de código. Critérios de aceite:

- [x] Monólito modular sobe localmente com um comando, com SQLite criado por migração.
- [x] É possível cadastrar um Cliente e um Projeto (o primeiro cadastro é a própria fábrica).
- [x] É possível registrar requisitos/respostas de um projeto e ver o que falta responder.
- [ ] Testes automatizados rodam em CI com um único runner. (Workflow pronto em `.github/workflows/ci.yml`; falta o upload manual do arquivo e o primeiro check verde — ver STATUS.md.)
- [x] STATUS.md atualizado na mesma PR.

## Marco 2 — Requisitos de verdade (formulário + questionamento)

- [ ] Cliente preenche formulário por link compartilhável, sem conta, em listener separado do painel (topologia em ADR-006).
- [ ] Questionamento guiado sem IA (checklist + heurísticas + curadoria) aponta lacunas/ambiguidades e gera perguntas de retorno.
- [ ] Critério explícito de "requisitos completos o bastante" com aceite do engenheiro e aceite do cliente registrado pelo engenheiro.

## Marco 3 — Etapas de entrega

- [ ] Requisitos aprovados viram plano de etapas com dependências (DAG), ordem e critério de aceite por etapa.
- [ ] Cada etapa pode virar issue no GitHub do projeto, vinculada nos dois sentidos.

## Marco 4 — Execução por IA CLI sob controle

- [ ] Disparar e parar uma etapa num runtime de IA CLI local, com logs ao vivo e workspace/branch por execução.
- [ ] Execução interrompida (crash, cancelamento) é retomável ou encerrada de forma explícita, nunca fantasma.
- [ ] PR resultante vinculada à etapa e à execução, com evidências.

## Marco 5 — Cota e histórico

- [ ] Painel de cota/uso por runtime: o que é mensurável é medido; o que não é, aparece como "desconhecido".
- [ ] Linha do tempo por repositório: commits, PRs mergeadas/abertas e issues, sincronizada com o GitHub.
- [ ] Visão de futuro: etapas restantes × concluídas até o objetivo do projeto.

## Depois

Somente após o Marco 5 em uso real: avaliar itens do backlog (segundo runtime simultâneo, colaboração, integrações novas) — um por vez, como fatia.
