<#
.SYNOPSIS
Builds M365-Toolkit.exe for Windows administrators.
.DESCRIPTION
Version: 1.0.1. Author: Christian Grima. Uses the PS2EXE module to convert Build/M365-Toolkit.Launcher.ps1 into a console executable at Dist/M365-Toolkit.exe. The generated executable is a launcher and keeps the toolkit modular by running M365-Toolkit.ps1 from the same folder.
.PARAMETER OutputPath
Destination executable path.
.PARAMETER InstallPS2EXE
Installs PS2EXE for the current user when the module is missing.
.EXAMPLE
pwsh ./M365-AdminToolkit/Build/Build-Exe.ps1 -InstallPS2EXE
.EXAMPLE
pwsh ./M365-AdminToolkit/Build/Build-Exe.ps1 -OutputPath ./M365-AdminToolkit/Dist/M365-Toolkit.exe
.CHANGELOG
1.0.1 Added repeatable EXE build workflow.
#>
[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$OutputPath = (Join-Path (Split-Path -Parent $PSScriptRoot) 'Dist/M365-Toolkit.exe'),
    [switch]$InstallPS2EXE
)
$ErrorActionPreference = 'Continue'
try {
    $toolkitRoot = Split-Path -Parent $PSScriptRoot
    $launcher = Join-Path $PSScriptRoot 'M365-Toolkit.Launcher.ps1'
    if (-not (Test-Path -Path $launcher -PathType Leaf)) { throw "Launcher source not found: $launcher" }

    if (-not (Get-Module -ListAvailable -Name ps2exe)) {
        if ($InstallPS2EXE) {
            Install-Module ps2exe -Scope CurrentUser -Force -AllowClobber -ErrorAction Stop
        } else {
            throw 'The ps2exe module is required. Re-run with -InstallPS2EXE or install it with: Install-Module ps2exe -Scope CurrentUser'
        }
    }

    $outputFolder = Split-Path -Parent $OutputPath
    if (-not (Test-Path -Path $outputFolder)) { New-Item -Path $outputFolder -ItemType Directory -Force | Out-Null }
    Import-Module ps2exe -ErrorAction Stop

    if ($PSCmdlet.ShouldProcess($OutputPath, 'Build Microsoft 365 Administration Toolkit executable')) {
        Invoke-ps2exe -InputFile $launcher -OutputFile $OutputPath -NoConsole:$false -Title 'Microsoft 365 Administration Toolkit' -Description 'Microsoft 365 Administration Toolkit launcher' -Company 'Christian Grima' -Product 'M365 Admin Toolkit' -Copyright 'Copyright (c) 2026 Christian Grima' -Version '1.0.1'
        Write-Host "Created executable: $OutputPath" -ForegroundColor Green
        Write-Host "Copy the executable beside M365-Toolkit.ps1 in $toolkitRoot, or keep the default Dist output and package it with the toolkit folder." -ForegroundColor Cyan
    }
} catch {
    Write-Host "Failed to build executable: $($_.Exception.Message)" -ForegroundColor Red
    Write-Error -ErrorRecord $_
    exit 1
}
