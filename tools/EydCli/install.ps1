# Installs the eyd command-line tool to ~/.eyd/bin and (unless -SkipPlugin) the Claude Code plugin.
#   .\tools\EydCli\install.ps1             # build + copy tools + install the plugin for your user
#   .\tools\EydCli\install.ps1 -SkipPlugin # only the command-line tool
# Re-run it after changing tools/EydCli or the plugin. Nothing here needs admin rights.
param(
    [switch]$SkipPlugin
)

$ErrorActionPreference = "Stop"
$Root = Resolve-Path (Join-Path $PSScriptRoot "..\..")
$Bin = Join-Path $HOME ".eyd\bin"
$Desktop = Join-Path $Root "src\Desktop"

Write-Host "[1/3] Building eyd into $Bin" -ForegroundColor Yellow
New-Item -ItemType Directory -Force -Path $Bin | Out-Null
dotnet publish (Join-Path $PSScriptRoot "EydCli.csproj") -c Release -o $Bin --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

Write-Host "[2/3] Checking yt-dlp, ffmpeg, ffprobe, qjs" -ForegroundColor Yellow
if (-not (Test-Path (Join-Path $Desktop "ffprobe.exe"))) {
    & powershell -ExecutionPolicy Bypass -File (Join-Path $Desktop "Download-FFmpeg.ps1") -OutputPath $Desktop
}
foreach ($tool in "yt-dlp.exe", "ffmpeg.exe", "ffprobe.exe", "qjs.exe") {
    $target = Join-Path $Bin $tool
    $source = Join-Path $Desktop $tool
    if ((Test-Path $source) -and -not (Test-Path $target)) { Copy-Item $source $target }
    if (Test-Path $target) { Write-Host "  - $tool" -ForegroundColor Green }
    else { Write-Host "  - $tool missing (eyd will look in the installed app and PATH)" -ForegroundColor DarkYellow }
}
& (Join-Path $Bin "eyd.exe") doctor | Out-Host

if ($SkipPlugin) { return }

Write-Host "[3/3] Installing the Claude Code plugin (user scope)" -ForegroundColor Yellow
$Marketplace = Join-Path $Root "packaging\claude-plugin"
if (-not (Get-Command claude -ErrorAction SilentlyContinue)) {
    Write-Host "  claude CLI not found. In Claude Code run:" -ForegroundColor DarkYellow
    Write-Host "    /plugin marketplace add $Marketplace"
    Write-Host "    /plugin install eyd@eyd-tools"
    return
}
# The CLI wants a ./relative path; native stderr must not stop the script (Windows PowerShell 5.1)
$ErrorActionPreference = "Continue"
Push-Location $Root
try {
    claude plugin marketplace add ./packaging/claude-plugin
    claude plugin marketplace update eyd-tools
    claude plugin install eyd@eyd-tools --scope user
    if ($LASTEXITCODE -ne 0) { claude plugin update eyd@eyd-tools }
}
finally { Pop-Location }
Write-Host "Done. Start a new Claude Code session to load the plugin." -ForegroundColor Green
