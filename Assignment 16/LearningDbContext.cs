using Microsoft.EntityFrameworkCore;

namespace LearnerProgress;

// Task 1: DbContext configured with Fluent API
public class LearningDbContext(DbContextOptions<LearningDbContext> options) : DbContext(options)
{
    public DbSet<Learner> Learners => Set<Learner>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Learner>(entity =>
        {
            entity.ToTable("Learners");
            entity.HasKey(l => l.LearnerId);
            entity.Property(l => l.FullName).HasMaxLength(120).IsRequired();
            entity.Property(l => l.Email).HasMaxLength(150).IsRequired();
            entity.HasIndex(l => l.Email).IsUnique();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");
            entity.HasKey(c => c.CourseId);
            entity.Property(c => c.Code).HasMaxLength(20).IsRequired();
            entity.HasIndex(c => c.Code).IsUnique();
            entity.Property(c => c.Title).HasMaxLength(150).IsRequired();
            entity.Property(c => c.DurationHours).IsRequired();
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("Enrollments");
            entity.HasKey(e => e.EnrollmentId);
            entity.Property(e => e.ProgressPercent).HasPrecision(5, 2);

            entity.HasIndex(e => new { e.LearnerId, e.CourseId }).IsUnique();

            entity.HasOne(e => e.Learner)
                  .WithMany(l => l.Enrollments)
                  .HasForeignKey(e => e.LearnerId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Course)
                  .WithMany(c => c.Enrollments)
                  .HasForeignKey(e => e.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
