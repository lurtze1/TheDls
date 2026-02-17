# Create Podman secrets for TheDls Docker Compose
# Run this script once to create the secrets in Podman's secret store

param(
    [string]$DbUser = "thedlsUser",
    [string]$DbPassword = "",
    [string]$DbName = "thedlsDb",
    [string]$GoogleClientId = "",
    [string]$GoogleClientSecret = ""
)

Write-Host "Creating Podman secrets for TheDls..." -ForegroundColor Cyan

# Prompt for values if not provided
if ([string]::IsNullOrEmpty($DbPassword)) {
    $DbPassword = Read-Host "Enter database password"
}
if ([string]::IsNullOrEmpty($GoogleClientId)) {
    $GoogleClientId = Read-Host "Enter Google OAuth Client ID"
}
if ([string]::IsNullOrEmpty($GoogleClientSecret)) {
    $GoogleClientSecret = Read-Host "Enter Google OAuth Client Secret"
}

# Function to create or replace a secret
function Set-PodmanSecret {
    param(
        [string]$Name,
        [string]$Value
    )

    # Check if secret already exists
    $exists = podman secret inspect $Name 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  Removing existing secret: $Name" -ForegroundColor Yellow
        podman secret rm $Name | Out-Null
    }

    # Create the secret
    Write-Host "  Creating secret: $Name" -ForegroundColor Green
    $Value | podman secret create $Name -
}

Write-Host "Creating secrets..." -ForegroundColor Green

Set-PodmanSecret -Name "db_user" -Value $DbUser
Set-PodmanSecret -Name "db_password" -Value $DbPassword
Set-PodmanSecret -Name "db_name" -Value $DbName
Set-PodmanSecret -Name "google_client_id" -Value $GoogleClientId
Set-PodmanSecret -Name "google_client_secret" -Value $GoogleClientSecret

Write-Host "`nPodman secrets created successfully!" -ForegroundColor Green
Write-Host "Secrets registered:" -ForegroundColor Cyan
podman secret ls

Write-Host "`nSecrets are stored in Podman's internal secret store." -ForegroundColor Yellow
Write-Host "Use 'podman secret ls' to list secrets." -ForegroundColor Yellow
Write-Host "Use 'podman secret rm <name>' to remove a secret." -ForegroundColor Yellow
