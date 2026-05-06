namespace PropelIQ.Api.Entities;

/// <summary>
/// Represents an authenticated staff session.
/// <see cref="SessionToken"/> is a unique, cryptographically random value
/// issued at login and revoked on logout or timeout.
/// </summary>
public sealed class Session
{
    public Guid Id { get; set; }

    /// <summary>FK to the owning staff member.</summary>
    public Guid StaffId { get; set; }

    /// <summary>Unique session bearer token (opaque, server-generated).</summary>
    public string SessionToken { get; set; } = string.Empty;

    public DateTime LoginTimestamp { get; set; }

    public DateTime LastActivity { get; set; }

    /// <summary>Inactivity window (minutes) before the session expires. Default: 15.</summary>
    public int TimeoutMinutes { get; set; } = 15;

    // Navigation property
    public Staff Staff { get; set; } = null!;
}
