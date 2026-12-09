# Build from the repository root (the web app reuses src/Core and src/Shared):
#   docker build -f src/Web/Dockerfile -t eyd-web .
#   docker run -p 8080:8080 eyd-web

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/Shared/ src/Shared/
COPY src/Core/ src/Core/
COPY src/Web/ src/Web/
RUN dotnet publish src/Web/EnhancedYoutubeDownloader.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
# ffmpeg merges video+audio and makes MP3s. yt-dlp (standalone build, no Python needed)
# and Deno (the JavaScript runtime YouTube needs for signed media URLs) come from their
# official GitHub releases. Rebuild the image every week or two: sites change often and
# an old yt-dlp is the most common reason downloads stop working.
RUN apt-get update \
 && apt-get install -y --no-install-recommends ffmpeg ca-certificates curl unzip \
 && curl -fsSL -o /usr/local/bin/yt-dlp https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp_linux \
 && chmod +x /usr/local/bin/yt-dlp \
 && curl -fsSL -o /tmp/deno.zip https://github.com/denoland/deno/releases/latest/download/deno-x86_64-unknown-linux-gnu.zip \
 && unzip /tmp/deno.zip -d /usr/local/bin \
 && rm /tmp/deno.zip \
 && apt-get purge -y unzip && apt-get autoremove -y && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    Downloader__YtDlpPath=/usr/local/bin/yt-dlp \
    Downloader__FfmpegPath=/usr/bin/ffmpeg \
    Downloader__JsRuntime=deno \
    Downloader__WorkFolder=/tmp/eyd-web

# Run as the image's built-in non-root user.
USER app
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s CMD curl -fsS http://localhost:8080/healthz || exit 1
ENTRYPOINT ["dotnet", "EnhancedYoutubeDownloader.Web.dll"]
