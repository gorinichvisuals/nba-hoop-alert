# NBA Hoop Alerts

Windows CLI that tracks NBA teams using BALLDONTLIE, saves upcoming games locally, and sends Windows notifications. Background workers refresh the schedule, remove old games, and check for notifications at the configured local time.

## Requirements

- Windows x64 and the .NET 11 SDK.
- A [BALLDONTLIE](https://www.balldontlie.io/) API key with access to NBA games.
- [Windows App SDK Runtime](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/downloads) for x64. Use a runtime matching the project's Microsoft.WindowsAppSDK version and release channel (currently 2.7.2).

## Install from the repository

Run these commands in PowerShell from the repository root.

1. Create the local settings file if it does not exist.

   ```powershell
   if (-not (Test-Path .\sln\NBAHoopAlerts.Cli\appsettings.json)) { Copy-Item .\sln\NBAHoopAlerts.Cli\appsettings.example.json .\sln\NBAHoopAlerts.Cli\appsettings.json }
   ```

2. Open the file and replace `YOUR_BALLDONTLIE_API_KEY` with your key. The local file is ignored by Git.

   ```powershell
   notepad .\sln\NBAHoopAlerts.Cli\appsettings.json
   ```

   The example contains the API URL, refresh and cleanup intervals, notification time and window. Notification time uses the computer's local time.

3. Add a team before starting the background workers.

   ```powershell
   dotnet run --project .\sln\NBAHoopAlerts.Cli\NBAHoopAlerts.Cli.csproj -- add-team "New York Knicks"
   ```

4. Publish and install the app.

   ```powershell
   dotnet publish .\sln\NBAHoopAlerts.Cli\NBAHoopAlerts.Cli.csproj -c Release -r win-x64 --self-contained false; if ($LASTEXITCODE -eq 0) { powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Install-Local.ps1 }
   ```

   The installer copies the published files to `%LOCALAPPDATA%\Programs\NBAHoopAlerts`, registers startup for the current user, and starts the app in the background.

5. Add the installed folder to your user PATH so `nba-hoop` works from any directory. This also updates the current PowerShell session.

   ```powershell
   $installDir = "$env:LOCALAPPDATA\Programs\NBAHoopAlerts"; $userPath = [string][Environment]::GetEnvironmentVariable('Path', 'User'); if (($userPath -split ';') -notcontains $installDir) { [Environment]::SetEnvironmentVariable('Path', (($userPath.TrimEnd(';'), $installDir) -join ';').TrimStart(';'), 'User') }; if (($env:Path -split ';') -notcontains $installDir) { $env:Path += ";$installDir" }
   ```

6. Verify the CLI and tracked teams.

   ```powershell
   nba-hoop versions
   nba-hoop teams
   ```

## Commands

| Command | Purpose |
| --- | --- |
| `nba-hoop status` | Check that the CLI is available. |
| `nba-hoop versions` | Show the app and .NET runtime versions. |
| `nba-hoop add-team "New York Knicks"` | Track a team. |
| `nba-hoop remove-team "New York Knicks"` | Stop tracking a team. |
| `nba-hoop teams` | List tracked teams. |

The background worker refreshes games on its configured interval. Teams and games are stored in `%LOCALAPPDATA%\NBAHoopAlerts\teams.json` and `matches.json`.

## Run directly from source

For console logs, start the workers with the command below and stop them with Ctrl+C. Avoid running this alongside the installed background instance.

```powershell
dotnet run --project .\sln\NBAHoopAlerts.Cli\NBAHoopAlerts.Cli.csproj
```

To invoke a CLI command from source, pass it after `--`.

```powershell
dotnet run --project .\sln\NBAHoopAlerts.Cli\NBAHoopAlerts.Cli.csproj -- teams
```

## Reinstall after changes

Stop the installed process, then publish and run the installer again.

```powershell
Get-Process nba-hoop -ErrorAction SilentlyContinue | Stop-Process; dotnet publish .\sln\NBAHoopAlerts.Cli\NBAHoopAlerts.Cli.csproj -c Release -r win-x64 --self-contained false; if ($LASTEXITCODE -eq 0) { powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Install-Local.ps1 }
```
