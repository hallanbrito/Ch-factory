# Ch-factory

Fábrica de apps local-first para o engenheiro de software gerenciar a construção de um aplicativo do primeiro contato com o cliente até a entrega: levantamento de requisitos por formulário e questionamento guiado, divisão em etapas de entrega, execução das etapas por IAs instaladas via CLI na máquina do engenheiro — com controle de disparar/parar e painel de cota de uso — e acompanhamento por repositório do histórico (commits, PRs, merges) e do futuro (issues e PRs abertos) até o objetivo ser alcançado.

**Para quem:** o engenheiro de software (dono/PO da fábrica) e, na ponta, o cliente que encomenda o app.

**Estado atual (honesto):** Marco 1 implementado nesta branch/PR — esqueleto executável .NET 10 + EF Core/SQLite + Angular fino, com cadastro de Cliente/Projeto e requisitos/respostas. O primeiro projeto da fábrica é ela mesma. Ver [STATUS.md](STATUS.md).

## Como rodar

Pré-requisitos: SDK .NET fixado em [global.json](global.json) e Node fixado em [.nvmrc](.nvmrc).

- Subir (um comando): `./run.sh` (Linux/macOS) ou `.\run.ps1` (Windows) — compila o Angular, aplica as migrações no SQLite local (`data/chfactory.db`) e serve painel + API em `http://127.0.0.1:5080` (só loopback).
- Testar (um comando): `./test.sh` ou `.\test.ps1` — xUnit do backend + testes do frontend.

## Como ler este repositório

Poucos documentos vivos, cada um com dono e regra de atualização. Se um documento não está nesta lista, ele não vale como fonte atual.

| Documento | O que responde | Regra de atualização |
|---|---|---|
| [VISION.md](VISION.md) | Por que a fábrica existe, princípios e não-objetivos | Muda só por decisão registrada em ADR |
| [STATUS.md](STATUS.md) | O que está integrado, limites reais, próximo passo | Atualizado na mesma PR de cada entrega |
| [ROADMAP.md](ROADMAP.md) | Marcos por critério de aceite, sem datas prometidas | Só a próxima fatia vira issue |
| [docs/01-PRODUTO.md](docs/01-PRODUTO.md) | Personas e jornada ponta a ponta | Quando a jornada mudar |
| [docs/02-REQUISITOS.md](docs/02-REQUISITOS.md) | Requisitos do MVP com IDs estáveis | IDs nunca são reutilizados |
| [docs/03-ARQUITETURA.md](docs/03-ARQUITETURA.md) | Módulos, fronteiras e decisões técnicas | Junto com o ADR correspondente |
| [docs/04-MODELO-DE-DADOS.md](docs/04-MODELO-DE-DADOS.md) | Entidades, estados e relacionamentos | Na mesma PR que muda o esquema |
| [docs/05-CONTRATO-RUNTIME-IA.md](docs/05-CONTRATO-RUNTIME-IA.md) | Contrato com as IAs CLI e política de cota | Quando um runtime entrar ou mudar |
| [docs/06-SEGURANCA.md](docs/06-SEGURANCA.md) | Ameaças, isolamento, LGPD e gates humanos | Quando o risco mudar |
| [docs/07-FLUXO-DE-TRABALHO.md](docs/07-FLUXO-DE-TRABALHO.md) | Como uma etapa nasce, roda e é aceita | Quando o processo mudar |
| [docs/08-PLANO-DE-TESTES.md](docs/08-PLANO-DE-TESTES.md) | Estratégia e critérios de teste | Quando a estratégia mudar |
| [docs/adr/](docs/adr/) | Decisões e seus porquês | ADR aceito não se edita; cria-se outro |
| [docs/backlog.md](docs/backlog.md) | Ideias futuras em lista única | Ideia não vira issue até ser a próxima fatia |
| [AGENTS.md](AGENTS.md) | Instruções para IAs que trabalham aqui | Quando as convenções mudarem |

## Origem

O Ch-factory nasce do aprendizado com o [CHDevFlow](https://github.com/hallanbrito/CHDevFlow): reaproveita o conceito de fatia verificável com gate humano e evidências, o STATUS vivo e a honestidade de estado; corrige governança antes do produto, ausência de persistência, manifesto manual e documentação-labirinto. Detalhes em [docs/adr/ADR-001-reuso-chdevflow.md](docs/adr/ADR-001-reuso-chdevflow.md).
