using System.Security.Cryptography;
using System.Text;
using PropelIQ.Api.Data;
using PropelIQ.Api.Models;

namespace PropelIQ.Api.Services;

/// <summary>
/// Appends Warning+ log entries to the system_logs table with a SHA-256 immutability hash.
/// Satisfies NFR-007: append-only audit log with tamper evidence.
/// </summary>
public sealed class AuditLogWriteService(AppDbContext dbContext)
{
    public async Task WriteAsync(
        string level,
        string message,
        string? exception = null,
        CancellationToken cancellationToken = default)
    {
        var content = $"{DateTime.UtcNow:O}|{level}|{message}";
        var hash = ComputeSha256(content);

        dbContext.SystemLogs.Add(new SystemLog
        {
            Level     = level,
            Message   = message,
            Exception = exception,
            Hash      = hash,
            IsImmutable = true,
            Timestamp = DateTime.UtcNow,
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
