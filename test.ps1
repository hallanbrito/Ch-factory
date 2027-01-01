# Um comando para rodar todos os testes no Windows (backend xUnit + frontend).
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$env:NG_CLI_ANALYTICS = "false"
dotnet test --solution ChFactory.slnx
if (-not (Test-Path frontend/node_modules)) { Push-Location frontend; npm ci; Pop-Location }
Push-Location frontend; npx ng test --watch=false; Pop-Location
