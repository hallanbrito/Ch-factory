#!/usr/bin/env bash
# Um comando para rodar todos os testes (backend xUnit + frontend).
set -euo pipefail
cd "$(dirname "$0")"
dotnet test ChFactory.slnx --nologo
if [ ! -d frontend/node_modules ]; then (cd frontend && npm ci); fi
(cd frontend && npx ng test)
