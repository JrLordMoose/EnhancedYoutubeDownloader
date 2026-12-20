using System.Net;
using System.Threading.RateLimiting;
using EnhancedYoutubeDownloader.Web.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<WebDownloaderOptions>(builder.Configuration.GetSection(WebDownloaderOptions.SectionName));
var settings = builder.Configuration.GetSection(WebDownloaderOptions.SectionName).Get<WebDownloaderOptions>() ?? new();

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<YtDlpRunner>();
builder.Services.AddSingleton<DownloadJobService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<DownloadJobService>());
builder.Services.AddHostedService<CleanupService>();
builder.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = 16 * 1024);

builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // The hosting proxy's address isn't known ahead of time; only enabled by config.
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
    o.ForwardLimit = 1;
});

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.OnRejected = async (context, token) =>
    {
        await context.HttpContext.Response.WriteAsJsonAsync(
            new { error = "Too many requests. Please wait a bit and try again." },
            token
        );
    };

    o.AddPolicy("info", http => RateLimitPartition.GetFixedWindowLimiter(
        ClientKey(http),
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = settings.InfoRequestsPerIpPerMinute,
            Window = TimeSpan.FromMinutes(1),
        }));

    o.AddPolicy("jobs", http => RateLimitPartition.GetSlidingWindowLimiter(
        ClientKey(http),
        _ => new SlidingWindowRateLimiterOptions
        {
            PermitLimit = settings.JobsPerIpPerHour,
            Window = TimeSpan.FromHours(1),
            SegmentsPerWindow = 6,
        }));

    o.AddPolicy("status", http => RateLimitPartition.GetFixedWindowLimiter(
        ClientKey(http),
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

if (settings.TrustForwardedHeaders)
{
    // The host's proxy puts the visitor's address in its own header (Fly.io: Fly-Client-IP,
    // Render/Cloudflare: True-Client-IP); use it ahead of X-Forwarded-For, which can be faked.
    app.Use((context, next) =>
    {
        if (context.Request.Headers.TryGetValue(settings.ClientIpHeader, out var clientIp)
            && IPAddress.TryParse(clientIp.ToString(), out var address))
        {
            context.Connection.RemoteIpAddress = address;
        }
        return next();
    });
    app.UseForwardedHeaders();
}

app.Use((context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "no-referrer";
    headers["X-Frame-Options"] = "DENY";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    headers["Content-Security-Policy"] =
        "default-src 'self'; img-src 'self' https: data:; script-src 'self'; "
        + "style-src 'self'; connect-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'self'";
    return next();
});

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
        ctx.Context.Response.Headers[HeaderNames.CacheControl] = "no-cache", // revalidate (ETag) so deploys show at once
});
app.UseRateLimiter();

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/config", () => Results.Ok(new
{
    maxDurationMinutes = settings.MaxDurationMinutes,
    maxFileSizeMb = settings.MaxFileSizeMb,
    fileLifetimeMinutes = settings.FileLifetimeMinutes,
    sites = MediaUrl.SiteNames,
    jobsPerHour = settings.JobsPerIpPerHour,
    maxVideoHeight = settings.MaxVideoHeight,
}));

app.MapPost("/api/info", async (InfoRequest request, YtDlpRunner runner, CancellationToken ct) =>
{
    var target = MediaUrl.TryParse(request.Url, out var error);
    if (target is null)
        return Results.BadRequest(new { error });

    try
    {
        var info = await runner.GetInfoAsync(target, ct);
        return Results.Ok(new
        {
            info.Url,
            info.Platform,
            info.HasVideo,
            info.Title,
            info.Author,
            info.DurationSeconds,
            info.ThumbnailUrl,
            info.Qualities,
            tooLong = info.DurationSeconds > settings.MaxDurationMinutes * 60,
        });
    }
    catch (UserFacingException ex)
    {
        return Results.UnprocessableEntity(new { error = ex.Message });
    }
}).RequireRateLimiting("info");

app.MapPost("/api/jobs", async (JobRequest request, HttpContext http, YtDlpRunner runner, DownloadJobService jobs, CancellationToken ct) =>
{
    var target = MediaUrl.TryParse(request.Url, out var error);
    if (target is null)
        return Results.BadRequest(new { error });

    var format = string.Equals(request.Format, "mp3", StringComparison.OrdinalIgnoreCase) ? OutputFormat.Mp3 : OutputFormat.Mp4;

    VideoInfo info;
    try
    {
        // Re-checked on the server: limits never depend on what the page sends.
        info = await runner.GetInfoAsync(target, ct);
    }
    catch (UserFacingException ex)
    {
        return Results.UnprocessableEntity(new { error = ex.Message });
    }

    if (info.DurationSeconds > settings.MaxDurationMinutes * 60)
        return Results.UnprocessableEntity(new
        {
            error = $"Videos longer than {settings.MaxDurationMinutes} minutes can't be downloaded on the web version. Use the desktop app for long videos.",
        });

    if (!info.HasVideo)
        format = OutputFormat.Mp3;

    try
    {
        var height = request.Quality is int q && info.Qualities.Contains(q) ? q : info.Qualities.Max();
        var job = jobs.Enqueue(info, format, height, ClientKey(http));
        return Results.Accepted($"/api/jobs/{job.Id}", ToDto(job, jobs));
    }
    catch (UserFacingException ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: StatusCodes.Status429TooManyRequests);
    }
}).RequireRateLimiting("jobs");

app.MapGet("/api/jobs/{id}", (string id, DownloadJobService jobs) =>
    jobs.Get(id) is { } job ? Results.Ok(ToDto(job, jobs)) : Results.NotFound(new { error = "This download has expired. Please start again." })
).RequireRateLimiting("status");

app.MapGet("/api/jobs/{id}/file", (string id, DownloadJobService jobs) =>
{
    var job = jobs.Get(id);
    if (job is not { Status: JobStatus.Ready, FilePath: { } path } || !File.Exists(path))
        return Results.NotFound(new { error = "This file has expired. Please start the download again." });

    var contentType = job.Format == OutputFormat.Mp3 ? "audio/mpeg" : "video/mp4";
    return Results.File(path, contentType, job.DownloadName, enableRangeProcessing: true);
}).RequireRateLimiting("status");

app.MapDelete("/api/jobs/{id}", (string id, DownloadJobService jobs) =>
{
    if (jobs.Get(id) is { } job)
        jobs.Remove(job);
    return Results.NoContent();
}).RequireRateLimiting("status");

app.Run();

static string ClientKey(HttpContext http) => http.Connection.RemoteIpAddress?.ToString() ?? "unknown";

static object ToDto(DownloadJob job, DownloadJobService jobs) => new
{
    job.Id,
    status = job.Status.ToString().ToLowerInvariant(),
    progress = Math.Round(job.Progress, 1),
    queuePosition = jobs.QueuePosition(job),
    job.Error,
    fileName = job.DownloadName,
    fileSize = job.FileSize,
    downloadUrl = job.Status == JobStatus.Ready ? $"/api/jobs/{job.Id}/file" : null,
    expiresAt = job.Status == JobStatus.Ready ? job.ExpiresAt : null,
};

internal sealed record InfoRequest(string? Url);

internal sealed record JobRequest(string? Url, string? Format, int? Quality);

public partial class Program;
