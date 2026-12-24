#:property TargetFramework=net10.0
#:property LangVersion=14.0

// Task 2: File-based app (no .csproj required in .NET 10)
// Run directly via: dotnet run csv_summary.cs
// Convert to project via: dotnet project convert csv_summary.cs

string csvPath = args.Length > 0 ? args[0] : "visits.csv";

if (!File.Exists(csvPath))
{
    Console.WriteLine($"CSV file not found: {csvPath}");
    return;
}

string[] lines = File.ReadAllLines(csvPath);
if (lines.Length <= 1)
{
    Console.WriteLine("CSV has no data rows.");
    return;
}

var rows = lines
    .Skip(1)
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => l.Split(','))
    .Where(parts => parts.Length >= 4)
    .Select(parts => (
        PatientId: parts[0].Trim(),
        Department: parts[1].Trim(),
        Amount: decimal.TryParse(parts[2].Trim(), out var amt) ? amt : 0m,
        IsInsured: bool.TryParse(parts[3].Trim(), out var ins) && ins
    ))
    .ToList();

Console.WriteLine("=== File-Based App CSV Summary ===");
Console.WriteLine($"Total Visits   : {rows.Count}");
Console.WriteLine($"Insured Visits : {rows.Count(r => r.IsInsured)}");
Console.WriteLine($"Total Billed   : Rs. {rows.Sum(r => r.Amount):N2}");
Console.WriteLine();
Console.WriteLine("By Department:");
foreach (var grp in rows.GroupBy(r => r.Department).OrderBy(g => g.Key))
{
    Console.WriteLine($"  {grp.Key,-14}: {grp.Count()} visits | Rs. {grp.Sum(x => x.Amount):N2}");
}
