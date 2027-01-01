# Frontend — painel do engenheiro

Angular (standalone components + signals), UI fina sem regra de domínio: toda regra vive no backend C# (ADR-005).

Não rode isolado no fluxo normal: o comando único da raiz (`../run.sh` ou `..\run.ps1`) compila este frontend e o host .NET serve o build em `http://127.0.0.1:5080`, junto da API.

- `npm ci` — instala dependências (Node fixado em `../.nvmrc`)
- `npx ng build` — compila
- `npx ng test` — testes do frontend
