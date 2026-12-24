using System.Collections.Frozen;
using System.Text.Json.Serialization;

namespace CourseWaitlist;

public sealed record Registration(
    string LearnerId,
    string Name,
    string CourseCode,
    int SeniorityLevel,       // Higher = more senior (e.g., 3 = Senior, 2 = Mid, 1 = Junior)
    DateTime RegisteredAt,
    int AssessmentScore
);

// Task 1: Priority key for PriorityQueue (higher seniority first, then earlier registration)
public readonly record struct WaitlistPriority(int SeniorityLevel, DateTime RegisteredAt)
    : IComparable<WaitlistPriority>
{
    public int CompareTo(WaitlistPriority other)
    {
        // Higher seniority comes FIRST (descending)
        int seniorityCmp = other.SeniorityLevel.CompareTo(SeniorityLevel);
        if (seniorityCmp != 0) return seniorityCmp;

        // Earlier timestamp comes FIRST (ascending)
        return RegisteredAt.CompareTo(other.RegisteredAt);
    }
}

// Task 2: Custom equality comparer for deduplicating registrations by (LearnerId, CourseCode)
public sealed class RegistrationKeyComparer : IEqualityComparer<Registration>
{
    public bool Equals(Registration? x, Registration? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;
        return string.Equals(x.LearnerId, y.LearnerId, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.CourseCode, y.CourseCode, StringComparison.OrdinalIgnoreCase);
    }

    public int GetHashCode(Registration obj) =>
        HashCode.Combine(
            StringComparer.OrdinalIgnoreCase.GetHashCode(obj.LearnerId),
            StringComparer.OrdinalIgnoreCase.GetHashCode(obj.CourseCode));
}

// Task 3: Custom comparer sorting by Course (ASC), Score (DESC), Name (ASC)
public sealed class RosterComparer : IComparer<Registration>
{
    public int Compare(Registration? x, Registration? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;

        int courseCmp = string.Compare(x.CourseCode, y.CourseCode, StringComparison.OrdinalIgnoreCase);
        if (courseCmp != 0) return courseCmp;

        int scoreCmp = y.AssessmentScore.CompareTo(x.AssessmentScore); // Descending score
        if (scoreCmp != 0) return scoreCmp;

        return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
    }
}

// Task 4: System.Text.Json Source Generation context (reflection-free, AOT-friendly)
[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(List<Registration>))]
public partial class RosterJsonContext : JsonSerializerContext
{
}

// Task 2: Immutable prerequisite lookup using FrozenSet<string>
public static class CourseCatalog
{
    public static readonly FrozenSet<string> Prerequisites =
        new[] { "CS101", "SQL101", "GIT101" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
}
