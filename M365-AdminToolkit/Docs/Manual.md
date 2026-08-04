# Manual

Production-ready PowerShell 7 administration console for Exchange Online Level 3 administrators.

**Author:** Christian Grima  
**Version:** 1.0.0  
**License:** MIT

## Features

- Interactive console with Exchange Online, Purview, Entra ID, Reports, and Utilities menus.
- Modular design with Core, Logging, Configuration, HTML, CSV, Exchange, Purview, Entra, Reports, and Utilities modules.
- ExchangeOnlineManagement v3, Microsoft Graph PowerShell SDK, Purview, Teams PowerShell, and optional PnP PowerShell ready.
- Comment-based help for scripts and functions; run `Get-Help` against modules or scripts.
- Logs every execution to `Logs/yyyyMMdd_HHmmss.log`.
- CSV, HTML, Excel-ready, and ZIP report helpers.
- Message trace uses **Get-MessageTraceV2 only** and automatically splits historical searches into 10-day windows.
- Online Archive and MRM diagnostics verify Purview retention policies and holds before concluding mailbox-level issues.

## Quick Start

```powershell
pwsh ./M365-AdminToolkit/M365-Toolkit.ps1
```

## Dependencies

```powershell
Install-Module ExchangeOnlineManagement, Microsoft.Graph, MicrosoftTeams -Scope CurrentUser
Install-Module PnP.PowerShell -Scope CurrentUser # optional
```

## Testing

```powershell
Invoke-Pester ./M365-AdminToolkit/Tests
```

## Operations
Use Exchange tools for mailbox health, message trace, mail flow, archives, permissions, statistics, forwarding, groups, domains, connectors, and full health reports. Use Purview tools for retention, holds, and compliance reports. Use Entra ID tools for MFA, Conditional Access, licenses, and users.

## Windows EXE launcher

Run `pwsh ./M365-AdminToolkit/Build/Build-Exe.ps1 -InstallPS2EXE` on a Windows workstation to generate `Dist/M365-Toolkit.exe`. The executable launches the modular console and requires PowerShell 7 to be installed on the target workstation.
