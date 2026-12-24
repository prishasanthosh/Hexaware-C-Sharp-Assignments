using InsurancePremiumBands;

// ============================================================================
// Task 4: Parse command-line arguments (batch file name and validation mode)
// Usage: dotnet run -- applicants.csv --validate
// ============================================================================
string batchFile = args.Length > 0 ? args[0] : "default_batch.csv";
bool validationMode = args.Any(a =>
    a.Equals("--validate", StringComparison.OrdinalIgnoreCase) ||
    a.Equals("-v", StringComparison.OrdinalIgnoreCase));

Console.WriteLine("=== Set 3: Insurance Premium Bands (.NET 10 / C# 14) ===");
Console.WriteLine($"Batch File      : {batchFile}");
Console.WriteLine($"Validation Mode : {(validationMode ? "ON" : "OFF")}");
Console.WriteLine();

// ============================================================================
// Task 2: Compare printing an init-only class vs a record
// ============================================================================
var sampleClass = new ApplicantClass
{
    Name = "Aarav Sharma",
    Age = 27,
    IsSmoker = false,
    HeightMeters = 1.75,
    WeightKg = 68,
    PolicyTermYears = 20,
    PriorClaims = null
};

var sampleRecord = new ApplicantRecord("Aarav Sharma", 27, false, 1.75, 68, 20, null);

Console.WriteLine("--- Task 2: Class vs Record Output ---");
Console.WriteLine($"Class  ToString(): {sampleClass}");
Console.WriteLine($"Record ToString(): {sampleRecord}");
Console.WriteLine();

// ============================================================================
// Task 4: Process 8 applicants in a loop
// ============================================================================
List<ApplicantClass> applicants =
[
    new() { Name = "Aarav Sharma",  Age = 27, IsSmoker = false, HeightMeters = 1.75, WeightKg = 68,  PolicyTermYears = 20, PriorClaims = null },
    new() { Name = "Priya Nair",    Age = 34, IsSmoker = false, HeightMeters = 1.62, WeightKg = 72,  PolicyTermYears = 15, PriorClaims = 1 },
    new() { Name = "Rohan Verma",   Age = 52, IsSmoker = true,  HeightMeters = 1.78, WeightKg = 86,  PolicyTermYears = 10, PriorClaims = 2 },
    new() { Name = "Meera Iyer",    Age = 24, IsSmoker = false, HeightMeters = 1.65, WeightKg = 48,  PolicyTermYears = 25, PriorClaims = 0 },
    new() { Name = "Kabir Patel",   Age = 41, IsSmoker = true,  HeightMeters = 1.70, WeightKg = 78,  PolicyTermYears = 20, PriorClaims = null },
    new() { Name = "Sneha Gupta",   Age = 48, IsSmoker = false, HeightMeters = 1.60, WeightKg = 82,  PolicyTermYears = 25, PriorClaims = 3 },
    new() { Name = "Vikram Desai",  Age = 38, IsSmoker = false, HeightMeters = 1.80, WeightKg = 80,  PolicyTermYears = 10, PriorClaims = 0 },
    new() { Name = "Ananya Rao",    Age = 29, IsSmoker = false, HeightMeters = 1.68, WeightKg = 60,  PolicyTermYears = 15, PriorClaims = null }
];

Console.WriteLine("--- Task 1, 3 & 4: Processing 8 Applicants ---");
Console.WriteLine($"{"Name",-15} {"Age",3} {"Smoke",5} {"BMI",6} {"Category",-12} {"Claims",6} {"Premium Band"}");
Console.WriteLine(new string('-', 82));

foreach (var applicant in applicants)
{
    if (validationMode && (applicant.Age < 18 || applicant.HeightMeters <= 0 || applicant.WeightKg <= 0))
    {
        Console.WriteLine($"[INVALID] Skipping {applicant.Name}");
        continue;
    }

    // Task 3: Null-coalescing assignment (??=) and null-coalescing operator (??)
    applicant.PriorClaims ??= 0;
    int claims = applicant.PriorClaims ?? 0;

    string bmiCategory = PremiumClassifier.ClassifyBmi(applicant.Bmi);
    string band = PremiumClassifier.GetPremiumBand(applicant);

    Console.WriteLine($"{applicant.Name,-15} {applicant.Age,3} {(applicant.IsSmoker ? "Yes" : "No"),5} {applicant.Bmi,6:F2} {bmiCategory,-12} {claims,6} {band}");
}

Console.WriteLine();

// ============================================================================
// Task 5: Value Type (struct) vs Reference Type (class) Copy Demo
// ============================================================================
Console.WriteLine("--- Task 5: Struct vs Class Copy Effect ---");

QuoteStruct s1 = new() { BasePremium = 10000m };
QuoteStruct s2 = s1;          // Copies the actual value
s2.BasePremium = 15000m;      // Modifying s2 does NOT affect s1
Console.WriteLine($"Struct: s1.BasePremium = {s1.BasePremium}, s2.BasePremium = {s2.BasePremium} (independent copies)");

QuoteClass c1 = new() { BasePremium = 10000m };
QuoteClass c2 = c1;           // Copies the reference (both point to same heap object)
c2.BasePremium = 15000m;      // Modifying c2 ALSO modifies c1
Console.WriteLine($"Class : c1.BasePremium = {c1.BasePremium}, c2.BasePremium = {c2.BasePremium} (shared reference)");
