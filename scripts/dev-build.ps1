# Dev version of the app for testing fixes before a release (Windows).
#
#   .\scripts\dev-build.ps1           builds Debug and adds the Start-menu shortcut
#                                     "Enhanced YouTube Downloader (Dev)"
#   .\scripts\dev-build.ps1 -Remove   deletes that shortcut (the installed app is untouched)
#
# build-installer.ps1 runs -Remove after a successful release build, so the dev
# version disappears once the fixes it was testing have shipped.
param(
    [switch]$Remove
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$shortcut = Join-Path ([Environment]::GetFolderPath("Programs")) "Enhanced YouTube Downloader (Dev).lnk"

if ($Remove) {
    if (Test-Path $shortcut) {
        Remove-Item $shortcut -Force
        Write-Host "Removed the dev version shortcut: $shortcut"
    }
    else {
        Write-Host "No dev version shortcut to remove."
    }
    return
}

$project = Join-Path $root "src\Desktop\EnhancedYoutubeDownloader.csproj"
dotnet build $project -c Debug
if ($LASTEXITCODE -ne 0) { throw "Debug build failed" }

$exe = Get-ChildItem (Join-Path $root "src\Desktop\bin\Debug") -Recurse -Filter "EnhancedYoutubeDownloader.exe" |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $exe) { throw "EnhancedYoutubeDownloader.exe not found under src\Desktop\bin\Debug" }

$shell = New-Object -ComObject WScript.Shell
$link = $shell.CreateShortcut($shortcut)
$link.TargetPath = $exe.FullName
$link.WorkingDirectory = $exe.DirectoryName
$link.Description = "Dev build for testing (removed automatically after the next release build)"
$link.Save()
Write-Host "Dev version ready: Start menu > Enhanced YouTube Downloader (Dev)"
