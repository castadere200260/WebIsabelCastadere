[CmdletBinding()]
param(
    [ValidateRange(1024, 65535)]
    [int]$HostPort = 5433,
    [switch]$Reset
)

$ErrorActionPreference = 'Stop'
$containerName = 'isabelcastadere-postgres-test'
$volumeName = 'isabelcastadere-postgres-test-data'
$databaseName = 'isabelcastadere_test'
$databaseUser = 'isabel'
$repoRoot = Split-Path -Parent $PSScriptRoot
$webProjectDirectory = Join-Path $repoRoot 'src/IsabelCastadere.Web'
$developmentSettingsPath = Join-Path $webProjectDirectory 'appsettings.Development.json'

function Invoke-Docker {
    param([Parameter(ValueFromRemainingArguments = $true)][string[]]$DockerArguments)
    & docker @DockerArguments
    if ($LASTEXITCODE -ne 0) {
        throw "La commande Docker a échoué : docker $($DockerArguments -join ' ')"
    }
}

function New-TestPassword {
    $bytes = New-Object byte[] 24
    $generator = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try { $generator.GetBytes($bytes) } finally { $generator.Dispose() }
    return [System.BitConverter]::ToString($bytes).Replace('-', '').ToLowerInvariant()
}

Write-Host 'Vérification de Docker...' -ForegroundColor Cyan
Invoke-Docker info | Out-Null

if ($Reset) {
    Write-Host 'Réinitialisation de la base de test (conteneur et volume)...' -ForegroundColor Yellow
    $found = & docker ps -a --filter "name=^/$containerName$" --format '{{.Names}}'
    if ($LASTEXITCODE -ne 0) { throw 'Impossible de rechercher le conteneur Docker.' }
    if ($found -contains $containerName) { Invoke-Docker rm -f $containerName | Out-Null }
    $foundVolume = & docker volume ls --filter "name=^$volumeName$" --format '{{.Name}}'
    if ($LASTEXITCODE -ne 0) { throw 'Impossible de rechercher le volume Docker.' }
    if ($foundVolume -contains $volumeName) { Invoke-Docker volume rm $volumeName | Out-Null }
}

$found = & docker ps -a --filter "name=^/$containerName$" --format '{{.Names}}'
if ($LASTEXITCODE -ne 0) { throw 'Impossible de rechercher le conteneur Docker.' }

if ($found -contains $containerName) {
    $inspectText = & docker inspect $containerName
    if ($LASTEXITCODE -ne 0) { throw 'Impossible d’inspecter le conteneur PostgreSQL.' }
    $container = ($inspectText -join "`n" | ConvertFrom-Json)[0]
    $binding = $container.HostConfig.PortBindings.'5432/tcp'
    if ($null -eq $binding -or [int]$binding[0].HostPort -ne $HostPort) {
        throw "Le conteneur existe déjà sur un autre port. Relance avec -Reset pour le recréer sur le port $HostPort."
    }
    $passwordEntry = $container.Config.Env | Where-Object { $_ -like 'POSTGRES_PASSWORD=*' } | Select-Object -First 1
    if (-not $passwordEntry) { throw 'Le conteneur existant ne contient pas la configuration attendue. Relance avec -Reset.' }
    $databasePassword = $passwordEntry.Substring('POSTGRES_PASSWORD='.Length)
    if (-not $container.State.Running) {
        Write-Host 'Redémarrage du conteneur PostgreSQL existant...' -ForegroundColor Cyan
        Invoke-Docker start $containerName | Out-Null
    }
}
else {
    $databasePassword = New-TestPassword
    Write-Host 'Création du conteneur PostgreSQL 17...' -ForegroundColor Cyan
    Invoke-Docker run --detach `
        --name $containerName `
        --publish "127.0.0.1:${HostPort}:5432" `
        --env "POSTGRES_DB=$databaseName" `
        --env "POSTGRES_USER=$databaseUser" `
        --env "POSTGRES_PASSWORD=$databasePassword" `
        --volume "${volumeName}:/var/lib/postgresql/data" `
        --health-cmd "pg_isready -U $databaseUser -d $databaseName" `
        --health-interval 5s `
        --health-timeout 5s `
        --health-retries 20 `
        postgres:17-alpine | Out-Null
}

Write-Host 'Attente du démarrage de PostgreSQL...' -ForegroundColor Cyan
$healthy = $false
for ($attempt = 1; $attempt -le 40; $attempt++) {
    $healthStatus = & docker inspect --format '{{.State.Health.Status}}' $containerName
    if ($LASTEXITCODE -ne 0) { throw 'Impossible de vérifier l’état de santé du conteneur.' }
    if ($healthStatus -eq 'healthy') { $healthy = $true; break }
    if ($healthStatus -eq 'unhealthy') {
        & docker logs --tail 80 $containerName
        throw 'PostgreSQL est déclaré unhealthy. Consulte les logs du conteneur.'
    }
    Start-Sleep -Seconds 2
}
if (-not $healthy) {
    & docker logs --tail 80 $containerName
    throw 'PostgreSQL n’est pas devenu healthy dans le délai prévu.'
}
if (-not (Test-Path $webProjectDirectory)) { throw "Projet Web introuvable : $webProjectDirectory" }

$connectionString = "Host=localhost;Port=$HostPort;Database=$databaseName;Username=$databaseUser;Password=$databasePassword;Pooling=true"
$developmentConfiguration = @{ ConnectionStrings = @{ DefaultConnection = $connectionString } }
$developmentConfiguration | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $developmentSettingsPath -Encoding UTF8

Write-Host ''
Write-Host 'PostgreSQL est prêt pour les tests.' -ForegroundColor Green
Write-Host "Conteneur : $containerName"
Write-Host "Base      : $databaseName"
Write-Host "Utilisateur : $databaseUser"
Write-Host "Hôte / port : 127.0.0.1:$HostPort"
Write-Host "Configuration locale créée : $developmentSettingsPath"
Write-Host 'Démarre maintenant IsabelCastadere.Web avec le profil Development dans Visual Studio.'
Write-Host 'Le fichier appsettings.Development.json est local et doit rester ignoré par Git.'
