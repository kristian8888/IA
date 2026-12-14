# Microsoft 365 Administration Toolkit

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


## Build the Windows EXE launcher

The toolkit stays modular, so the EXE is a launcher that starts `M365-Toolkit.ps1` with PowerShell 7 from the toolkit folder. Build it on Windows with:

```powershell
pwsh ./M365-AdminToolkit/Build/Build-Exe.ps1 -InstallPS2EXE
```

The default output is `M365-AdminToolkit/Dist/M365-Toolkit.exe`. Keep the generated EXE with the toolkit folder so modules, configuration, reports, and logs remain available.

## Testing

```powershell
Invoke-Pester ./M365-AdminToolkit/Tests
```
