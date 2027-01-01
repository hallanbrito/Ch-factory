# VISION

## O problema

Construir um app para um cliente hoje é um processo espalhado: requisitos chegam por conversa solta, ninguém sabe o que falta perguntar, o trabalho não é dividido em entregas verificáveis, as IAs de CLI trabalham sem controle de cota nem registro, e o histórico do repositório não conta a história do projeto nem mostra o caminho até o fim.

## A visão

Uma **fábrica de apps local-first**: uma aplicação que o engenheiro de software usa para gerenciar a construção de aplicativos de ponta a ponta.

1. **Requisitos sem buraco.** O cliente preenche um formulário; a aplicação questiona tudo o que é necessário para construir o app — e continua questionando até as lacunas e ambiguidades estarem resolvidas ou explicitamente aceitas.
2. **Etapas de entrega.** Com os requisitos aprovados, a construção é dividida em etapas (fatias verificáveis) com dependências, ordem e critério de aceite.
3. **Execução sob controle.** O engenheiro dispara ou para cada etapa numa IA instalada via CLI na própria máquina, com painel de cota de uso de cada IA e registro de cada execução.
4. **Histórico e futuro por repositório.** Para cada projeto: o que já aconteceu (commits, PRs, merges) e o que falta (issues e PRs abertos, etapas restantes) até o objetivo.

A primeira app construída pela fábrica é a própria fábrica.

## Princípios

- **Produto antes de governança.** Cada mecanismo de controle precisa justificar-se por uma fatia útil em uso real. (Lição central do CHDevFlow.)
- **Honestidade de estado.** Nunca declarar o que não foi provado. Cota não mensurável é "desconhecida", não zero. Funcionalidade planejada não é funcionalidade existente.
- **Gate humano.** Merge, deploy e aceite de etapa são decisões humanas. A fábrica prepara, executa e evidencia; quem aprova é o engenheiro (e, no aceite final, o cliente).
- **Cargo permanente, runtime substituível.** Etapas pedem um perfil de trabalho (ex.: "implementar", "auditar"), nunca uma ferramenta nomeada. Trocar de IA CLI não pode exigir reescrever o fluxo.
- **Local-first.** Dados do cliente e execuções ficam na máquina do engenheiro. Nuvem é integração (GitHub), não pré-requisito.
- **Poucos documentos vivos.** Cada documento tem dono e regra de atualização; o resto é ADR curto ou não existe.
- **Backlog não é despejo.** Ideias vivem em uma lista única; issue só nasce quando é a próxima fatia aprovada.

## Não-objetivos

- Não é uma plataforma multi-tenant SaaS nem um marketplace de freelancers.
- Não substitui o GitHub: issues, PRs e merges continuam lá; a fábrica orquestra e lê.
- Não promete autonomia total: nenhuma etapa faz merge ou deploy sozinha.
- Não tenta suportar todas as stacks e todas as IAs desde o início; um caminho bem feito primeiro.
- Não é um gerador de apps "de um clique": o cliente participa dos requisitos e dos aceites.
