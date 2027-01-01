# Um comando para rodar todos os testes no Windows (backend xUnit + frontend).
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
dotnet test ChFactory.slnx --nologo
if (-not (Test-Path frontend/node_modules)) { Push-Location frontend; npm ci; Pop-Location }
Push-Location frontend; npx ng test; Pop-Location
