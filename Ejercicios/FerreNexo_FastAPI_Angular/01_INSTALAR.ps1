$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot 'backend')
 python -m venv .venv
 if ($LASTEXITCODE -ne 0) { throw 'No se pudo crear el entorno Python' }
 & .\.venv\Scripts\python.exe -m pip install -r requirements.txt
 if ($LASTEXITCODE -ne 0) { throw 'Error instalando dependencias Python' }

Set-Location (Join-Path $PSScriptRoot 'frontend')
npm.cmd install
if ($LASTEXITCODE -ne 0) { throw 'Error npm install' }
Write-Host 'Instalacion terminada.'

