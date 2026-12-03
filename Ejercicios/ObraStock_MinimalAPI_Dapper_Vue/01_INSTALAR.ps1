$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot 'backend')
 dotnet restore
 if ($LASTEXITCODE -ne 0) { throw 'Error restaurando NuGet. Comprueba SDK .NET 10 y conexion.' }

Set-Location (Join-Path $PSScriptRoot 'frontend')
npm.cmd install
if ($LASTEXITCODE -ne 0) { throw 'Error npm install' }
Write-Host 'Instalacion terminada.'
