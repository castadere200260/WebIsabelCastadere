[CmdletBinding()]
param(
    [string]$AdminEmail = "isabel.castadere@orange.fr"
)

$ErrorActionPreference = "Stop"
$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$projectPath = Join-Path $repositoryRoot "src/IsabelCastadere.Web/IsabelCastadere.Web.csproj"
$developmentSettings = Join-Path $repositoryRoot "src/IsabelCastadere.Web/appsettings.Development.json"

if (-not (Test-Path $projectPath)) {
    throw "Projet Web introuvable : $projectPath"
}
if (-not (Test-Path $developmentSettings)) {
    throw "Configuration PostgreSQL locale introuvable. Lancez d'abord .\scripts\Start-Postgres-Test.ps1 (sans -Reset)."
}
if ([string]::IsNullOrWhiteSpace($AdminEmail)) {
    $AdminEmail = Read-Host "Adresse e-mail du compte administrateur"
}

function ConvertFrom-SecureInput {
    param([System.Security.SecureString]$Value)
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($Value)
    try {
        return [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer)
    }
    finally {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
    }
}

Write-Host ""
Write-Host "Réinitialisation du compte administrateur : $AdminEmail" -ForegroundColor Cyan
Write-Host "Le nouveau mot de passe ne sera pas affiché." -ForegroundColor Gray

$passwordSecure = Read-Host "Nouveau mot de passe (12 caractères minimum)" -AsSecureString
$confirmationSecure = Read-Host "Confirmer le nouveau mot de passe" -AsSecureString
$password = ConvertFrom-SecureInput $passwordSecure
$confirmation = ConvertFrom-SecureInput $confirmationSecure

if ($password -cne $confirmation) {
    $password = $null
    $confirmation = $null
    throw "Les deux mots de passe ne correspondent pas."
}
if ($password.Length -lt 12 -or
    $password -cnotmatch '[A-Z]' -or
    $password -cnotmatch '[a-z]' -or
    $password -cnotmatch '[0-9]' -or
    $password -cnotmatch '[^a-zA-Z0-9]') {
    $password = $null
    $confirmation = $null
    throw "Le mot de passe doit comporter au moins 12 caractères, une majuscule, une minuscule, un chiffre et un caractère spécial."
}

$environmentNames = @(
    "ADMIN_EMAIL",
    "ADMIN_PASSWORD",
    "ADMIN_RESET_PASSWORD",
    "ADMIN_RESET_ONLY",
    "ASPNETCORE_ENVIRONMENT"
)
$previousValues = @{}
foreach ($name in $environmentNames) {
    $previousValues[$name] = [Environment]::GetEnvironmentVariable($name, "Process")
}

Push-Location $repositoryRoot
try {
    $env:ADMIN_EMAIL = $AdminEmail.Trim()
    $env:ADMIN_PASSWORD = $password
    $env:ADMIN_RESET_PASSWORD = "true"
    $env:ADMIN_RESET_ONLY = "true"
    $env:ASPNETCORE_ENVIRONMENT = "Development"

    Write-Host "Connexion à PostgreSQL et mise à jour du compte..." -ForegroundColor Yellow
    dotnet run --no-launch-profile --project $projectPath
    if ($LASTEXITCODE -ne 0) {
        throw "La réinitialisation a échoué. Vérifiez le message de dotnet run ci-dessus."
    }

    Write-Host ""
    Write-Host "Mot de passe administrateur réinitialisé avec succès." -ForegroundColor Green
    Write-Host "Vous pouvez maintenant vous connecter sur /Admin/Account/Login."
}
finally {
    foreach ($name in $environmentNames) {
        [Environment]::SetEnvironmentVariable($name, $previousValues[$name], "Process")
    }
    Pop-Location
    $password = $null
    $confirmation = $null
    $passwordSecure.Dispose()
    $confirmationSecure.Dispose()
}