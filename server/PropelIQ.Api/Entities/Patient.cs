using PropelIQ.Api.Entities.Enums;

namespace PropelIQ.Api.Entities;

/// <summary>
/// Represents a patient registered on the platform.
/// Soft-deleted records have a non-null <see cref="DeletedAt"/>;
/// the global EF Core query filter excludes them from all default queries.
/// </summary>
public sealed class Patient
{
    public Guid Id { get; set; }

    /// <summary>Unique, case-insensitive patient contact email.</summary>
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    /// <summary>External insurance identifier (e.g. policy number).</summary>
    public string? InsuranceId { get; set; }

    /// <summary>
    /// Flexible demographic data stored as JSONB.
    /// Unknown keys are preserved; validated at the application layer.
    /// </summary>
    public string Demographics { get; set; } = "{}";

    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;

    /// <summary>Soft-delete timestamp. NULL means the record is active.</summary>
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
