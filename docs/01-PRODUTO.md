# 01 — Produto

## Personas

**Engenheiro/PO (dono da fábrica).** Recebe o pedido do cliente, conduz os requisitos, aprova o plano de etapas, dispara e para execuções nas IAs CLI da própria máquina, revisa PRs, controla cota e entrega. É o usuário principal; a fábrica roda na máquina dele.

**Cliente.** Encomenda o app. Preenche o formulário de requisitos e responde às perguntas de retorno. No MVP, acompanhamento e aceite de cada entrega são registrados pelo engenheiro a partir do contato com o cliente; aceite direto por link é ideia de backlog. Não precisa de conta nem de conhecimento técnico.

**IA CLI (runtime).** Ferramenta instalada na máquina do engenheiro que executa uma etapa: lê a issue, trabalha numa branch, produz código e evidências. É substituível; a fábrica fala com ela pelo contrato de [05-CONTRATO-RUNTIME-IA.md](05-CONTRATO-RUNTIME-IA.md).

## Jornada ponta a ponta

1. **Cadastro.** O engenheiro cadastra o cliente e o projeto (nome, objetivo em uma frase, repositório GitHub quando existir).
2. **Formulário.** O cliente recebe um link e preenche o formulário inicial: o que o app faz, para quem, plataformas, telas/funções essenciais, prazos, referências, restrições.
3. **Questionamento guiado.** A aplicação analisa as respostas e questiona o que falta: lacunas ("quem pode ver os dados de quem?"), ambiguidades ("rápido" quanto?), decisões pendentes (login social ou próprio?). Perguntas voltam ao cliente em rodadas, até o critério de completude ser atingido ou uma lacuna ser aceita explicitamente pelo engenheiro.
4. **Plano de etapas.** Com requisitos aprovados, a construção é dividida em etapas de entrega: cada uma é uma fatia verificável com objetivo, escopo, exclusões, dependências e critério de aceite. O cliente enxerga o plano em linguagem simples.
5. **Execução.** O engenheiro dispara uma etapa para um runtime de IA CLI (ou executa manualmente). A fábrica prepara workspace/branch, acompanha logs, permite parar a qualquer momento e registra consumo/cota.
6. **Revisão e aceite.** A execução resulta em PR com evidências (testes, screenshots, notas). O engenheiro revisa; merge é decisão humana. Etapa entregue pode pedir aceite do cliente.
7. **Acompanhamento.** A qualquer momento, o painel do projeto mostra: histórico do repositório (commits, PRs, merges), presente (execuções rodando, cota de cada IA) e futuro (etapas e issues restantes até o objetivo).

## O que "pronto" significa para o produto

Um projeto está entregue quando todas as etapas do plano foram aceitas e o objetivo cadastrado foi alcançado — não quando "o código acabou". Se o objetivo mudar, muda-se o plano de forma registrada, não por conversa solta.

## Fora do produto (por enquanto)

Cobrança/pagamento do cliente, hospedagem do app do cliente, suporte pós-entrega e qualquer função multiusuário além de engenheiro + cliente por link. Ver [backlog.md](backlog.md).
