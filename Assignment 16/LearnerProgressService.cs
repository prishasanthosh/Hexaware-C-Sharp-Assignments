namespace LearnerProgress;

// Task 5: Service receiving ILearnerRepository via Dependency Injection
public sealed class LearnerProgressService(ILearnerRepository repository)
{
    public async Task<Learner> RegisterLearnerAsync(string fullName, string email, CancellationToken ct = default)
    {
        var learner = new Learner { FullName = fullName, Email = email };
        return await repository.AddAsync(learner, ct);
    }

    public Task<List<LearnerEnrollmentSummary>> GetDashboardAsync(CancellationToken ct = default) =>
        repository.GetEnrollmentSummariesEfAsync(ct);
}
