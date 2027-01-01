# 08 — Plano de testes

Cultura de testes herdada do CHDevFlow; tamanho e fragilidade dos testes, não.

## Estratégia

- **Um runner por camada**, acionados por **um único comando** na raiz, com resultado determinístico: `xUnit` (`dotnet test`) cobre todo o domínio, integração SQLite, fakes e sandbox no backend; o frontend Angular permanece como UI fina ([ADR-005](adr/ADR-005-stack-dotnet-angular.md)). Sem mistura de frameworks na mesma camada.
- **Testes pequenos e nomeados pelo comportamento**, não arquivos gigantes acumulados. Arquivo de teste que ninguém consegue ler é dívida, não cobertura.
- **Runtime fake** para testar despacho/cancelamento/retomada sem chamar IA de verdade nem gastar cota — padrão herdado da Sentinela do CHDevFlow.
- **GitHub fake** (respostas gravadas/fixtures) para sincronização de histórico; teste que depende de rede ou de repositório real não entra na suíte padrão.

## Camadas

1. **Unidade** — regras de domínio: DAG (ciclo/órfã), completude de requisitos, transições de estado, agregação de cota.
2. **Integração** — módulos com SQLite real (temporário), adapters com fakes, migrações.
3. **Ponta a ponta fino** — a jornada mínima: cadastrar projeto → responder requisitos → planejar etapa → executar com runtime fake → evidência registrada.
4. **Negativos de sandbox** — runtime tentando escrever fora do workspace, estourar tempo, ignorar cancelamento: a fábrica precisa conter e registrar.

## Critérios

- CI roda a suíte inteira a cada PR; PR vermelha não mergeia.
- Bug corrigido ganha teste que falharia sem a correção.
- Cobertura é sinal, não meta: o que importa é comportamento crítico provado, não percentual bonito.
- Teste lento ou instável é corrigido ou removido com registro — nunca ignorado em silêncio.
