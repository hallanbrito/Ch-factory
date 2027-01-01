# Um comando para subir o Ch-factory localmente no Windows (http://127.0.0.1:5080).
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$env:NG_CLI_ANALYTICS = "false"
if (-not (Test-Path frontend/node_modules)) { Push-Location frontend; npm ci; Pop-Location }
Push-Location frontend; npx ng build; Pop-Location
if (Test-Path src/ChFactory.Api/wwwroot) { Remove-Item -Recurse -Force src/ChFactory.Api/wwwroot }
New-Item -ItemType Directory -Force src/ChFactory.Api/wwwroot | Out-Null
Copy-Item -Recurse -Force frontend/dist/frontend/browser/* src/ChFactory.Api/wwwroot/
if (-not $env:CHFACTORY_DB_PATH) { $env:CHFACTORY_DB_PATH = Join-Path $PWD "data/chfactory.db" }
$porta = if ($env:CHFACTORY_PORT) { $env:CHFACTORY_PORT } else { "5080" }
Write-Host "Ch-factory em http://127.0.0.1:$porta (banco: $env:CHFACTORY_DB_PATH)"
dotnet run --project src/ChFactory.Api
