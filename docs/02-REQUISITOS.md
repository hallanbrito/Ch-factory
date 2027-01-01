# 02 — Requisitos do MVP

IDs estáveis: um ID nunca muda de significado nem é reutilizado. Requisito removido vira "retirado", não some. Cada requisito indica o marco do [ROADMAP.md](../ROADMAP.md) em que entra.

## Funcionais

### Clientes e projetos
- **RF-01** (M1) Cadastrar, editar e arquivar Cliente e Projeto; projeto tem objetivo em uma frase e, opcionalmente, repositório GitHub vinculado.
- **RF-02** (M1) Registrar requisitos e respostas de um projeto e listar o que ainda falta responder.

### Levantamento de requisitos
- **RF-03** (M2) Gerar link de formulário por projeto; cliente preenche sem conta; respostas são salvas com data e origem.
- **RF-04** (M2) Questionamento guiado sem IA: checklist estruturado de cobertura + heurísticas determinísticas (campos obrigatórios, termos vagos configuráveis) geram perguntas de retorno sobre lacunas e ambiguidades, em rodadas, com curadoria do engenheiro. Assistência de IA ao questionamento entra depois do M4, com cota registrada.
- **RF-05** (M2) Critério de completude explícito: requisitos só são "aprovados" com aceite registrado do engenheiro e aceite do cliente registrado pelo engenheiro (no MVP o cliente não aceita direto por link; ver backlog); lacunas aceitas ficam marcadas como aceitas, não escondidas.

### Etapas de entrega
- **RF-06** (M3) Dividir requisitos aprovados em etapas com objetivo, escopo, exclusões, dependências e critério de aceite; dependências formam um DAG validado (ciclo/órfã são erro visível).
- **RF-07** (M3) Criar issue no GitHub a partir de uma etapa e manter vínculo bidirecional etapa ↔ issue ↔ PR.

### Execução por IA CLI
- **RF-08** (M4) Disparar uma etapa para um runtime de IA CLI local: workspace e branch próprios por execução, logs ao vivo.
- **RF-09** (M4) Parar uma execução a qualquer momento; estado final explícito (concluída, cancelada, falhou, interrompida).
- **RF-10** (M4) Retomar ou encerrar execução interrompida por crash sem intervenção manual em arquivos.
- **RF-11** (M4) Registrar evidências da execução (testes rodados, PR aberta, notas) vinculadas à etapa.

### Cota e acompanhamento
- **RF-12** (M5) Painel de cota/uso por runtime: consumo por execução e acumulado; o que não for mensurável aparece como "desconhecido".
- **RF-13** (M5) Linha do tempo por repositório: commits, PRs (abertas/mergeadas/fechadas) e issues, sincronizada com o GitHub.
- **RF-14** (M5) Visão de futuro do projeto: etapas concluídas × restantes e caminho até o objetivo.

## Não-funcionais

- **RNF-01** Local-first: roda na máquina do engenheiro; dados em SQLite local; nenhuma conta em nuvem é pré-requisito.
- **RNF-02** Um comando para subir; um comando para rodar os testes.
- **RNF-03** Honestidade de estado: nenhuma tela ou relatório declara medição, integração ou funcionalidade que não exista de fato.
- **RNF-04** Gates humanos: merge, deploy e aceite nunca são automáticos.
- **RNF-05** Segurança proporcional: isolamento de execução conforme [06-SEGURANCA.md](06-SEGURANCA.md); dados do cliente tratados conforme LGPD.
- **RNF-06** Runtime substituível: nenhuma etapa, tela ou documento de produto nomeia uma IA específica como requisito.
- **RNF-07** Documentação viva enxuta: os documentos listados no README são a fonte atual; o resto é ADR ou backlog.
