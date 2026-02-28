using AspNetCoreRateLimit;
using LlmMapsBackend.Middleware;
using LlmMapsBackend.Models;
using LlmMapsBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ────────────────────────────────────────────────────
builder.Services.AddControllers();

builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// Rate limiting
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(opt =>
{
    var rl = builder.Configuration.GetSection("RateLimit").Get<RateLimitConfig>()!;
    opt.EnableEndpointRateLimiting = false;
    opt.StackBlockedRequests = false;
    opt.GeneralRules =
    [
        new RateLimitRule
        {
            Endpoint = "*",
            Period = $"{rl.WindowMinutes}m",
            Limit = rl.MaxRequests
        }
    ];
});
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

// HttpClients
var ollamaCfg = builder.Configuration.GetSection("Ollama").Get<OllamaConfig>()!;
builder.Services.AddHttpClient("Ollama", c =>
{
    c.BaseAddress = new Uri(ollamaCfg.Url);
    c.Timeout = TimeSpan.FromSeconds(ollamaCfg.TimeoutSeconds);
});

var geocodeCfg = builder.Configuration.GetSection("Geocoding").Get<GeocodingConfig>()!;
builder.Services.AddHttpClient("Nominatim", c =>
{
    c.BaseAddress = new Uri(geocodeCfg.NominatimUrl);
    c.DefaultRequestHeaders.UserAgent.ParseAdd(geocodeCfg.UserAgent);
    c.Timeout = TimeSpan.FromMilliseconds(geocodeCfg.TimeoutMs);
});

var ipCfg = builder.Configuration.GetSection("IpGeolocation").Get<IpGeolocationConfig>()!;
builder.Services.AddHttpClient("IpApi", c =>
{
    c.BaseAddress = new Uri(ipCfg.Url);
    c.Timeout = TimeSpan.FromMilliseconds(ipCfg.TimeoutMs);
});

// App Services
builder.Services.AddScoped<IOllamaService, OllamaService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<IGeocodeService, GeocodeService>();

// ─── Build App ───────────────────────────────────────────────────
var app = builder.Build();

app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseCors();
app.UseIpRateLimiting();
app.MapControllers();

app.MapGet("/api/health", async (IOllamaService ollama) =>
{
    var healthy = await ollama.CheckHealthAsync();
    return healthy
        ? Results.Ok(new { status = "healthy", ollama = "connected", timestamp = DateTime.UtcNow })
        : Results.Json(new { status = "unhealthy", ollama = "disconnected", timestamp = DateTime.UtcNow }, statusCode: 503);
});

var port = builder.Configuration.GetValue<int?>("PORT") ?? 3001;
Console.WriteLine($"🚀 LLM Maps Backend running on http://localhost:{port}");

app.Run($"http://0.0.0.0:{port}");