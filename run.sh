#!/usr/bin/env bash
# Um comando para subir o Ch-factory localmente (http://127.0.0.1:5080).
set -euo pipefail
cd "$(dirname "$0")"
export NG_CLI_ANALYTICS=false
if [ ! -d frontend/node_modules ]; then (cd frontend && npm ci); fi
(cd frontend && npx ng build)
rm -rf src/ChFactory.Api/wwwroot
mkdir -p src/ChFactory.Api/wwwroot
cp -r frontend/dist/frontend/browser/. src/ChFactory.Api/wwwroot/
export CHFACTORY_DB_PATH="${CHFACTORY_DB_PATH:-$PWD/data/chfactory.db}"
echo "Ch-factory em http://127.0.0.1:${CHFACTORY_PORT:-5080} (banco: $CHFACTORY_DB_PATH)"
dotnet run --project src/ChFactory.Api
