using AttendanceReports;
using Microsoft.Extensions.Logging;

// Task 4: Configure ILogger (console provider)
using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddSimpleConsole(options =>
    {
        options.SingleLine = true;
        options.TimestampFormat = "HH:mm:ss ";
    });
});
ILogger logger = loggerFactory.CreateLogger("AttendanceProcessor");

Console.WriteLine("=== Set 3: Attendance Records and Reports (.NET 10 / C# 14) ===");
Console.WriteLine();

// ============================================================================
// Task 1: Equality comparison for positional record vs readonly struct
// ============================================================================
var d1 = new Duration(120);
var d2 = new Duration(120);
var d3 = new Duration(90);

var rec1 = new AttendanceRecord("T-101", "Aarav Sharma", new DateOnly(2026, 12, 24), d1, new Duration(120), true);
var rec2 = new AttendanceRecord("T-101", "Aarav Sharma", new DateOnly(2026, 12, 24), d2, new Duration(120), true);
var rec3 = rec1 with { AttendedDuration = d3 }; // Non-destructive mutation via `with`

Console.WriteLine("--- Task 1: Equality Behaviour ---");
Console.WriteLine($"Duration struct: d1 == d2 -> {d1 == d2}, d1.Equals(d2) -> {d1.Equals(d2)}, d1 == d3 -> {d1 == d3}");
Console.WriteLine($"AttendanceRecord: rec1 == rec2 -> {rec1 == rec2}, ReferenceEquals(rec1, rec2) -> {ReferenceEquals(rec1, rec2)}");
Console.WriteLine($"After `with` copy: rec1 == rec3 -> {rec1 == rec3} (rec1 still {rec1.AttendedDuration}, rec3 is {rec3.AttendedDuration})");
Console.WriteLine();

// ============================================================================
// Task 2, 3 & 4: Guard clauses, custom exception + inner exception, ILogger, partial report
// ============================================================================
var rawInputs = new (string? Id, string? Name, int Attended, int Scheduled, bool Present)[]
{
    ("T-101", "Aarav Sharma", 115, 120, true),
    ("T-102", "Priya Nair",   100, 120, true),
    ("T-103", "Rohan Verma",   88, 120, true),
    ("T-104", "Meera Iyer",    75, 120, true),
    ("T-105", "Kabir Patel",   45, 120, true),
    ("T-106", "Bad Row",      -10, 120, true),  // Invalid: negative minutes
    ("T-107", "Overflow Row", 150, 120, true),  // Invalid: attended > scheduled
    ("T-108", "   ",           90, 120, true)   // Invalid: blank name
};

var validRecords = new List<AttendanceRecord>();

Console.WriteLine("--- Task 4: Validating Records with Guard Clauses & ILogger ---");
foreach (var row in rawInputs)
{
    try
    {
        var record = AttendanceGuard.ValidateAndCreate(
            row.Id, row.Name, new DateOnly(2026, 12, 24), row.Attended, row.Scheduled, row.Present);
        validRecords.Add(record);
    }
    catch (InvalidAttendanceDataException ex)
    {
        logger.LogError(ex, "Skipped invalid row ({TraineeId}): {Message} | Inner: {Inner}",
            ex.TraineeId, ex.Message, ex.InnerException?.Message);
    }
}

Console.WriteLine();
Console.WriteLine("--- Task 2 & 3: Partial Class Report Summary ---");
var report = new AttendanceReport
{
    ReportId = "RPT-2026-12",
    CohortName = "DotNet-Batch-03",
    GeneratedOn = new DateOnly(2026, 12, 24),
    Records = validRecords
};
Console.WriteLine(report.FormatSummary());
Console.WriteLine();

// ============================================================================
// Task 5: Covariance (IEnumerable<out T>) and Contravariance (Action<in T>)
// ============================================================================
Console.WriteLine("--- Task 5: Covariance & Contravariance ---");

// Covariance (`out T`): IEnumerable<Trainee> -> IEnumerable<Person> is ALLOWED (read-only output)
IEnumerable<Trainee> trainees = [new Trainee("Aarav Sharma", "Batch-03"), new Trainee("Priya Nair", "Batch-03")];
IEnumerable<Person> people = trainees;
Console.WriteLine("Covariance (IEnumerable<out T>):");
foreach (Person p in people)
{
    Console.WriteLine($"  Read as Person: {p.Name}");
}

// Contravariance (`in T`): Action<Person> -> Action<Trainee> is ALLOWED (write-only input)
Action<Person> printPerson = p => Console.WriteLine($"  Processed Person: {p.Name}");
Action<Trainee> printTrainee = printPerson;
Console.WriteLine("Contravariance (Action<in T>):");
printTrainee(new Trainee("Rohan Verma", "Batch-03"));
