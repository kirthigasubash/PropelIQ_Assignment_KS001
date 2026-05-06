namespace PropelIQ.Api.Models;

public sealed class SystemLog
{
    public long Id { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Exception { get; set; }
    public string Hash { get; set; } = string.Empty;
    public bool IsImmutable { get; set; } = true;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
