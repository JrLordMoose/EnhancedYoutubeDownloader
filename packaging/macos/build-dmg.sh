#!/usr/bin/env bash
# Builds EnhancedYoutubeDownloader-<version>-macos-<arch>.dmg in release/.
# Usage: packaging/macos/build-dmg.sh <version> <osx-arm64|osx-x64>   (run from the repo root, on macOS)
# The app is ad-hoc signed (needed for Apple Silicon to run it at all) but NOT notarized:
# the first launch needs System Settings › Privacy & Security › Open Anyway.
set -euo pipefail

VERSION="${1:?usage: build-dmg.sh <version> <rid>}"
RID="${2:?usage: build-dmg.sh <version> <rid>}"
ARCH="${RID#osx-}"
NAME="EnhancedYoutubeDownloader-${VERSION}-macos-${ARCH}"
APP_NAME="Enhanced YouTube Downloader"
ROOT="$(pwd)"
OUT="$ROOT/release"
WORK="$ROOT/release/dmg-work-$ARCH"
rm -rf "$WORK"
mkdir -p "$OUT" "$WORK"

echo "== Publishing $RID"
dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r "$RID" \
  --self-contained true -p:Version="$VERSION" -o "$WORK/app"

for tool in yt-dlp ffmpeg ffprobe qjs EnhancedYoutubeDownloader; do
  test -x "$WORK/app/$tool" || { echo "Missing or not executable: $tool"; exit 1; }
done

echo "== Building $APP_NAME.app"
BUNDLE="$WORK/dmg/$APP_NAME.app"
mkdir -p "$BUNDLE/Contents/MacOS" "$BUNDLE/Contents/Resources"
cp -a "$WORK/app/." "$BUNDLE/Contents/MacOS/"

ICONSET="$WORK/AppIcon.iconset"
mkdir -p "$ICONSET"
for size in 16 32 128 256 512; do
  sips -z $size $size packaging/icon-512.png --out "$ICONSET/icon_${size}x${size}.png" >/dev/null
  double=$((size * 2))
  [ $double -le 512 ] && sips -z $double $double packaging/icon-512.png --out "$ICONSET/icon_${size}x${size}@2x.png" >/dev/null
done
iconutil -c icns "$ICONSET" -o "$BUNDLE/Contents/Resources/AppIcon.icns"

cat > "$BUNDLE/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>$APP_NAME</string>
  <key>CFBundleDisplayName</key><string>$APP_NAME</string>
  <key>CFBundleIdentifier</key><string>com.thiinkmg.enhancedyoutubedownloader</string>
  <key>CFBundleVersion</key><string>$VERSION</string>
  <key>CFBundleShortVersionString</key><string>$VERSION</string>
  <key>CFBundleExecutable</key><string>EnhancedYoutubeDownloader</string>
  <key>CFBundleIconFile</key><string>AppIcon</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>LSMinimumSystemVersion</key><string>12.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST

echo "== Ad-hoc signing"
codesign --force --deep --sign - "$BUNDLE"
codesign --verify --deep --strict "$BUNDLE"

echo "== Packing dmg"
ln -s /Applications "$WORK/dmg/Applications"
hdiutil create -volname "$APP_NAME" -srcfolder "$WORK/dmg" -ov -format UDZO "$OUT/$NAME.dmg"

rm -rf "$WORK"
ls -la "$OUT/$NAME.dmg"
