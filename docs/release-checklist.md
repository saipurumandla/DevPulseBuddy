# DevPulse Buddy — Release Checklist v1.0.0

## Pre-release

- [ ] All smoke tests pass (`dotnet test`)
- [ ] App starts on fresh Windows install with no existing data
- [ ] DB migration runs cleanly from clean install
- [ ] Tray icon visible and functional
- [ ] Timer start/stop/switch works end-to-end
- [ ] Quick note capture hotkey (Ctrl+Shift+Space) opens window
- [ ] Standup generator produces expected output from test data
- [ ] Markdown export writes a valid .md file
- [ ] Settings persist across restarts
- [ ] Crash log written on forced exception
- [ ] Backup created at `%AppData%\DevPulseBuddy\backups\`

## Packaging

- [ ] `.\packaging\package.ps1 -Version 1.0.0` completes without error
- [ ] Published binaries include .NET 6 runtime reference
- [ ] Installer runs on a clean VM

## Release

- [ ] Tag `v1.0.0` on main branch
- [ ] Update README with version and install instructions
- [ ] Archive release notes

## Known limitations in v1.0

- Slack webhook posting requires manual URL configuration
- No automatic crash report submission (local files only)
- Single-user only — no shared project support
- MSIX signing requires developer certificate for distribution outside own machine
