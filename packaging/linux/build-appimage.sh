#!/usr/bin/env bash
# Builds EnhancedYoutubeDownloader-<version>-linux-x64.AppImage and .tar.gz in release/.
# Usage: packaging/linux/build-appimage.sh <version>   (run from the repo root, on Linux)
# Needs: .NET 9 SDK, PowerShell 7 (pwsh) for the tool downloads, curl, tar.
set -euo pipefail

VERSION="${1:?usage: build-appimage.sh <version>}"
RID=linux-x64
NAME="EnhancedYoutubeDownloader-${VERSION}-${RID}"
ROOT="$(pwd)"
OUT="$ROOT/release"
WORK="$ROOT/release/appimage-work"
rm -rf "$WORK"
mkdir -p "$OUT" "$WORK"

if [ -n "${PUBLISHED_DIR:-}" ]; then
  # Testing: package an existing publish folder instead of building
  echo "== Using published app from $PUBLISHED_DIR"
  mkdir -p "$WORK/app" && cp -a "$PUBLISHED_DIR/." "$WORK/app/"
  chmod +x "$WORK/app/"{EnhancedYoutubeDownloader,yt-dlp,ffmpeg,ffprobe,qjs}
else
  echo "== Publishing $RID"
  dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r "$RID" \
    --self-contained true -p:Version="$VERSION" -o "$WORK/app"
fi

for tool in yt-dlp ffmpeg ffprobe qjs EnhancedYoutubeDownloader; do
  test -x "$WORK/app/$tool" || { echo "Missing or not executable: $tool"; exit 1; }
done

echo "== Bundling X11 session libraries"
# Avalonia needs libICE and libSM. Full desktops have them; minimal installs (and WSL) don't,
# and the app crashes at start without them. The app folder is searched first, so bundle them.
for lib in libICE.so.6 libSM.so.6; do
  if [ -n "${EXTRA_LIB_DIR:-}" ] && [ -e "$EXTRA_LIB_DIR/$lib" ]; then
    src="$EXTRA_LIB_DIR/$lib"
  else
    src="$(ldconfig -p | awk -v l="$lib" '$1 == l && /x86-64/ {print $NF; exit}')"
  fi
  if [ -z "$src" ]; then
    echo "Missing $lib on the build machine: sudo apt-get install -y libice6 libsm6"; exit 1
  fi
  cp -L "$src" "$WORK/app/$lib"
done

echo "== Building AppDir"
APPDIR="$WORK/AppDir"
mkdir -p "$APPDIR/usr/lib/eyd" "$APPDIR/usr/share/icons/hicolor/512x512/apps"
cp -a "$WORK/app/." "$APPDIR/usr/lib/eyd/"
cp packaging/icon-512.png "$APPDIR/enhanced-youtube-downloader.png"
cp packaging/icon-512.png "$APPDIR/usr/share/icons/hicolor/512x512/apps/enhanced-youtube-downloader.png"
cat > "$APPDIR/enhanced-youtube-downloader.desktop" <<DESKTOP
[Desktop Entry]
Type=Application
Name=Enhanced YouTube Downloader
Comment=Download videos and audio from YouTube and 1,800+ sites
Exec=EnhancedYoutubeDownloader %U
Icon=enhanced-youtube-downloader
Categories=AudioVideo;Network;
Terminal=false
DESKTOP
cat > "$APPDIR/AppRun" <<'APPRUN'
#!/bin/sh
HERE="$(dirname "$(readlink -f "$0")")"
exec "$HERE/usr/lib/eyd/EnhancedYoutubeDownloader" "$@"
APPRUN
chmod +x "$APPDIR/AppRun"

echo "== Packing AppImage"
TOOL="$WORK/appimagetool"
curl -fsSL -o "$TOOL" \
  https://github.com/AppImage/appimagetool/releases/download/continuous/appimagetool-x86_64.AppImage
chmod +x "$TOOL"
# --appimage-extract-and-run: works without FUSE (CI runners, WSL)
ARCH=x86_64 "$TOOL" --appimage-extract-and-run "$APPDIR" "$OUT/$NAME.AppImage"

echo "== Packing tar.gz"
mkdir -p "$WORK/tar/EnhancedYoutubeDownloader"
cp -a "$WORK/app/." "$WORK/tar/EnhancedYoutubeDownloader/"
tar -C "$WORK/tar" -czf "$OUT/$NAME.tar.gz" EnhancedYoutubeDownloader

rm -rf "$WORK"
ls -la "$OUT/$NAME.AppImage" "$OUT/$NAME.tar.gz"
