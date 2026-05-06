using Serilog.Core;
using Serilog.Events;

namespace PropelIQ.Api.Infrastructure;

/// <summary>
/// Strips PII-matching properties before they are written to any Serilog sink.
/// Covered fields: email, phone, ssn, dob, name, mrn, and common variants.
/// </summary>
public sealed class PiiDestructurePolicy : IDestructuringPolicy
{
    private static readonly HashSet<string> PiiFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "email", "phone", "phonenumber", "ssn", "socialsecuritynumber",
        "dob", "dateofbirth", "birthdate", "name", "firstname", "lastname",
        "fullname", "mrn", "medicalrecordnumber", "patientname",
    };

    public bool TryDestructure(
        object value,
        ILogEventPropertyValueFactory propertyValueFactory,
        out LogEventPropertyValue? result)
    {
        if (value is null)
        {
            result = null;
            return false;
        }

        var properties = value.GetType().GetProperties();
        var hasPii = false;
        var filtered = new List<LogEventProperty>(properties.Length);

        foreach (var prop in properties)
        {
            if (PiiFields.Contains(prop.Name))
            {
                filtered.Add(new LogEventProperty(prop.Name, new ScalarValue("[REDACTED]")));
                hasPii = true;
            }
            else
            {
                var rawVal = prop.GetValue(value);
                filtered.Add(new LogEventProperty(
                    prop.Name,
                    propertyValueFactory.CreatePropertyValue(rawVal, true)));
            }
        }

        if (!hasPii)
        {
            result = null;
            return false;
        }

        result = new StructureValue(filtered);
        return true;
    }
}
