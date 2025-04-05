# DevPulse Buddy — v2.0.0

Lightweight always-on-top Windows overlay for developer task and time tracking. One-click context switching, quick note capture, meeting mode, and deterministic standup generation — all local, no account required.

## Features

- Compact overlay shows active project, task, and live timer
- One-click task switching auto-stops the current session
- Global hotkey (Ctrl+Shift+Space) for quick notes from any app
- Meeting mode with timestamped note-taking
- Blocker tracking with severity levels and carry-forward
- Rule-based standup generator — Yesterday / Today / Blockers
- Markdown and plain text export
- Optional Slack webhook for standup posting
- Local analytics — weekly focus time by project, blocker trend
- Settings page with startup-on-login and reminder configuration

## Install

1. Run `.\packaging\package.ps1 -Version 2.0.0` to build the publishable output.
2. Or open `DevPulseBuddy.sln` in Visual Studio 2022 or later and press F5.

## Requirements

- Windows 10 or 11
- .NET 9 SDK (for building)
- .NET 9 Runtime (for running)

## Data location

- Database: `%AppData%\DevPulseBuddy\devpulse.db`
- Settings: `%AppData%\DevPulseBuddy\settings.json`
- Logs: `%AppData%\DevPulseBuddy\logs\`
- Backups: `%AppData%\DevPulseBuddy\backups\`

## Keyboard shortcuts

| Shortcut | Action |
|---|---|
| Ctrl+Shift+Space | Open quick capture |
| Ctrl+P (in overlay) | Open command palette |

## Optional: Slack integration

Add your Slack incoming webhook URL in Settings to enable one-click standup posting.

## Release notes

See `docs/release-checklist.md` for what was verified in this release.
