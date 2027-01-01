# ADR-005 — Stack técnica: .NET 10 (C#), EF Core/SQLite, Angular e xUnit

**Estado:** aceito em 01/01/2027. Complementa [ADR-002](ADR-002-stack-e-persistencia.md) antes do primeiro código da Fatia 1.

## Contexto

O [ADR-002](ADR-002-stack-e-persistencia.md) decidiu a forma arquitetural (monólito modular + SQLite + interface web local + formulário público em listener separado) e exigiu o registro da escolha fina de linguagem, framework e runner de testes por critério escrito antes de iniciar a Fatia 1.

Critérios avaliados: produtividade e aderência ao portfólio do engenheiro; capacidade de impor fronteiras reais entre módulos; controle confiável de subprocessos de IA CLI (cancelamento de árvore de processos e streaming de logs); persistência SQLite com migrações versionadas; e operação com um comando para subir e um comando para testar.

## Decisão

- **Backend:** **C# / .NET 10** com **ASP.NET Core Minimal API**. Monólito modular estruturado em projetos/assemblies por módulo (`Projects`, `Requirements`, `Stages`, `Executions`, `Quota`, `GitHub`), usando visibilidade `internal` para impedir acoplamento direto entre implementações e tabelas de módulos diferentes.
- **Dois listeners no Kestrel:** porta do painel do engenheiro presa em `127.0.0.1` (nunca exposta); porta separada para o formulário público do Marco 2 (exposta só sob demanda, servindo HTML leve isolado no Kestrel — sem expor o bundle administrativo do painel).
- **Persistência:** **SQLite** em modo `WAL`, acessado via **Entity Framework Core (`Microsoft.EntityFrameworkCore.Sqlite`)** com migrações versionadas. Backup com a aplicação aberta via `VACUUM INTO` / Online Backup (complementando o [ADR-002](ADR-002-stack-e-persistencia.md) quanto ao modo WAL).
- **Subprocessos de IA CLI e logs ao vivo:** `System.Diagnostics.Process` com encerramento explícito de árvore de processos (`Kill(entireProcessTree: true)`), `Channel<T>` e SSE nativo do ASP.NET Core (`TypedResults.ServerSentEvents`) para logs em tempo real.
- **Frontend (painel do engenheiro):** **Angular** (standalone components + signals), mantido como **UI fina** — toda regra de domínio vive no backend C#. Em execução local compilada, o ASP.NET Core serve o build estático do painel (um processo); em desenvolvimento, um comando único na raiz sobe backend e frontend.
- **Testes:** **`xUnit`** (`dotnet test`) como runner único do backend (regras de domínio, DAG, integração com SQLite temporário, fakes de runtime/GitHub e testes negativos de sandbox). Quando houver testes de UI no Angular, rodam pelo runner padrão do framework; um único comando na raiz executa toda a suíte no CI ([08-PLANO-DE-TESTES.md](../08-PLANO-DE-TESTES.md)).

## Consequências

- Fronteiras do monólito modular passam a ser garantidas pelo compilador, evitando a regressão das fronteiras borradas do CHDevFlow.
- Stack madura, de alto valor para portfólio, com ótimo controle de processos, streaming SSE e migrações SQLite nativas via EF Core.
- **Trade-off explícito:** há duas toolchains (`.NET` e `Node/Angular`). Mitigação: manter a UI Angular fina (sem lógica de negócio duplicada), escopo visual minimalista na Fatia 1 e comandos únicos na raiz para subir e testar.
