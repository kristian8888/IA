<#
.SYNOPSIS
HoldsAnalyzer administration tool.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Runs the HoldsAnalyzer workflow from the Microsoft 365 Administration Toolkit.
.PARAMETER Identity
Optional target identity.
.EXAMPLE
.\HoldsAnalyzer.ps1 -Identity user@contoso.com
.CHANGELOG
1.0.0 Initial implementation.
#>
[CmdletBinding(SupportsShouldProcess = $true)]
param([Parameter(ValueFromPipeline=$true)][string]$Identity)
Import-Module "$PSScriptRoot\..\Modules\Core.psm1" -Force
Import-Module "$PSScriptRoot\..\Modules\Purview.psm1" -Force
try { Get-M365HoldsAnalyzerReport -Identity $Identity -Verbose:$VerbosePreference } catch { Write-Error -ErrorRecord $_ }
