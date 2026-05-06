using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.EntityFrameworkCore;
using PropelIQ.Api.Data;
using PropelIQ.Api.Infrastructure;
using PropelIQ.Api.Middlewares;
using PropelIQ.Api.Services;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;

var builder = WebApplication.CreateBuilder(args);

// ── HTTP context accessor (required by RequestLoggingEnricher) ───────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<RequestLoggingEnricher>();

// ── Application Insights ─────────────────────────────────────────────────────
builder.Services.AddApplicationInsightsTelemetry(options =>
    options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"]);

// ── Serilog ───────────────────────────────────────────────────────────────────
// Three-arg overload gives access to pre-built IServiceProvider so
// DI-registered enrichers (RequestLoggingEnricher) are available.
builder.Host.UseSerilog((ctx, services, cfg) =>
{
    var isProduction = ctx.HostingEnvironment.IsProduction();
    var aiConnectionString = ctx.Configuration["ApplicationInsights:ConnectionString"];

    cfg.MinimumLevel.Is(isProduction ? LogEventLevel.Information : LogEventLevel.Debug)
       .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
       .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
       .MinimumLevel.Override("System", LogEventLevel.Warning)
       // Picks up ILogEventEnricher registrations (RequestLoggingEnricher)
       .ReadFrom.Services(services)
       .Enrich.FromLogContext()
       .Destructure.With<PiiDestructurePolicy>()
       .WriteTo.Console(new JsonFormatter())
       .WriteTo.File(
           path: "logs/app.json",
           formatter: new JsonFormatter(),
           rollingInterval: RollingInterval.Day,
           retainedFileCountLimit: 7);

    // Application Insights sink — only when a connection string is configured
    if (!string.IsNullOrWhiteSpace(aiConnectionString))
    {
        cfg.WriteTo.ApplicationInsights(
            new TelemetryConfiguration { ConnectionString = aiConnectionString },
            TelemetryConverter.Traces);
    }
});

// ── CORS ──────────────────────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? ["http://localhost:3000"];

builder.Services.AddCors(options =>
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()));

// ── Database ──────────────────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Connection string 'Default' is required. " +
        "Set it via dotnet user-secrets (dev) or environment variable (prod).");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// ── Health checks ─────────────────────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database");

// ── Application services ──────────────────────────────────────────────────────
builder.Services.AddScoped<AuditLogWriteService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseSerilogRequestLogging(opts =>
{
    // Enrich request-completion log events with user and request context
    opts.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestId", httpContext.TraceIdentifier);
        diagnosticContext.Set("UserId",
            httpContext.User.FindFirst("sub")?.Value ?? "anonymous");
    };
});

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Exposes Program class for WebApplicationFactory in integration tests
public partial class Program { }
