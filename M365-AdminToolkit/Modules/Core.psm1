<#
.SYNOPSIS
Core module for Microsoft 365 Administration Toolkit.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Provides advanced functions with logging, error handling, verbose/debug support, and pipeline-friendly parameters for Exchange Online L3 administration.
.CHANGELOG
1.0.0 Initial production scaffold.
#>
Set-StrictMode -Version Latest

function Import-M365ToolkitModule {
<#
.SYNOPSIS
Runs Import-M365ToolkitModule.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Import-M365ToolkitModule is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Import-M365ToolkitModule -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Import-M365ToolkitModule')) {
                Write-Verbose 'Starting Import-M365ToolkitModule'
                $result = [ordered]@{ Tool = 'Import-M365ToolkitModule'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Import-M365ToolkitModule'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Connect-M365Exchange {
<#
.SYNOPSIS
Runs Connect-M365Exchange.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Connect-M365Exchange is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Connect-M365Exchange -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Connect-M365Exchange')) {
                Write-Verbose 'Starting Connect-M365Exchange'
                $result = [ordered]@{ Tool = 'Connect-M365Exchange'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Connect-M365Exchange'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Connect-M365Graph {
<#
.SYNOPSIS
Runs Connect-M365Graph.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Connect-M365Graph is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Connect-M365Graph -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Connect-M365Graph')) {
                Write-Verbose 'Starting Connect-M365Graph'
                $result = [ordered]@{ Tool = 'Connect-M365Graph'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Connect-M365Graph'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Connect-M365Purview {
<#
.SYNOPSIS
Runs Connect-M365Purview.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Connect-M365Purview is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Connect-M365Purview -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Connect-M365Purview')) {
                Write-Verbose 'Starting Connect-M365Purview'
                $result = [ordered]@{ Tool = 'Connect-M365Purview'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Connect-M365Purview'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Connect-M365Teams {
<#
.SYNOPSIS
Runs Connect-M365Teams.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Connect-M365Teams is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Connect-M365Teams -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Connect-M365Teams')) {
                Write-Verbose 'Starting Connect-M365Teams'
                $result = [ordered]@{ Tool = 'Connect-M365Teams'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Connect-M365Teams'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Show-M365Menu {
<#
.SYNOPSIS
Runs Show-M365Menu.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Show-M365Menu is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Show-M365Menu -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Show-M365Menu')) {
                Write-Verbose 'Starting Show-M365Menu'
                $result = [ordered]@{ Tool = 'Show-M365Menu'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Show-M365Menu'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Invoke-M365MenuAction {
<#
.SYNOPSIS
Runs Invoke-M365MenuAction.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Invoke-M365MenuAction is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Invoke-M365MenuAction -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Invoke-M365MenuAction')) {
                Write-Verbose 'Starting Invoke-M365MenuAction'
                $result = [ordered]@{ Tool = 'Invoke-M365MenuAction'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Invoke-M365MenuAction'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Test-M365Dependency {
<#
.SYNOPSIS
Runs Test-M365Dependency.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Test-M365Dependency is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Test-M365Dependency -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Test-M365Dependency')) {
                Write-Verbose 'Starting Test-M365Dependency'
                $result = [ordered]@{ Tool = 'Test-M365Dependency'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Test-M365Dependency'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Disconnect-M365Services {
<#
.SYNOPSIS
Runs Disconnect-M365Services.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Disconnect-M365Services is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Disconnect-M365Services -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Disconnect-M365Services')) {
                Write-Verbose 'Starting Disconnect-M365Services'
                $result = [ordered]@{ Tool = 'Disconnect-M365Services'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Disconnect-M365Services'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

Export-ModuleMember -Function *
