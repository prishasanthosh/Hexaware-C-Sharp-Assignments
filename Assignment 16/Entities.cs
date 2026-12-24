namespace LearnerProgress;

public class Learner
{
    public int LearnerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // virtual enables EF Core lazy loading proxies (used to reproduce N+1 in Task 3)
    public virtual ICollection<Enrollment> Enrollments { get; set; } = [];
}

public class Course
{
    public int CourseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int DurationHours { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = [];
}

public class Enrollment
{
    public int EnrollmentId { get; set; }
    public int LearnerId { get; set; }
    public int CourseId { get; set; }
    public decimal ProgressPercent { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public virtual Learner Learner { get; set; } = null!;
    public virtual Course Course { get; set; } = null!;
}

// DTO for projection & ADO.NET comparison (Task 3 & 4)
public sealed record LearnerEnrollmentSummary(
    int LearnerId,
    string FullName,
    int EnrollmentCount,
    decimal AvgProgressPercent
);
