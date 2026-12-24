namespace HealthcareReporting;

public sealed record PatientVisit(
    string PatientId,
    string Department,
    decimal BilledAmount,
    bool IsInsured
);

// Task 1a & 1d: Uses C# 14 `field` keyword and a partial constructor declaration
public sealed partial class HealthcareReport
{
    public string FacilityName
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Facility name cannot be empty.", nameof(value))
            : value.Trim();
    }

    public decimal TaxRate
    {
        get;
        set => field = value is < 0m or > 0.30m
            ? throw new ArgumentOutOfRangeException(nameof(value), "Tax rate must be between 0% and 30%.")
            : value;
    }

    public List<PatientVisit> Visits { get; }

    // Task 1d: Defining declaration of a partial constructor (C# 14)
    public partial HealthcareReport(string facilityName, decimal taxRate, IEnumerable<PatientVisit>? initialVisits = null);

    // Task 1c: Collection expression with spread element (`..`)
    public IReadOnlyList<PatientVisit> GetMergedVisits(IEnumerable<PatientVisit> urgentAddOns) =>
        [.. Visits, .. urgentAddOns];
}

// Second half of partial class implementing the partial constructor
public sealed partial class HealthcareReport
{
    public partial HealthcareReport(string facilityName, decimal taxRate, IEnumerable<PatientVisit>? initialVisits)
    {
        FacilityName = facilityName;
        TaxRate = taxRate;
        Visits = initialVisits is null ? [] : [.. initialVisits];
    }
}

// Task 1b: C# 14 Extension Members syntax (`extension(T receiver)`)
public static class HealthcareReportExtensions
{
    extension(IEnumerable<PatientVisit> visits)
    {
        public decimal TotalBilled => visits.Sum(v => v.BilledAmount);

        public IEnumerable<PatientVisit> InsuredOnly =>
            visits.Where(v => v.IsInsured);

        public string FormatDepartmentSummary(string department)
        {
            var deptVisits = visits.Where(v => string.Equals(v.Department, department, StringComparison.OrdinalIgnoreCase)).ToList();
            decimal total = deptVisits.Sum(v => v.BilledAmount);
            return $"{department,-14}: {deptVisits.Count} visits | Total Billed: Rs. {total:N2}";
        }
    }
}
