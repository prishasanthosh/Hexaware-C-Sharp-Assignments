# ADO.NET vs. EF Core 10 Comparison – Set 3: Learner Progress

## 1. SQL Generated for "Learners with Enrollment Count" (Task 4)

### ADO.NET (Hand-written SQL)
```sql
SELECT
    l.LearnerId,
    l.FullName,
    COUNT(e.EnrollmentId) AS EnrollmentCount,
    COALESCE(AVG(e.ProgressPercent), 0) AS AvgProgressPercent
FROM dbo.Learners l
LEFT JOIN dbo.Enrollments e ON e.LearnerId = l.LearnerId
GROUP BY l.LearnerId, l.FullName
ORDER BY l.LearnerId;
```

### EF Core 10 (Projection with `AsNoTracking`)
EF Core translates the LINQ `.Select(l => new LearnerEnrollmentSummary(...))` into a single parameterized SQL query selecting only the 4 projected columns using `COUNT(*)` and `AVG(...)` subqueries/joins—without tracking entities in the change tracker.

## 2. Performance & Developer Trade-offs

| Aspect | ADO.NET (`Microsoft.Data.SqlClient`) | EF Core 10 |
|---|---|---|
| **Runtime overhead** | Lowest — direct `SqlDataReader` mapping, zero change tracker or query translation cost. | Slightly higher on cold start (query compilation), near-identical on warm cached queries when using `AsNoTracking()` + projection. |
| **SQL control** | Full manual control over hints, CTEs, and temp tables. | Generated SQL is very good for CRUD/projections; complex reporting can drop to raw SQL (`SqlQuery<T>`). |
| **Productivity & safety** | More boilerplate (`GetInt32(0)`, manual mapping). | Strong typing, migrations, Fluent API constraints, and automatic parameterization. |
| **Best fit** | Ultra-low-latency hot paths, bulk ETL, complex tuned reports. | Most business applications, domain CRUD, and rapid schema evolution. |

## 3. Fixing the N+1 Problem (Task 3)
- **Lazy loading (`UseLazyLoadingProxies`)** fired **1 query** for `Learners` plus **N separate queries** inside the `foreach` loop (`1 + 3 = 4` round-trips even with 3 learners).
- **`Include` / `ThenInclude`** fixed it by loading related `Enrollments` and `Course` rows in **1 SQL JOIN query**.
- **Projection (`Select`)** was the fastest and leanest fix because it computed `COUNT` and `AVG` on SQL Server and sent back only the 4 summary columns.
