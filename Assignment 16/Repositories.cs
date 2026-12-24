using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LearnerProgress;

// Task 2 & 5: Repository interface injected into the service
public interface ILearnerRepository
{
    Task<Learner> AddAsync(Learner learner, CancellationToken ct = default);
    Task UpdateAsync(Learner learner, CancellationToken ct = default);
    Task DeleteAsync(int learnerId, CancellationToken ct = default);
    Task<List<Learner>> GetAllNoTrackingAsync(CancellationToken ct = default);

    // Task 3: N+1 demo vs Include vs Projection
    Task<List<string>> DemoNPlusOneLazyLoadingAsync(CancellationToken ct = default);
    Task<List<Learner>> GetWithIncludeAsync(CancellationToken ct = default);
    Task<List<LearnerEnrollmentSummary>> GetEnrollmentSummariesEfAsync(CancellationToken ct = default);
}

public sealed class EfLearnerRepository(LearningDbContext db) : ILearnerRepository
{
    public async Task<Learner> AddAsync(Learner learner, CancellationToken ct = default)
    {
        db.Learners.Add(learner);
        await db.SaveChangesAsync(ct);
        return learner;
    }

    public async Task UpdateAsync(Learner learner, CancellationToken ct = default)
    {
        db.Learners.Update(learner);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int learnerId, CancellationToken ct = default)
    {
        var learner = await db.Learners.FindAsync([learnerId], ct);
        if (learner is not null)
        {
            db.Learners.Remove(learner);
            await db.SaveChangesAsync(ct);
        }
    }

    public Task<List<Learner>> GetAllNoTrackingAsync(CancellationToken ct = default) =>
        db.Learners.AsNoTracking().OrderBy(l => l.LearnerId).ToListAsync(ct);

    // Task 3a: N+1 problem triggered by lazy loading inside a loop
    // Fires 1 query for Learners + N separate SELECT queries for Enrollments!
    public async Task<List<string>> DemoNPlusOneLazyLoadingAsync(CancellationToken ct = default)
    {
        var learners = await db.Learners.ToListAsync(ct); // 1 query
        var lines = new List<string>();
        foreach (var learner in learners)
        {
            int count = learner.Enrollments.Count; // +1 query per learner (N+1!)
            lines.Add($"{learner.FullName}: {count} enrollments");
        }
        return lines;
    }

    // Task 3b: Fix 1 — Eager loading with Include (1 SQL JOIN query)
    public Task<List<Learner>> GetWithIncludeAsync(CancellationToken ct = default) =>
        db.Learners
          .AsNoTracking()
          .Include(l => l.Enrollments)
              .ThenInclude(e => e.Course)
          .ToListAsync(ct);

    // Task 3c & 4: Fix 2 — Projection directly in SQL (leanest query, returns only needed columns)
    public Task<List<LearnerEnrollmentSummary>> GetEnrollmentSummariesEfAsync(CancellationToken ct = default) =>
        db.Learners
          .AsNoTracking()
          .Select(l => new LearnerEnrollmentSummary(
              l.LearnerId,
              l.FullName,
              l.Enrollments.Count,
              l.Enrollments.Any() ? l.Enrollments.Average(e => e.ProgressPercent) : 0m
          ))
          .OrderBy(x => x.LearnerId)
          .ToListAsync(ct);
}

// Task 4: Equivalent ADO.NET implementation using Microsoft.Data.SqlClient
public sealed class AdoNetProgressReader(string connectionString)
{
    private const string Sql = """
        SELECT
            l.LearnerId,
            l.FullName,
            COUNT(e.EnrollmentId) AS EnrollmentCount,
            COALESCE(AVG(e.ProgressPercent), 0) AS AvgProgressPercent
        FROM dbo.Learners l
        LEFT JOIN dbo.Enrollments e ON e.LearnerId = l.LearnerId
        GROUP BY l.LearnerId, l.FullName
        ORDER BY l.LearnerId;
        """;

    public async Task<(List<LearnerEnrollmentSummary> Data, long ElapsedMs)> GetSummariesAsync(CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var results = new List<LearnerEnrollmentSummary>();

        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(Sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            results.Add(new LearnerEnrollmentSummary(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetInt32(2),
                Math.Round(reader.GetDecimal(3), 2)
            ));
        }

        sw.Stop();
        return (results, sw.ElapsedMilliseconds);
    }
}
