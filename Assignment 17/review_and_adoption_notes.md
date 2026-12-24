# Modernisation Review Notes & Feature Adoption – Set 3: Healthcare Reporting

## 1. File-Based App Limitations & `dotnet project convert` (Tasks 2 & 3)
Running a single-file app (`dotnet run csv_summary.cs`) is ideal for quick scripts, prototypes, and utilities without `.csproj` boilerplate.

**Limitations of File-Based Apps:**
- Single-file scope makes large multi-module domain architectures hard to maintain.
- Limited IDE/solution tooling compared to full `.csproj`/`.slnx` projects (unit test discovery, analyzers, multi-project references).
- Harder to manage complex build targets, NuGet version locks, and CI/CD packaging.

**Converting to a Project:**
```bash
dotnet project convert csv_summary.cs
```
This command scaffolds a standard `.csproj` alongside `csv_summary.cs` and moves any `#:property` / `#:package` directives into the project file so the app can grow with tests, multiple files, and CI pipelines.

---

## 2. AI-Generated Refactoring Review (Task 4)

| # | AI-Generated Suggestion | Decision | Reason |
|---|---|---|---|
| 1 | Replace manual backing fields (`_facilityName`, `_taxRate`) with C# 14 `field` keyword | **ACCEPT** | Eliminates boilerplate backing fields while keeping guard validation intact and readable. |
| 2 | Group `TotalBilled`, `InsuredOnly`, and `FormatDepartmentSummary` into an `extension(IEnumerable<PatientVisit>)` block | **ACCEPT** | Cleaner grouping than scattered static methods; allows natural property-style access (`allVisits.TotalBilled`). |
| 3 | Replace `new List<PatientVisit>(...)` + `AddRange(...)` with collection expressions `[.. Visits, .. urgentAddOns]` | **ACCEPT** | Concise, idiomatic, and lets the compiler choose optimal allocation. |
| 4 | Convert the entire `HealthcareReport` class into a deeply nested tuple-returning static pipeline | **REJECT** | Hurts readability and debuggability in a regulated healthcare domain where explicit named models matter. |
| 5 | Use `unsafe` pointer parsing for CSV to chase microsecond gains | **REJECT** | Unnecessary risk for a small reporting CSV; introduces memory-safety hazards with negligible real-world benefit. |

---

## 3. C# 14 / .NET 10 Feature Adoption Table (Task 5)

| Feature | Adopted? | Justification |
|---|---|---|
| **`field` keyword** | **Yes** | Removes private backing-field boilerplate while keeping inline validation. |
| **Extension members (`extension(...)`)** | **Yes** | Enables clean extension properties (`TotalBilled`, `InsuredOnly`) alongside methods. |
| **Collection expressions (`[.. a, .. b]`)** | **Yes** | Cleaner, unified syntax for initializing and merging collections. |
| **Partial constructors** | **Yes** | Cleanly splits generated/contract declarations from implementation logic in `HealthcareReport`. |
| **File-based apps (`dotnet run app.cs`)** | **Yes (for utility)** | Great for standalone CSV summary tooling; converted to `.csproj` when growth is needed. |
| **Lambda parameter modifiers (`ref`/`in`/`out`)** | **Not adopted** | Not needed in simple LINQ reporting projections; adds visual noise without gain here. |
| **Null-conditional assignment (`a?.B = c`)** | **Not adopted** | Domain validation prefers explicit non-null invariants over silently skipping assignments. |
