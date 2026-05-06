using Serilog.Core;
using Serilog.Events;

namespace PropelIQ.Api.Infrastructure;

/// <summary>
/// Enriches every Serilog event with UserId (from JWT sub claim),
/// RequestId, and a masked ClientIp (last octet zeroed).
/// Registered as a singleton and picked up by ReadFrom.Services().
/// </summary>
public sealed class RequestLoggingEnricher(IHttpContextAccessor httpContextAccessor) : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return;

        var userId = context.User.FindFirst("sub")?.Value ?? "anonymous";
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("UserId", userId));

        logEvent.AddPropertyIfAbsent(
            propertyFactory.CreateProperty("RequestId", context.TraceIdentifier));

        var rawIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        logEvent.AddPropertyIfAbsent(
            propertyFactory.CreateProperty("ClientIp", MaskLastOctet(rawIp)));
    }

    private static string MaskLastOctet(string ip)
    {
        var parts = ip.Split('.');
        return parts.Length == 4
            ? $"{parts[0]}.{parts[1]}.{parts[2]}.0"
            : ip;
    }
}
