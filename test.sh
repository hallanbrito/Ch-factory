#!/usr/bin/env bash
# Um comando para rodar todos os testes (backend xUnit + frontend).
set -euo pipefail
cd "$(dirname "$0")"
export NG_CLI_ANALYTICS=false
dotnet test --solution ChFactory.slnx
if [ ! -d frontend/node_modules ]; then (cd frontend && npm ci); fi
(cd frontend && npx ng test --watch=false)
