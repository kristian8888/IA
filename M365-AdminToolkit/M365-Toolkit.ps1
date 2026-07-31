<#
.SYNOPSIS
Microsoft 365 Administration Toolkit interactive console.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Production-oriented PowerShell 7 console for Exchange Online L3 administrators with Exchange, Purview, Entra ID, reporting, logging, and utilities menus.
.PARAMETER ConfigPath
Path to Config/config.json.
.EXAMPLE
.\M365-Toolkit.ps1
.CHANGELOG
1.0.0 Initial implementation.
#>
[CmdletBinding(SupportsShouldProcess = $true)]
param([string]$ConfigPath = "$PSScriptRoot/Config/config.json")
$ErrorActionPreference = 'Continue'
$modulePath = Join-Path $PSScriptRoot 'Modules'
Get-ChildItem -Path $modulePath -Filter '*.psm1' | ForEach-Object { Import-Module $_.FullName -Force }
$script:StartTime = Get-Date
Initialize-M365Log -OutputPath (Join-Path $PSScriptRoot 'Logs') | Out-Null
do {
    Clear-Host
    Write-Host 'Microsoft 365 Administration Toolkit' -ForegroundColor Cyan
    Write-Host '1 Exchange Online' -ForegroundColor Yellow
    Write-Host '2 Purview' -ForegroundColor Yellow
    Write-Host '3 Entra ID' -ForegroundColor Yellow
    Write-Host '4 Reports' -ForegroundColor Yellow
    Write-Host '5 Utilities' -ForegroundColor Yellow
    Write-Host '0 Exit' -ForegroundColor Yellow
    $choice = Read-Host 'Select an option'
    try {
        switch ($choice) {
            '1' { Show-M365Menu -Identity 'Exchange Online' }
            '2' { Show-M365Menu -Identity 'Purview' }
            '3' { Show-M365Menu -Identity 'Entra ID' }
            '4' { Show-M365Menu -Identity 'Reports' }
            '5' { Show-M365Menu -Identity 'Utilities' }
            '0' { Write-Host 'Goodbye.' -ForegroundColor Green }
            default { Write-Host 'Invalid option.' -ForegroundColor Red }
        }
    } catch { Write-M365Error -Identity $_.Exception.Message }
    Write-Progress -Activity 'Toolkit execution' -Status 'Menu cycle complete' -PercentComplete 100
} until ($choice -eq '0')
Write-Host "Execution time: $((Get-Date) - $script:StartTime)" -ForegroundColor Cyan
