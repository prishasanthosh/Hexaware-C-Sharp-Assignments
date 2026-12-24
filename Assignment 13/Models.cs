namespace AttendanceReports;

// Task 1a: Positional record for immutable attendance records (value-based equality + with-expressions)
public record AttendanceRecord(
    string TraineeId,
    string TraineeName,
    DateOnly SessionDate,
    Duration AttendedDuration,
    Duration ScheduledDuration,
    bool IsPresent
)
{
    public double AttendancePercentage =>
        ScheduledDuration.TotalMinutes <= 0
            ? 0.0
            : Math.Round((double)AttendedDuration.TotalMinutes / ScheduledDuration.TotalMinutes * 100.0, 2);
}

// Task 1b: Readonly struct for a small, immutable value object (Duration)
public readonly struct Duration : IEquatable<Duration>
{
    public int TotalMinutes { get; }

    public Duration(int totalMinutes)
    {
        if (totalMinutes < 0)
            throw new ArgumentOutOfRangeException(nameof(totalMinutes), "Duration cannot be negative.");
        TotalMinutes = totalMinutes;
    }

    public int Hours => TotalMinutes / 60;
    public int Minutes => TotalMinutes % 60;

    public bool Equals(Duration other) => TotalMinutes == other.TotalMinutes;
    public override bool Equals(object? obj) => obj is Duration other && Equals(other);
    public override int GetHashCode() => TotalMinutes.GetHashCode();

    public static bool operator ==(Duration left, Duration right) => left.Equals(right);
    public static bool operator !=(Duration left, Duration right) => !left.Equals(right);

    public override string ToString() => $"{Hours}h {Minutes:D2}m ({TotalMinutes} min)";
}

// Task 5: Simple hierarchy to demonstrate covariance (IEnumerable<out T>) & contravariance (Action<in T>)
public class Person(string name)
{
    public string Name { get; } = name;
    public override string ToString() => Name;
}

public class Trainee(string name, string batch) : Person(name)
{
    public string Batch { get; } = batch;
    public override string ToString() => $"{Name} ({Batch})";
}
