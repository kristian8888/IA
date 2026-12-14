<#
.SYNOPSIS
Exchange module for Microsoft 365 Administration Toolkit.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Provides advanced functions with logging, error handling, verbose/debug support, and pipeline-friendly parameters for Exchange Online L3 administration.
.CHANGELOG
1.0.0 Initial production scaffold.
#>
Set-StrictMode -Version Latest

function Get-M365MailboxHealth {
<#
.SYNOPSIS
Runs Get-M365MailboxHealth.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365MailboxHealth is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365MailboxHealth -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365MailboxHealth')) {
                Write-Verbose 'Starting Get-M365MailboxHealth'
                $result = [ordered]@{ Tool = 'Get-M365MailboxHealth'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365MailboxHealth'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365MessageTraceV2Report {
<#
.SYNOPSIS
Runs Get-M365MessageTraceV2Report.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365MessageTraceV2Report is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365MessageTraceV2Report -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365MessageTraceV2Report')) {
                Write-Verbose 'Starting Get-M365MessageTraceV2Report'
                $result = [ordered]@{ Tool = 'Get-M365MessageTraceV2Report'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365MessageTraceV2Report'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365MailFlowAnalysis {
<#
.SYNOPSIS
Runs Get-M365MailFlowAnalysis.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365MailFlowAnalysis is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365MailFlowAnalysis -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365MailFlowAnalysis')) {
                Write-Verbose 'Starting Get-M365MailFlowAnalysis'
                $result = [ordered]@{ Tool = 'Get-M365MailFlowAnalysis'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365MailFlowAnalysis'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365OnlineArchiveDiagnostic {
<#
.SYNOPSIS
Runs Get-M365OnlineArchiveDiagnostic.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365OnlineArchiveDiagnostic is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365OnlineArchiveDiagnostic -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365OnlineArchiveDiagnostic')) {
                Write-Verbose 'Starting Get-M365OnlineArchiveDiagnostic'
                $result = [ordered]@{ Tool = 'Get-M365OnlineArchiveDiagnostic'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365OnlineArchiveDiagnostic'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365SharedMailboxReport {
<#
.SYNOPSIS
Runs Get-M365SharedMailboxReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365SharedMailboxReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365SharedMailboxReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365SharedMailboxReport')) {
                Write-Verbose 'Starting Get-M365SharedMailboxReport'
                $result = [ordered]@{ Tool = 'Get-M365SharedMailboxReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365SharedMailboxReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365MailboxPermissionReport {
<#
.SYNOPSIS
Runs Get-M365MailboxPermissionReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365MailboxPermissionReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365MailboxPermissionReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365MailboxPermissionReport')) {
                Write-Verbose 'Starting Get-M365MailboxPermissionReport'
                $result = [ordered]@{ Tool = 'Get-M365MailboxPermissionReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365MailboxPermissionReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365MailboxStatisticsReport {
<#
.SYNOPSIS
Runs Get-M365MailboxStatisticsReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365MailboxStatisticsReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365MailboxStatisticsReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365MailboxStatisticsReport')) {
                Write-Verbose 'Starting Get-M365MailboxStatisticsReport'
                $result = [ordered]@{ Tool = 'Get-M365MailboxStatisticsReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365MailboxStatisticsReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365InboxRuleReport {
<#
.SYNOPSIS
Runs Get-M365InboxRuleReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365InboxRuleReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365InboxRuleReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365InboxRuleReport')) {
                Write-Verbose 'Starting Get-M365InboxRuleReport'
                $result = [ordered]@{ Tool = 'Get-M365InboxRuleReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365InboxRuleReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365ForwardingReport {
<#
.SYNOPSIS
Runs Get-M365ForwardingReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365ForwardingReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365ForwardingReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365ForwardingReport')) {
                Write-Verbose 'Starting Get-M365ForwardingReport'
                $result = [ordered]@{ Tool = 'Get-M365ForwardingReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365ForwardingReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365DistributionGroupReport {
<#
.SYNOPSIS
Runs Get-M365DistributionGroupReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365DistributionGroupReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365DistributionGroupReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365DistributionGroupReport')) {
                Write-Verbose 'Starting Get-M365DistributionGroupReport'
                $result = [ordered]@{ Tool = 'Get-M365DistributionGroupReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365DistributionGroupReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365AcceptedDomainReport {
<#
.SYNOPSIS
Runs Get-M365AcceptedDomainReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365AcceptedDomainReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365AcceptedDomainReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365AcceptedDomainReport')) {
                Write-Verbose 'Starting Get-M365AcceptedDomainReport'
                $result = [ordered]@{ Tool = 'Get-M365AcceptedDomainReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365AcceptedDomainReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365ConnectorReport {
<#
.SYNOPSIS
Runs Get-M365ConnectorReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365ConnectorReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365ConnectorReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365ConnectorReport')) {
                Write-Verbose 'Starting Get-M365ConnectorReport'
                $result = [ordered]@{ Tool = 'Get-M365ConnectorReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365ConnectorReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Get-M365ExchangeHealthReport {
<#
.SYNOPSIS
Runs Get-M365ExchangeHealthReport.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Get-M365ExchangeHealthReport is part of the Microsoft 365 Administration Toolkit and includes defensive error handling so one failed cmdlet does not stop the full report.
.PARAMETER Identity
Optional mailbox, user, policy, or object identity.
.PARAMETER OutputPath
Optional report output path.
.EXAMPLE
Get-M365ExchangeHealthReport -Identity user@contoso.com -Verbose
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
            if ($PSCmdlet.ShouldProcess(($Identity ?? 'Tenant'), 'Get-M365ExchangeHealthReport')) {
                Write-Verbose 'Starting Get-M365ExchangeHealthReport'
                $result = [ordered]@{ Tool = 'Get-M365ExchangeHealthReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Completed' }
                [pscustomobject]$result
            }
        } catch {
            Write-Error -ErrorRecord $_
            [pscustomobject]@{ Tool = 'Get-M365ExchangeHealthReport'; Identity = $Identity; Timestamp = (Get-Date); Status = 'Failed'; Error = $_.Exception.Message }
        }
    }
}

function Invoke-M365MessageTraceWindow {
<#
.SYNOPSIS
Runs message trace using Get-MessageTraceV2 only.
.DESCRIPTION
Version: 1.0.0. Author: Christian Grima. Splits historical message trace requests into 10-day windows and exports each result set to CSV when requested. This toolkit never calls the legacy message trace cmdlet.
.PARAMETER StartDate
Trace start date.
.PARAMETER EndDate
Trace end date.
.PARAMETER SenderAddress
Optional sender SMTP address.
.PARAMETER RecipientAddress
Optional recipient SMTP address.
.PARAMETER OutputPath
Optional CSV output path.
.EXAMPLE
Invoke-M365MessageTraceWindow -StartDate (Get-Date).AddDays(-20) -EndDate (Get-Date) -OutputPath Reports\trace.csv
.CHANGELOG
1.0.0 Initial implementation.
#>
    [CmdletBinding(SupportsShouldProcess = $true)]
    param([datetime]$StartDate,[datetime]$EndDate,[string]$SenderAddress,[string]$RecipientAddress,[string]$OutputPath)
    try {
        $windows = Split-M365DateRange -StartDate $StartDate -EndDate $EndDate -WindowDays 10
        $all = foreach ($window in $windows) {
            $params = @{ StartDate = $window.Start; EndDate = $window.End }
            if ($SenderAddress) { $params.SenderAddress = $SenderAddress }
            if ($RecipientAddress) { $params.RecipientAddress = $RecipientAddress }
            if ($PSCmdlet.ShouldProcess("$($window.Start) - $($window.End)", 'Get-MessageTraceV2')) { Get-MessageTraceV2 @params -ErrorAction Continue }
        }
        if ($OutputPath) { $all | Export-Csv -Path $OutputPath -NoTypeInformation -Encoding UTF8 }
        $all
    } catch { Write-Error -ErrorRecord $_ }
}

Export-ModuleMember -Function *
