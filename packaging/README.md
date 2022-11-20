# DevPulse Buddy — Packaging

## Build and install

```powershell
.\packaging\package.ps1 -Version 1.0.0
```

## Requirements

- .NET 6 SDK
- Windows SDK (for makeappx / signtool if signing)

## Local development install

For unsigned local install:

```powershell
Add-AppxPackage -DevelopmentMode -Register AppxManifest.xml
```

## Data location

- Database: `%AppData%\DevPulseBuddy\devpulse.db`
- Logs: `%AppData%\DevPulseBuddy\logs\`
- Backups: `%AppData%\DevPulseBuddy\backups\`
- Settings: `%AppData%\DevPulseBuddy\settings.json`
