$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot 'backend')
dotnet run --no-launch-profile --urls http://localhost:5083
