<#
.SYNOPSIS
Executable launcher source for Microsoft 365 Administration Toolkit.
.DESCRIPTION
Version: 1.0.1. Author: Christian Grima. This launcher is converted to M365-Toolkit.exe by Build-Exe.ps1 and starts the toolkit console with PowerShell 7.
.PARAMETER ToolkitRoot
Optional toolkit folder. Defaults to the folder that contains the executable.
.EXAMPLE
.\M365-Toolkit.Launcher.ps1
.CHANGELOG
1.0.1 Added executable launcher source.
#>
[CmdletBinding()]
param([string]$ToolkitRoot)
try {
    if (-not $ToolkitRoot) {
        $ToolkitRoot = if ($PSScriptRoot) { $PSScriptRoot } else { Split-Path -Parent ([Diagnostics.Process]::GetCurrentProcess().MainModule.FileName) }
    }
    $entryPoint = Join-Path $ToolkitRoot 'M365-Toolkit.ps1'
    if (-not (Test-Path -Path $entryPoint -PathType Leaf)) {
        throw "Cannot find toolkit entry point: $entryPoint"
    }
    $pwsh = Get-Command pwsh -ErrorAction SilentlyContinue
    if (-not $pwsh) {
        throw 'PowerShell 7 (pwsh) is required. Install it from https://aka.ms/powershell before running this toolkit.'
    }
    & $pwsh.Source -NoLogo -NoProfile -ExecutionPolicy Bypass -File $entryPoint
    exit $LASTEXITCODE
} catch {
    Write-Host "Microsoft 365 Administration Toolkit failed to start: $($_.Exception.Message)" -ForegroundColor Red
    Read-Host 'Press Enter to exit'
    exit 1
}
