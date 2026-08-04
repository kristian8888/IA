<#
.SYNOPSIS
Logging module for Microsoft 365 Administration Toolkit.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Creates timestamped Logs/yyyyMMdd_HHmmss.log files and exposes consistent success, warning, and error output helpers.
.CHANGELOG
1.0.0 Initial production scaffold.
#>
Set-StrictMode -Version Latest
$script:M365LogPath = $null
function Initialize-M365Log {
<#.SYNOPSIS
Creates a timestamped toolkit log file.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Ensures every execution creates Logs/yyyyMMdd_HHmmss.log.
.PARAMETER OutputPath
Folder where the log file is created.
.EXAMPLE
Initialize-M365Log -OutputPath .\Logs
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param([string]$OutputPath = 'Logs')
    try {
        if (-not (Test-Path $OutputPath)) { New-Item -Path $OutputPath -ItemType Directory -Force | Out-Null }
        $script:M365LogPath = Join-Path $OutputPath ("{0}.log" -f (Get-Date -Format 'yyyyMMdd_HHmmss'))
        if ($PSCmdlet.ShouldProcess($script:M365LogPath, 'Create log file')) { New-Item -Path $script:M365LogPath -ItemType File -Force | Out-Null }
        $script:M365LogPath
    } catch { Write-Error -ErrorRecord $_ }
}
function Write-M365Log {
<#.SYNOPSIS
Writes a message to the current toolkit log.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Adds timestamp, level, and message text without stopping execution on logging errors.
.PARAMETER Message
Message to write.
.PARAMETER Level
Log level.
.EXAMPLE
Write-M365Log -Message 'Connected' -Level Information
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param([Parameter(ValueFromPipeline = $true)][string]$Message,[ValidateSet('Information','Warning','Error','Debug')][string]$Level = 'Information')
    process { try { if ($script:M365LogPath) { Add-Content -Path $script:M365LogPath -Value "$(Get-Date -Format o) [$Level] $Message" } } catch { Write-Verbose $_.Exception.Message } }
}
function Write-M365Success { [CmdletBinding()] param([string]$Identity) Write-Host $Identity -ForegroundColor Green; Write-M365Log -Message $Identity -Level Information }
function Write-M365Warning { [CmdletBinding()] param([string]$Identity) Write-Host $Identity -ForegroundColor Yellow; Write-M365Log -Message $Identity -Level Warning }
function Write-M365Error { [CmdletBinding()] param([string]$Identity) Write-Host $Identity -ForegroundColor Red; Write-M365Log -Message $Identity -Level Error }
function Get-M365ExecutionTimer { [CmdletBinding()] param() Get-Date }
function Stop-M365ExecutionTimer { [CmdletBinding()] param([datetime]$StartTime) (Get-Date) - $StartTime }
Export-ModuleMember -Function *
