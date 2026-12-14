<#
.SYNOPSIS
Utility module for Microsoft 365 Administration Toolkit.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Provides safe execution, date windowing, ZIP packaging, progress, and timing helpers.
.CHANGELOG
1.0.0 Initial production scaffold.
#>
Set-StrictMode -Version Latest
function Split-M365DateRange {
<#.SYNOPSIS
Splits a date range into fixed-size windows.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Used by message trace to enforce 10-day Get-MessageTraceV2 windows.
.PARAMETER StartDate
Start date.
.PARAMETER EndDate
End date.
.PARAMETER WindowDays
Maximum number of days per window.
.EXAMPLE
Split-M365DateRange -StartDate (Get-Date).AddDays(-30) -EndDate (Get-Date) -WindowDays 10
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param([datetime]$StartDate,[datetime]$EndDate,[int]$WindowDays = 10)
    try {
        if ($EndDate -lt $StartDate) { throw 'EndDate must be greater than or equal to StartDate.' }
        $cursor = $StartDate
        while ($cursor -lt $EndDate) {
            $windowEnd = $cursor.AddDays($WindowDays)
            if ($windowEnd -gt $EndDate) { $windowEnd = $EndDate }
            [pscustomobject]@{ Start = $cursor; End = $windowEnd }
            $cursor = $windowEnd
        }
    } catch { Write-Error -ErrorRecord $_ }
}
function Invoke-M365SafeCommand { [CmdletBinding(SupportsShouldProcess=$true)] param([scriptblock]$ScriptBlock) try { & $ScriptBlock } catch { Write-Error -ErrorRecord $_ } }
function Measure-M365Execution { [CmdletBinding()] param([scriptblock]$ScriptBlock) $sw=[Diagnostics.Stopwatch]::StartNew(); try { & $ScriptBlock } finally { $sw.Stop(); $sw.Elapsed } }
function New-M365ZipPackage { [CmdletBinding(SupportsShouldProcess=$true)] param([string]$Path,[string]$DestinationPath) try { if($PSCmdlet.ShouldProcess($DestinationPath,'Create ZIP')){ Compress-Archive -Path $Path -DestinationPath $DestinationPath -Force } } catch { Write-Error -ErrorRecord $_ } }
function Write-M365Progress { [CmdletBinding()] param([string]$Activity,[string]$Status,[int]$PercentComplete) Write-Progress -Activity $Activity -Status $Status -PercentComplete $PercentComplete }
function Get-M365DateWindow { [CmdletBinding()] param([datetime]$StartDate,[datetime]$EndDate) Split-M365DateRange -StartDate $StartDate -EndDate $EndDate -WindowDays 10 }
function Test-M365ShouldProcess { [CmdletBinding(SupportsShouldProcess=$true)] param([string]$Target,[string]$Action) $PSCmdlet.ShouldProcess($Target,$Action) }
Export-ModuleMember -Function *
