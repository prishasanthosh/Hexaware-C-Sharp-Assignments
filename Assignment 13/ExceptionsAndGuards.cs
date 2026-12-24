namespace AttendanceReports;

// Task 4: Custom exception wrapping lower-level validation errors via innerException
public sealed class InvalidAttendanceDataException : Exception
{
    public string? TraineeId { get; }

    public InvalidAttendanceDataException(string message, string? traineeId = null, Exception? innerException = null)
        : base(message, innerException)
    {
        TraineeId = traineeId;
    }
}

// Task 4: Guard clauses for validating incoming attendance data
public static class AttendanceGuard
{
    public static AttendanceRecord ValidateAndCreate(
        string? traineeId,
        string? traineeName,
        DateOnly sessionDate,
        int attendedMinutes,
        int scheduledMinutes,
        bool isPresent)
    {
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(traineeId);
            ArgumentException.ThrowIfNullOrWhiteSpace(traineeName);

            if (scheduledMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(scheduledMinutes), "Scheduled minutes must be positive.");

            if (attendedMinutes > scheduledMinutes)
                throw new ArgumentOutOfRangeException(nameof(attendedMinutes), "Attended minutes cannot exceed scheduled minutes.");

            var attended = new Duration(attendedMinutes);
            var scheduled = new Duration(scheduledMinutes);

            return new AttendanceRecord(traineeId, traineeName, sessionDate, attended, scheduled, isPresent);
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException)
        {
            throw new InvalidAttendanceDataException(
                $"Failed to create attendance record for trainee '{traineeId ?? "<null>"}'.",
                traineeId,
                ex);
        }
    }
}
