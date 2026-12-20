param(
    [string]$Platform = "",
    [string]$OutputPath = "."
)

# FFmpeg download script for Enhanced YouTube Downloader
# This script downloads the appropriate FFmpeg binary for the current platform

$ErrorActionPreference = "Stop"

function Get-PlatformInfo {
    if ($Platform) {
        return $Platform
    }
    
    $os = if ($IsWindows -or $env:OS -eq "Windows_NT") { "win" }
          elseif ($IsLinux) { "linux" }
          elseif ($IsMacOS) { "osx" }
          else { "unknown" }
    
    $arch = switch ([System.Environment]::OSArchitecture) {
        "X64" { "x64" }
        "X86" { "x86" }
        "Arm64" { "arm64" }
        "Arm" { "arm" }
        default { "x64" }
    }
    
    return "$os-$arch"
}

function Download-FFmpeg {
    $platformInfo = Get-PlatformInfo

    # Use proper FFmpeg builds from gyan.dev (Windows) or official sources
    if ($platformInfo -like "win-*") {
        # Download from gyan.dev - reliable Windows FFmpeg builds
        $downloadUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip"
        $outputFile = Join-Path $OutputPath "ffmpeg.zip"
        $extractPath = Join-Path $OutputPath "ffmpeg-temp"

        Write-Host "Downloading FFmpeg for platform: $platformInfo"
        Write-Host "URL: $downloadUrl"
        Write-Host "This may take a few minutes (60-80 MB download)..."

        try {
            # Download FFmpeg
            Invoke-WebRequest -Uri $downloadUrl -OutFile $outputFile -UseBasicParsing
            Write-Host "Download completed successfully"

            # Extract the archive
            Write-Host "Extracting FFmpeg..."
            # Not Expand-Archive: under GitHub Actions, Windows PowerShell inherits PowerShell 7's
            # module path and its Expand-Archive fails ("Cannot find an overload for ExtractToDirectory").
            if (Test-Path $extractPath) { Remove-Item $extractPath -Recurse -Force }
            Add-Type -AssemblyName System.IO.Compression.FileSystem
            [System.IO.Compression.ZipFile]::ExtractToDirectory($outputFile, $extractPath)

            # Find ffmpeg.exe and ffprobe.exe in the extracted folder (usually in bin subdirectory)
            $ffmpegExe = Get-ChildItem -Path $extractPath -Filter "ffmpeg.exe" -Recurse | Select-Object -First 1
            $ffprobeExe = Get-ChildItem -Path $extractPath -Filter "ffprobe.exe" -Recurse | Select-Object -First 1

            if ($ffmpegExe) {
                # Copy ffmpeg.exe to output directory
                Copy-Item $ffmpegExe.FullName -Destination (Join-Path $OutputPath "ffmpeg.exe") -Force
                Write-Host "FFmpeg copied to: $OutputPath"

                # Verify the file size
                $fileSize = (Get-Item (Join-Path $OutputPath "ffmpeg.exe")).Length / 1MB
                Write-Host "FFmpeg size: $([math]::Round($fileSize, 2)) MB"

                if ($fileSize -lt 50) {
                    throw "FFmpeg file is too small ($([math]::Round($fileSize, 2)) MB). Expected at least 50 MB."
                }
            } else {
                throw "Could not find ffmpeg.exe in the downloaded archive"
            }

            if ($ffprobeExe) {
                # Copy ffprobe.exe to output directory
                Copy-Item $ffprobeExe.FullName -Destination (Join-Path $OutputPath "ffprobe.exe") -Force
                Write-Host "FFprobe copied to: $OutputPath"

                # Verify the file size
                $probeSize = (Get-Item (Join-Path $OutputPath "ffprobe.exe")).Length / 1MB
                Write-Host "FFprobe size: $([math]::Round($probeSize, 2)) MB"
            } else {
                Write-Warning "Could not find ffprobe.exe in the downloaded archive. Subtitle burn-in progress reporting may not work."
            }

            # Cleanup
            Remove-Item $outputFile -Force
            Remove-Item $extractPath -Recurse -Force

            Write-Host "FFmpeg extracted and configured successfully"
        }
        catch {
            Write-Error "Failed to download or extract FFmpeg: $_"
            throw
        }
    }
    elseif ($platformInfo -like "linux-*") {
        # Linux: static builds from yt-dlp's own FFmpeg-Builds (ffmpeg + ffprobe)
        $asset = if ($platformInfo -like "*arm64") { "linuxarm64" } else { "linux64" }
        $downloadUrl = "https://github.com/yt-dlp/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-$asset-gpl.tar.xz"
        $outputFile = Join-Path $OutputPath "ffmpeg.tar.xz"
        $extractPath = Join-Path $OutputPath "ffmpeg-temp"

        Write-Host "Downloading FFmpeg for platform: $platformInfo"
        Write-Host "URL: $downloadUrl"

        try {
            Invoke-WebRequest -Uri $downloadUrl -OutFile $outputFile -UseBasicParsing
            New-Item -ItemType Directory -Force -Path $extractPath | Out-Null
            # On a Windows host use Windows' own tar (bsdtar): Git Bash's GNU tar reads "C:" as a host
            $tarExe = if ($env:OS -eq "Windows_NT") { Join-Path $env:SystemRoot "System32/tar.exe" } else { "tar" }
            & $tarExe -xJf $outputFile -C $extractPath
            if ($LASTEXITCODE -ne 0) { throw "tar failed to extract $outputFile" }

            foreach ($tool in @("ffmpeg", "ffprobe")) {
                $found = Get-ChildItem -Path $extractPath -Filter $tool -Recurse -File | Select-Object -First 1
                if (-not $found) { throw "Could not find $tool in the downloaded archive" }
                $target = Join-Path $OutputPath $tool
                Copy-Item $found.FullName -Destination $target -Force
                if ($IsLinux -or $IsMacOS) { chmod +x $target }  # host check: no chmod on Windows
            }

            Remove-Item $outputFile -Force
            Remove-Item $extractPath -Recurse -Force
            Write-Host "FFmpeg extracted and configured successfully"
        }
        catch {
            Write-Error "Failed to download or extract FFmpeg: $_"
            throw
        }
    }
    elseif ($platformInfo -like "osx-*") {
        # macOS: static builds from ffmpeg-static (Apple Silicon and Intel, ffmpeg + ffprobe)
        $arch = if ($platformInfo -like "*arm64") { "arm64" } else { "x64" }

        try {
            foreach ($tool in @("ffmpeg", "ffprobe")) {
                $downloadUrl = "https://github.com/eugeneware/ffmpeg-static/releases/latest/download/$tool-darwin-$arch.gz"
                $gzFile = Join-Path $OutputPath "$tool.gz"
                $target = Join-Path $OutputPath $tool
                Write-Host "Downloading $tool for platform: $platformInfo"
                Write-Host "URL: $downloadUrl"
                Invoke-WebRequest -Uri $downloadUrl -OutFile $gzFile -UseBasicParsing

                $in = [System.IO.File]::OpenRead($gzFile)
                $out = [System.IO.File]::Create($target)
                try {
                    $gz = New-Object System.IO.Compression.GZipStream($in, [System.IO.Compression.CompressionMode]::Decompress)
                    $gz.CopyTo($out)
                    $gz.Dispose()
                }
                finally {
                    $out.Dispose()
                    $in.Dispose()
                }
                Remove-Item $gzFile -Force
                if ($IsLinux -or $IsMacOS) { chmod +x $target }  # host check: no chmod on Windows
            }
            Write-Host "FFmpeg downloaded and configured successfully"
        }
        catch {
            Write-Error "Failed to download FFmpeg: $_"
            throw
        }
    }
    else {
        throw "Unsupported platform for FFmpeg download: $platformInfo"
    }
}

# Main execution
try {
    Download-FFmpeg
    Write-Host "FFmpeg setup completed successfully"
}
catch {
    Write-Error "FFmpeg setup failed: $_"
    exit 1
}