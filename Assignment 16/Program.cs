using System.Diagnostics;
using LearnerProgress;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

string connectionString =
    Environment.GetEnvironmentVariable("LEARNING_DB_CONN")
    ?? "Server=localhost;Database=LearnerProgressDb;Trusted_Connection=True;TrustServerCertificate=True;";

// Task 5: Configure Dependency Injection (DbContext + Repository + Service)
var services = new ServiceCollection();

services.AddLogging(b => b.AddSimpleConsole(o => o.SingleLine = true).SetMinimumLevel(LogLevel.Information));

services.AddDbContext<LearningDbContext>((sp, options) =>
{
    options.UseSqlServer(connectionString)
           .UseLazyLoadingProxies() // Enables Task 3 N+1 reproduction
           .LogTo(msg => Console.WriteLine($"[EF SQL] {msg}"), [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
           .EnableSensitiveDataLogging();
});

services.AddScoped<ILearnerRepository, EfLearnerRepository>();
services.AddScoped<LearnerProgressService>();
services.AddSingleton(new AdoNetProgressReader(connectionString));

using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();

var db = scope.ServiceProvider.GetRequiredService<LearningDbContext>();
var repo = scope.ServiceProvider.GetRequiredService<ILearnerRepository>();
var service = scope.ServiceProvider.GetRequiredService<LearnerProgressService>();
var adoReader = scope.ServiceProvider.GetRequiredService<AdoNetProgressReader>();

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

Console.WriteLine("=== Set 3: Learner Progress with EF Core 10 & ADO.NET ===");

// Ensure database schema exists (in production, run `dotnet ef database update`)
await db.Database.MigrateAsync(cts.Token);

// Seed minimal demo rows if empty
if (!await db.Learners.AnyAsync(cts.Token))
{
    var c1 = new Course { Code = "CS101", Title = "C# 14 Fundamentals", DurationHours = 20 };
    var c2 = new Course { Code = "SQL201", Title = "SQL Server Tuning", DurationHours = 16 };
    db.Courses.AddRange(c1, c2);

    var l1 = new Learner { FullName = "Aarav Sharma", Email = "aarav@example.com" };
    var l2 = new Learner { FullName = "Priya Nair",   Email = "priya@example.com" };
    var l3 = new Learner { FullName = "Rohan Verma",  Email = "rohan@example.com" };
    db.Learners.AddRange(l1, l2, l3);
    await db.SaveChangesAsync(cts.Token);

    db.Enrollments.AddRange(
        new Enrollment { LearnerId = l1.LearnerId, CourseId = c1.CourseId, ProgressPercent = 85m },
        new Enrollment { LearnerId = l1.LearnerId, CourseId = c2.CourseId, ProgressPercent = 60m },
        new Enrollment { LearnerId = l2.LearnerId, CourseId = c1.CourseId, ProgressPercent = 100m }
    );
    await db.SaveChangesAsync(cts.Token);
}

// Task 2: CRUD + AsNoTracking
var added = await service.RegisterLearnerAsync("Meera Iyer", "meera@example.com", cts.Token);
added.FullName = "Meera Iyer (Updated)";
await repo.UpdateAsync(added, cts.Token);
var allReadOnly = await repo.GetAllNoTrackingAsync(cts.Token);
Console.WriteLine($"Learners (AsNoTracking): {allReadOnly.Count}");
await repo.DeleteAsync(added.LearnerId, cts.Token);

// Task 3: Reproduce N+1 vs Fix with Include & Projection
Console.WriteLine("\n--- Task 3a: N+1 Lazy Loading (watch multiple [EF SQL] SELECTs) ---");
var nPlusOne = await repo.DemoNPlusOneLazyLoadingAsync(cts.Token);
nPlusOne.ForEach(Console.WriteLine);

Console.WriteLine("\n--- Task 3b: Eager Loading with Include (1 query) ---");
var eager = await repo.GetWithIncludeAsync(cts.Token);
Console.WriteLine($"Loaded {eager.Count} learners with related enrollments in 1 query.");

// Task 4: Compare EF Core Projection vs ADO.NET
Console.WriteLine("\n--- Task 4: EF Core vs ADO.NET Comparison ---");
var swEf = Stopwatch.StartNew();
var efSummaries = await service.GetDashboardAsync(cts.Token);
swEf.Stop();

var (adoSummaries, adoMs) = await adoReader.GetSummariesAsync(cts.Token);

Console.WriteLine($"EF Core time: {swEf.ElapsedMilliseconds} ms | Rows: {efSummaries.Count}");
Console.WriteLine($"ADO.NET time: {adoMs} ms | Rows: {adoSummaries.Count}");
