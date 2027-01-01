# 06 — Segurança

Segurança proporcional ao risco de cada etapa — nem teatro de custódia antes do produto, nem execução solta na máquina do engenheiro. (As duas tentações apareceram no CHDevFlow; aqui o equilíbrio é regra escrita.)

## Ameaças consideradas

1. **Runtime de IA fora de controle** — escreve fora do workspace, apaga arquivos, vaza credencial, consome cota sem parar.
2. **Dados do cliente expostos** — respostas do formulário, contato e detalhes do negócio do cliente.
3. **Link do formulário abusado** — terceiros enviando respostas ou enumerando projetos.
4. **Credenciais** — tokens do GitHub e das IAs na máquina local.
5. **Automação indevida** — merge/deploy/aceite acontecendo sem decisão humana.
6. **Prompt injection indireta** — texto livre do cliente (formulário) ou de terceiros (issues/PRs) tentando virar instrução para a IA CLI que executa a etapa.

## Controles

- **Isolamento de execução (ADR-003):** workspace próprio por execução, processo com limites de tempo/recurso, rede conforme política da etapa (padrão: restrita), cleanup em cancelamento/timeout, nada de escrita fora do workspace.
- **Gates humanos inegociáveis:** merge, deploy, aceite de etapa e aprovação de requisitos são sempre decisão humana registrada.
- **Formulário por link:** token longo e revogável por projeto, sem listagem pública, respostas só visíveis ao engenheiro; link expira ou é revogado ao fim do levantamento. Endpoint público com limite de taxa, limite de tamanho de payload e escape/sanitização ao renderizar respostas no painel (XSS).
- **Credenciais:** nunca no repositório nem no banco em texto puro; usar o cofre do sistema operacional ou variáveis de ambiente locais. A fábrica registra *que* uma credencial foi usada, nunca o valor.
- **GitHub com menor escopo (ADR-004):** permissão mínima para ler histórico, criar issue e vincular PR nos repositórios dos projetos.
- **Interface local:** painel do engenheiro escuta só em `127.0.0.1` e nunca é exposto; formulário do cliente em listener/porta separados, exposto só sob demanda (túnel temporário ou LAN), conforme [03-ARQUITETURA.md](03-ARQUITETURA.md).

## LGPD e dados do cliente

- Coletar só o necessário para construir o app; finalidade declarada no formulário.
- Cliente pode pedir correção/exclusão dos dados dele; arquivar projeto não apaga histórico do engenheiro sem registro da decisão.
- Dados do cliente não são enviados a runtime de IA além do necessário para a etapa — e o engenheiro sabe o que foi enviado (a etapa é o contrato).
- Texto do cliente ou de terceiros é **dado**, nunca instrução: só vira etapa após curadoria humana e entra no prompt delimitado como dado, dentro do sandbox de execução.

## O que nunca é automático

Merge, deploy, aceite, envio de mensagem ao cliente em nome do engenheiro, gasto de cota acima de limite conhecido sem aviso, exclusão de dados. Se um dia algo disso for automatizado, será por ADR novo, com o risco escrito.
