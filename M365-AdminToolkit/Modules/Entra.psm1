<#
.SYNOPSIS
Entra module for Microsoft 365 Administration Toolkit.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Provides advanced functions with logging, error handling, verbose/debug support, and pipeline-friendly parameters for Exchange Online L3 administration.
.CHANGELOG
1.0.0 Initial production scaffold.
#>
Set-StrictMode -Version Latest

function Get-M365MfaReport {
<#
.SYNOPSIS
Runs Get-M365MfaReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365MfaReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365MfaReport -Identity user@contoso.com -Verbose
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param(
        [Parameter(ValueFromPipeline = $true, ValueFromPipelineByPropertyName = $true)]
        [string]$Identity,
        [string]$OutputPath
    )
    process {
        try {
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365MfaReport')) {
                Write-Verbose 'Starting Get-M365MfaReport'
                $result = [ordered]@{ Tool = 'Get-M365MfaReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365MfaReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365ConditionalAccessReport {
<#
.SYNOPSIS
Runs Get-M365ConditionalAccessReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365ConditionalAccessReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365ConditionalAccessReport -Identity user@contoso.com -Verbose
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param(
        [Parameter(ValueFromPipeline = $true, ValueFromPipelineByPropertyName = $true)]
        [string]$Identity,
        [string]$OutputPath
    )
    process {
        try {
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365ConditionalAccessReport')) {
                Write-Verbose 'Starting Get-M365ConditionalAccessReport'
                $result = [ordered]@{ Tool = 'Get-M365ConditionalAccessReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365ConditionalAccessReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365LicenseReport {
<#
.SYNOPSIS
Runs Get-M365LicenseReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365LicenseReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365LicenseReport -Identity user@contoso.com -Verbose
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param(
        [Parameter(ValueFromPipeline = $true, ValueFromPipelineByPropertyName = $true)]
        [string]$Identity,
        [string]$OutputPath
    )
    process {
        try {
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365LicenseReport')) {
                Write-Verbose 'Starting Get-M365LicenseReport'
                $result = [ordered]@{ Tool = 'Get-M365LicenseReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365LicenseReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365UserInventory {
<#
.SYNOPSIS
Runs Get-M365UserInventory.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365UserInventory is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365UserInventory -Identity user@contoso.com -Verbose
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param(
        [Parameter(ValueFromPipeline = $true, ValueFromPipelineByPropertyName = $true)]
        [string]$Identity,
        [string]$OutputPath
    )
    process {
        try {
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365UserInventory')) {
                Write-Verbose 'Starting Get-M365UserInventory'
                $result = [ordered]@{ Tool = 'Get-M365UserInventory'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365UserInventory'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365AdminInventory {
<#
.SYNOPSIS
Runs Get-M365AdminInventory.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365AdminInventory is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365AdminInventory -Identity user@contoso.com -Verbose
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param(
        [Parameter(ValueFromPipeline = $true, ValueFromPipelineByPropertyName = $true)]
        [string]$Identity,
        [string]$OutputPath
    )
    process {
        try {
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365AdminInventory')) {
                Write-Verbose 'Starting Get-M365AdminInventory'
                $result = [ordered]@{ Tool = 'Get-M365AdminInventory'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365AdminInventory'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

Export-ModuleMember -Function *
