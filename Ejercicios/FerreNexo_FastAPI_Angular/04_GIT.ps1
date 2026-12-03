$ErrorActionPreference = 'Stop'
 Set-Location $PSScriptRoot
 git --version
 if ($LASTEXITCODE -ne 0) { throw 'Instala Git para Windows.' }
 if (!(Test-Path .git)) { git init -b main; if ($LASTEXITCODE -ne 0) { throw 'Error git init' } }
 git add .
 if ($LASTEXITCODE -ne 0) { throw 'Error git add' }
 git status
 Write-Host 'Ejecuta git commit -m "Proyecto CRUD ferreteria" y sigue README para publicar tu repositorio.'
