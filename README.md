# DevPulse Buddy

> A lightweight always-on-top Windows overlay that helps developers switch tasks quickly, track focused time by project, capture meeting notes and blockers, and auto-generate standup updates from structured entries.

**Local-first. No account. No cloud dependency.**

---

## What it does

DevPulse Buddy lives in your system tray and gives you a compact floating overlay to manage your workday without leaving your code editor.

- **Time tracking** — pick a project and task, press Start. The timer runs. Switch tasks in one click without losing context.
- **Pause and resume** — step away mid-session and pick up exactly where you left off.
- **Quick notes** — press `Ctrl+Shift+Space` from any app to jot a note linked to your active session.
- **Meeting mode** — timestamped note-taking during meetings, tied to your project.
- **Blockers** — log blockers with severity levels (low / medium / high), resolve them, carry unresolved ones forward to the next day.
- **Standup generator** — rule-based, deterministic. Builds Yesterday / Today / Blockers from your structured session data. No AI guesswork.
- **Export** — copy standup text to clipboard, export as Markdown or `.txt`, or post directly to Slack via webhook.
- **Analytics** — weekly focus time by project, blocker trend over the last 7 days.
- **System theme** — adapts to Windows dark or light mode automatically.

---

## Getting started

### Build from source

```powershell
# requires .NET 9 SDK
git clone <this-repo>
cd DevPulse
dotnet build DevPulseBuddy.sln
dotnet run --project src/DevPulseBuddy.App
```

### Run tests

```powershell
dotnet test tests/DevPulseBuddy.Tests
```

### Release build

```powershell
dotnet build src/DevPulseBuddy.App --configuration Release
.\src\DevPulseBuddy.App\bin\Release\net9.0-windows\DevPulseBuddy.exe
```

---

## Requirements

- Windows 10 or 11
- .NET 9 Runtime ([download](https://dotnet.microsoft.com/download/dotnet/9.0))
- .NET 9 SDK (build only)

---

## First run

On first launch a welcome popup walks you through the three setup steps:

1. Create a project (tray icon → Projects)
2. Add a task and start the timer
3. Use `Ctrl+Shift+Space` for notes, generate your standup from the tray

---

## Keyboard shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl+Shift+Space` | Quick note capture (works from any app) |
| `Ctrl+P` (overlay focused) | Command palette |
| Double-click tray icon | Show overlay |

---

## Overlay buttons

| Button | State | Action |
|---|---|---|
| ▶ Start | Idle | Start a new session for the selected project/task |
| ▶ Resume | Paused | Resume the paused session |
| ⏸ Pause | Running | Pause — paused time is not counted in session duration |
| ■ Stop | Running or paused | End the session and save it |

---

## Data location

All data is stored locally under your Windows user profile — no external servers involved.

| Path | Contents |
|---|---|
| `%AppData%\DevPulseBuddy\devpulse.db` | SQLite database (sessions, notes, blockers) |
| `%AppData%\DevPulseBuddy\settings.json` | App settings |
| `%AppData%\DevPulseBuddy\backups\` | Automatic DB backups |
| `%AppData%\DevPulseBuddy\logs\` | Daily rolling log files |
| `%AppData%\DevPulseBuddy\crashes\` | Crash reports |

---

## Optional integrations

### Slack webhook

Add your Slack Incoming Webhook URL in Settings to post standup messages directly to a channel with one click.

### Start with Windows

Enable "Start DevPulse Buddy with Windows" in Settings to have the overlay ready when you sit down.

---

## Project structure

```
DevPulseBuddy.sln
src/
  DevPulseBuddy.App/      WPF shell, overlay, tray, views, view models
  DevPulseBuddy.Core/     Domain models, timer service, summary engine
  DevPulseBuddy.Data/     SQLite repositories, migrations, bootstrapping
tests/
  DevPulseBuddy.Tests/    xUnit integration tests (real SQLite in-memory DB)
packaging/
  package.ps1             Release build script
docs/
  release-checklist.md    Verified items for each release
```

---

## Architecture notes

- **No cloud, no external accounts** — everything is SQLite on disk
- **Light MVVM** — hand-rolled `ViewModelBase` and `RelayCommand`, no MVVM framework
- **Dapper** — direct SQL, no ORM
- **FluentMigrator** — schema migrations with a version table
- **Serilog 4** — rolling daily log files
- **xUnit 2.9** — integration tests against real SQLite DB, no mocking

---

## Changelog

| Version | Date | Notes |
|---|---|---|
| v2.0.0 | Apr 2025 | Upgraded to .NET 9, C# 12 primary constructors, session tags, daily goals migration |
| v1.0.0 | Jan 2023 | Initial release — overlay, timer, notes, blockers, standup generator, MSIX packaging |
