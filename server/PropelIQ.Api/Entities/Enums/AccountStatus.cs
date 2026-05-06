namespace PropelIQ.Api.Entities.Enums;

/// <summary>
/// Lifecycle state of a patient account.
/// Stored as a string column in PostgreSQL for readability.
/// </summary>
public enum AccountStatus
{
    Active,
    Inactive,
    Suspended,
}
