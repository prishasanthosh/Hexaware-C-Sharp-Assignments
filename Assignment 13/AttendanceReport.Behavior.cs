namespace AttendanceReports;

// Task 3 (Part 2 of 2): Second file adding behaviour to the partial AttendanceReport class
public sealed partial class AttendanceReport
{
    public double AverageAttendancePercentage =>
        Records.Count == 0
            ? 0.0
            : Math.Round(Records.Average(r => r.AttendancePercentage), 2);

    public string OverallGradeBand => AverageAttendancePercentage.ToGradeBand();

    public string FormatSummary()
    {
        var lines = new List<string>
        {
            $"Report ID : {ReportId} | Cohort: {CohortName} | Date: {GeneratedOn:yyyy-MM-dd}",
            new string('-', 72),
            $"{"ID",-8} {"Name",-16} {"Attended",-16} {"Pct",7} {"Grade Band"}"
        };

        foreach (var r in Records)
        {
            lines.Add($"{r.TraineeId,-8} {r.TraineeName,-16} {r.AttendedDuration,-16} {r.AttendancePercentage,6:F2}% {r.AttendancePercentage.ToGradeBand()}");
        }

        lines.Add(new string('-', 72));
        lines.Add($"Average Attendance: {AverageAttendancePercentage:F2}% ({OverallGradeBand})");
        return string.Join(Environment.NewLine, lines);
    }
}

// Task 2: Extension method using a switch expression with relational patterns
public static class AttendanceExtensions
{
    public static string ToGradeBand(this double attendancePercentage) => attendancePercentage switch
    {
        < 0 or > 100 => throw new ArgumentOutOfRangeException(nameof(attendancePercentage), "Percentage must be between 0 and 100."),
        >= 90 => "A (Excellent)",
        >= 80 => "B (Good)",
        >= 70 => "C (Satisfactory)",
        >= 60 => "D (Warning)",
        _ => "F (Critical - Below Threshold)"
    };
}
