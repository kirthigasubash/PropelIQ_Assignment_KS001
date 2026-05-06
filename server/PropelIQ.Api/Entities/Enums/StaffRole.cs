namespace PropelIQ.Api.Entities.Enums;

/// <summary>
/// Maps to the PostgreSQL CHECK constraint on staff.role.
/// Values must match the constraint: 'FrontDesk', 'CallCenter', 'Admin'.
/// </summary>
public enum StaffRole
{
    FrontDesk,
    CallCenter,
    Admin,
}
