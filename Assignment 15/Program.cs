using FeeDiscountEngine;

Console.WriteLine("=== Set 3: Fee and Discount Engine (.NET 10 / C# 14) ===");
Console.WriteLine();

List<StudentFeeInput> students =
[
    new("S-101", "Aarav Sharma", "Class 10", 50000m, true,  true,  false),
    new("S-102", "Priya Nair",   "Class 10", 50000m, true,  false, true),
    new("S-103", "Rohan Verma",  "Class 10", 50000m, false, true,  true),
    new("S-104", "Meera Iyer",   "Class 9",  45000m, true,  true,  true),
    new("S-105", "Kabir Patel",  "Class 9",  45000m, false, false, false),
    new("S-106", "Sneha Gupta",  "Class 9",  45000m, true,  false, false),
    new("S-107", "Vikram Desai", "Class 8",  40000m, false, true,  false),
    new("S-108", "Ananya Rao",   "Class 8",  40000m, true,  false, true)
];

// ============================================================================
// Task 1: Verify order of application with Aggregate
// ============================================================================
Console.WriteLine("--- Task 1: Delegate Chaining Order Verification (Base = Rs. 50,000) ---");
decimal testBase = 50000m;

Func<decimal, decimal>[] orderA =
[
    DiscountRules.EarlyBird(0.05m),   // 50,000 -> 47,500
    DiscountRules.Sibling(2000m),     // 47,500 -> 45,500
    DiscountRules.Scholarship(0.20m)  // 45,500 -> 36,400
];

Func<decimal, decimal>[] orderB =
[
    DiscountRules.Scholarship(0.20m), // 50,000 -> 40,000
    DiscountRules.EarlyBird(0.05m),   // 40,000 -> 38,000
    DiscountRules.Sibling(2000m)      // 38,000 -> 36,000
];

decimal resultOrderA = DiscountRules.ApplyPipeline(testBase, orderA);
decimal resultOrderB = DiscountRules.ApplyPipeline(testBase, orderB);
Console.WriteLine($"Order A (EarlyBird -> Sibling -> Scholarship): Rs. {resultOrderA:N2}");
Console.WriteLine($"Order B (Scholarship -> EarlyBird -> Sibling): Rs. {resultOrderB:N2}");
Console.WriteLine($"Order matters! Difference: Rs. {Math.Abs(resultOrderA - resultOrderB):N2}");
Console.WriteLine();

// ============================================================================
// Task 2: Lambda with default parameter value
// ============================================================================
Console.WriteLine("--- Task 2: Lambda with Default Parameter Value ---");
Console.WriteLine($"Default 10% off Rs. 40,000: Rs. {DiscountRules.CustomPercentageDiscount(40000m, 10m):N2}");
Console.WriteLine($"Custom  15% off Rs. 40,000: Rs. {DiscountRules.CustomPercentageDiscount(40000m, 15m):N2}");
Console.WriteLine();

// ============================================================================
// Task 5: Before vs After (Procedural vs Delegates/Lambdas/LINQ)
// ============================================================================
var procedural = new ProceduralFeeCalculator();
var functional = new FunctionalFeeEngine();

int eventCount = 0;
functional.FeeCalculated += _ => eventCount++;

var beforeResults = procedural.CalculateBatch(students);
var afterResults = functional.CalculateBatch(students);

bool allMatch = beforeResults.Zip(afterResults, (b, a) => b.FinalFee == a.FinalFee && b.TotalDiscount == a.TotalDiscount).All(x => x);

Console.WriteLine("--- Task 5: Before (Procedural) vs After (Functional) Verification ---");
Console.WriteLine($"{"ID",-6} {"Name",-14} {"Class",-9} {"Base",9} {"Before",10} {"After",10} {"Discount",10}");
Console.WriteLine(new string('-', 74));
for (int i = 0; i < students.Count; i++)
{
    var b = beforeResults[i];
    var a = afterResults[i];
    Console.WriteLine($"{a.StudentId,-6} {a.Name,-14} {a.ClassName,-9} {a.BaseFee,9:N0} {b.FinalFee,10:N2} {a.FinalFee,10:N2} {a.TotalDiscount,10:N2}");
}
Console.WriteLine($"All outputs identical? {allMatch} | FeeCalculated events fired: {eventCount}");
Console.WriteLine();

// ============================================================================
// Task 4: LINQ Grouping & Aggregation by Class in a Single Query
// ============================================================================
Console.WriteLine("--- Task 4: Class-Level Summary (Single LINQ Query) ---");
var classSummary = afterResults
    .GroupBy(r => r.ClassName)
    .Select(g => new
    {
        ClassName = g.Key,
        Students = g.Count(),
        TotalFee = g.Sum(x => x.FinalFee),
        AvgDiscount = Math.Round(g.Average(x => x.TotalDiscount), 2),
        HighestDiscount = g.Max(x => x.TotalDiscount)
    })
    .OrderBy(x => x.ClassName)
    .ToList();

Console.WriteLine($"{"Class",-10} {"Count",5} {"Total Fee",12} {"Avg Discount",14} {"Max Discount",14}");
Console.WriteLine(new string('-', 60));
foreach (var c in classSummary)
{
    Console.WriteLine($"{c.ClassName,-10} {c.Students,5} {c.TotalFee,12:N2} {c.AvgDiscount,14:N2} {c.HighestDiscount,14:N2}");
}
Console.WriteLine();

// ============================================================================
// Task 3: IEnumerable vs IQueryable (Deferred Execution)
// ============================================================================
Console.WriteLine("--- Task 3: IEnumerable vs IQueryable (Deferred Execution) ---");
IQueryable<StudentFeeResult> queryable = afterResults.AsQueryable();
var deferredQuery = queryable.Where(r => r.TotalDiscount > 5000m).Select(r => r.Name);
Console.WriteLine($"Deferred query created (not yet executed): {deferredQuery.Expression}");
Console.WriteLine($"Materialized high-discount students: {string.Join(", ", deferredQuery.ToList())}");
