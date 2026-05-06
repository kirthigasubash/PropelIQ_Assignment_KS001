using PropelIQ.Api.Entities.Enums;

namespace PropelIQ.Api.Entities;

/// <summary>
/// Represents a PropelIQ staff member (front-desk, call-center, or admin).
/// Role is stored as a string and guarded by a PostgreSQL CHECK constraint.
/// </summary>
public sealed class Staff
{
    public Guid Id { get; set; }

    /// <summary>Unique staff login email.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Staff role stored as string in the database.
    /// Allowed values enforced by ck_staff_role CHECK constraint.
    /// </summary>
    public StaffRole Role { get; set; }

    public DateTime? LastLogin { get; set; }

    /// <summary>
    /// Granular permission flags stored as JSONB.
    /// Application layer validates keys on write.
    /// </summary>
    public string Permissions { get; set; } = "{}";

    /// <summary>Account status string (e.g. "active", "disabled").</summary>
    public string Status { get; set; } = "active";

    public DateTime CreatedAt { get; set; }
}
