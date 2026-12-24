using System.Text;
using System.Text.Json;
using CourseWaitlist;

Console.WriteLine("=== Set 3: Course Waitlist and Roster Export (.NET 10 / C# 14) ===");
Console.WriteLine();

string baseDir = AppContext.BaseDirectory;
string exportsDir = Path.Combine(baseDir, "exports");
string archiveRoot = Path.Combine(baseDir, "archive");
Directory.CreateDirectory(exportsDir);

// ============================================================================
// Task 5: Seed a simulated "yesterday" export and archive it into a dated folder
// ============================================================================
string yesterdayStamp = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
string yesterdayFile = Path.Combine(exportsDir, $"roster_{yesterdayStamp}.csv");
if (!File.Exists(yesterdayFile))
{
    File.WriteAllText(yesterdayFile, "LearnerId,Name,CourseCode\nL-000,Old Export,DOTNET-201\n");
    File.SetLastWriteTime(yesterdayFile, DateTime.Today.AddDays(-1));
}

Console.WriteLine("--- Task 5: Archiving Yesterday's Exports ---");
var dirInfo = new DirectoryInfo(exportsDir);
int archivedCount = 0;

foreach (FileInfo file in dirInfo.GetFiles("*.*"))
{
    if (file.LastWriteTime.Date < DateTime.Today)
    {
        string dateFolder = Path.Combine(archiveRoot, file.LastWriteTime.ToString("yyyy-MM-dd"));
        Directory.CreateDirectory(dateFolder);
        string destPath = Path.Combine(dateFolder, file.Name);
        file.MoveTo(destPath, overwrite: true);
        archivedCount++;
        Console.WriteLine($"Archived '{file.Name}' -> archive/{file.LastWriteTime:yyyy-MM-dd}/{file.Name}");
    }
}
Console.WriteLine($"Total archived files: {archivedCount}");
Console.WriteLine();

// ============================================================================
// Load sample registrations (with duplicates)
// ============================================================================
List<Registration> rawRegistrations =
[
    new("L-101", "Aarav Sharma", "DOTNET-201", 3, DateTime.Parse("2026-12-20T09:15:00"), 92),
    new("L-102", "Priya Nair",   "DOTNET-201", 1, DateTime.Parse("2026-12-20T08:30:00"), 88),
    new("L-101", "Aarav Sharma", "DOTNET-201", 3, DateTime.Parse("2026-12-20T09:45:00"), 92), // duplicate
    new("L-103", "Rohan Verma",  "DOTNET-201", 3, DateTime.Parse("2026-12-20T08:45:00"), 88),
    new("L-104", "Meera Iyer",   "SQL-202",    2, DateTime.Parse("2026-12-21T10:00:00"), 95),
    new("L-105", "Kabir Patel",  "SQL-202",    2, DateTime.Parse("2026-12-21T09:10:00"), 85),
    new("L-104", "Meera Iyer",   "SQL-202",    2, DateTime.Parse("2026-12-21T11:30:00"), 95), // duplicate
    new("L-106", "Sneha Gupta",  "DOTNET-201", 2, DateTime.Parse("2026-12-20T09:00:00"), 92),
    new("L-107", "Vikram Desai", "SQL-202",    1, DateTime.Parse("2026-12-21T08:50:00"), 90)
];

// ============================================================================
// Task 2: Deduplicate with HashSet & check FrozenSet prerequisites
// ============================================================================
var seen = new HashSet<Registration>(new RegistrationKeyComparer());
var uniqueRegistrations = new List<Registration>();
int duplicatesRemoved = 0;

foreach (var reg in rawRegistrations)
{
    if (seen.Add(reg))
        uniqueRegistrations.Add(reg);
    else
        duplicatesRemoved++;
}

Console.WriteLine("--- Task 2: Deduplication & Prerequisites (FrozenSet) ---");
Console.WriteLine($"Input registrations  : {rawRegistrations.Count}");
Console.WriteLine($"Duplicates removed   : {duplicatesRemoved}");
Console.WriteLine($"Unique registrations : {uniqueRegistrations.Count}");
Console.WriteLine($"Prerequisites        : {string.Join(", ", CourseCatalog.Prerequisites)} (Contains SQL101? {CourseCatalog.Prerequisites.Contains("SQL101")})");
Console.WriteLine();

// ============================================================================
// Task 1: PriorityQueue waitlist (seniority DESC, then registration time ASC)
// ============================================================================
Console.WriteLine("--- Task 1: PriorityQueue Promotion Order (Top 4 Seats) ---");
var waitlist = new PriorityQueue<Registration, WaitlistPriority>();

foreach (var reg in uniqueRegistrations)
{
    waitlist.Enqueue(reg, new WaitlistPriority(reg.SeniorityLevel, reg.RegisteredAt));
}

int seat = 1;
while (waitlist.Count > 0 && seat <= 4)
{
    var promoted = waitlist.Dequeue();
    Console.WriteLine($"Seat {seat++}: {promoted.Name,-14} ({promoted.CourseCode}) | Seniority: {promoted.SeniorityLevel} | Registered: {promoted.RegisteredAt:yyyy-MM-dd HH:mm}");
}
Console.WriteLine();

// ============================================================================
// Task 3: Sort roster with custom comparer (List<T>.Sort vs LINQ OrderBy)
// ============================================================================
var listCopy = new List<Registration>(uniqueRegistrations);
listCopy.Sort(new RosterComparer()); // In-place, NOT guaranteed stable

var linqSorted = uniqueRegistrations
    .OrderBy(r => r.CourseCode, StringComparer.OrdinalIgnoreCase)
    .ThenByDescending(r => r.AssessmentScore)
    .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
    .ToList(); // Guaranteed stable sort

Console.WriteLine("--- Task 3: Sorted Roster (Course ASC, Score DESC, Name ASC) ---");
Console.WriteLine($"{"ID",-6} {"Name",-14} {"Course",-12} {"Score",5} {"Sen",3}");
Console.WriteLine(new string('-', 46));
foreach (var r in linqSorted)
{
    Console.WriteLine($"{r.LearnerId,-6} {r.Name,-14} {r.CourseCode,-12} {r.AssessmentScore,5} {r.SeniorityLevel,3}");
}
Console.WriteLine("Note: List<T>.Sort (IntroSort) is in-place and unstable; LINQ OrderBy (merge/stable sort) preserves original relative order on ties.");
Console.WriteLine();

// ============================================================================
// Task 4: Export to JSON (System.Text.Json source gen) & Excel-compatible CSV
// ============================================================================
string todayStamp = DateTime.Today.ToString("yyyy-MM-dd");
string jsonPath = Path.Combine(exportsDir, $"roster_{todayStamp}.json");
string csvPath = Path.Combine(exportsDir, $"roster_{todayStamp}.csv");

string jsonOutput = JsonSerializer.Serialize(linqSorted, RosterJsonContext.Default.ListRegistration);
File.WriteAllText(jsonPath, jsonOutput, Encoding.UTF8);

// UTF-8 with BOM makes Excel open special characters cleanly
using (var writer = new StreamWriter(csvPath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
{
    writer.WriteLine("LearnerId,Name,CourseCode,SeniorityLevel,RegisteredAt,AssessmentScore");
    foreach (var r in linqSorted)
    {
        writer.WriteLine($"{r.LearnerId},"{r.Name}",{r.CourseCode},{r.SeniorityLevel},{r.RegisteredAt:yyyy-MM-dd HH:mm:ss},{r.AssessmentScore}");
    }
}

Console.WriteLine("--- Task 4: Exports Written ---");
Console.WriteLine($"JSON (Source Generated): {jsonPath}");
Console.WriteLine($"CSV  (Excel UTF-8 BOM) : {csvPath}");
