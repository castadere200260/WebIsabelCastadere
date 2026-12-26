[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$containerName = 'isabelcastadere-postgres-test'
$found = & docker ps -a --filter "name=^/$containerName$" --format '{{.Names}}'
if ($LASTEXITCODE -ne 0) { throw 'Impossible de communiquer avec Docker.' }

if ($found -contains $containerName) {
    & docker stop $containerName
    if ($LASTEXITCODE -ne 0) { throw 'Impossible d’arrêter le conteneur PostgreSQL.' }
    Write-Host 'PostgreSQL arrêté. Les données sont conservées dans le volume Docker.' -ForegroundColor Green
}
else {
    Write-Host 'Le conteneur PostgreSQL de test n’existe pas.'
}
