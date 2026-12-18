$ErrorActionPreference = 'Stop'

$projectDirectory = Join-Path $PSScriptRoot '..\sln\NBAHoopAlerts.Cli'
$publishDirectory = Join-Path $projectDirectory 'bin\Release\net11.0-windows10.0.19041.0\win-x64\publish'
$requiredFiles = @(
    'nba-hoop.exe',
    'appsettings.json',
    'Assets\nba-notification-logo.png'
)

if (-not (Test-Path -LiteralPath $publishDirectory -PathType Container)) {
    throw "Publish folder not found: $publishDirectory. Run dotnet publish first."
}

foreach ($requiredFile in $requiredFiles) {
    $path = Join-Path $publishDirectory $requiredFile
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required publish file not found: $path"
    }
}

$runningInstances = Get-Process -Name 'nba-hoop' -ErrorAction SilentlyContinue
if ($runningInstances) {
    throw 'NBA Hoop Alerts is already running. Stop it with Ctrl+C, then run this script again.'
}

$installDirectory = Join-Path $env:LOCALAPPDATA 'Programs\NBAHoopAlerts'
New-Item -ItemType Directory -Path $installDirectory -Force | Out-Null
Copy-Item -Path (Join-Path $publishDirectory '*') -Destination $installDirectory -Recurse -Force

$executablePath = Join-Path $installDirectory 'nba-hoop.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
if (-not (Test-Path -Path $runKey)) {
    New-Item -Path $runKey -Force | Out-Null
}

New-ItemProperty -Path $runKey -Name 'NBA Hoop Alerts' `
    -Value ('"{0}" --background' -f $executablePath) -PropertyType String -Force | Out-Null

# Remove the shortcut created by the previous installer to avoid starting twice.
$startupDirectory = [Environment]::GetFolderPath([Environment+SpecialFolder]::Startup)
$shortcutPath = Join-Path $startupDirectory 'NBA Hoop Alerts.lnk'
if (Test-Path -LiteralPath $shortcutPath) {
    $oldShortcut = (New-Object -ComObject WScript.Shell).CreateShortcut($shortcutPath)
    if ($oldShortcut.Arguments -like '*start-hidden.vbs*') {
        Remove-Item -LiteralPath $shortcutPath
    }
}

Start-Process -FilePath $executablePath -ArgumentList '--background' -WindowStyle Hidden

Write-Host 'NBA Hoop Alerts is installed and running in the background.'
Write-Host "Installed files: $installDirectory"
Write-Host "Startup entry:   $runKey\NBA Hoop Alerts"
