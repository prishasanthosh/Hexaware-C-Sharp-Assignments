namespace AttendanceReports;

// Task 3 (Part 1 of 2): Partial class representing auto-generated data fields
public sealed partial class AttendanceReport
{
    public required string ReportId { get; init; }
    public required string CohortName { get; init; }
    public required DateOnly GeneratedOn { get; init; }
    public required IReadOnlyList<AttendanceRecord> Records { get; init; }
}
