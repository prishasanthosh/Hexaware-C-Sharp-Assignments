using HealthcareReporting;

Console.WriteLine("=== Set 3: Healthcare Reporting Modernisation (.NET 10 / C# 14) ===");
Console.WriteLine();

// Collection expressions for initial data
List<PatientVisit> baselineVisits =
[
    new("P-101", "Cardiology",  12500m, true),
    new("P-102", "Orthopedics",  8400m, false),
    new("P-103", "Cardiology",  19200m, true)
];

List<PatientVisit> urgentAddOns =
[
    new("P-104", "Pediatrics",   4200m, true),
    new("P-105", "Orthopedics",  6800m, false)
];

// Partial constructor + `field`-backed validated properties
var report = new HealthcareReport("  Coimbatore City Clinic  ", 0.05m, baselineVisits);
var allVisits = report.GetMergedVisits(urgentAddOns);

Console.WriteLine($"Facility        : {report.FacilityName}");
Console.WriteLine($"Tax Rate        : {report.TaxRate:P0}");
Console.WriteLine($"Total Visits    : {allVisits.Count}");
// Using C# 14 Extension Members (property & method)
Console.WriteLine($"Total Billed    : Rs. {allVisits.TotalBilled:N2}");
Console.WriteLine($"Insured Billed  : Rs. {allVisits.InsuredOnly.TotalBilled:N2}");
Console.WriteLine();
Console.WriteLine("Department Breakdown:");
Console.WriteLine("  " + allVisits.FormatDepartmentSummary("Cardiology"));
Console.WriteLine("  " + allVisits.FormatDepartmentSummary("Orthopedics"));
Console.WriteLine("  " + allVisits.FormatDepartmentSummary("Pediatrics"));
