namespace HospitalBilling;

// Task 2: Patient and Doctor classes associated with Visit by composition (has-a)
public class Patient(string patientId, string fullName, bool hasInsurance)
{
    public string PatientId { get; } = patientId;
    public string FullName { get; } = fullName;
    public bool HasInsurance { get; } = hasInsurance;

    public override string ToString() => $"{FullName} ({PatientId})";
}

public class Doctor(string doctorId, string fullName, string specialty, decimal consultationFee)
{
    public string DoctorId { get; } = doctorId;
    public string FullName { get; } = fullName;
    public string Specialty { get; } = specialty;
    public decimal ConsultationFee { get; } = consultationFee;

    public override string ToString() => $"Dr. {FullName} - {Specialty}";
}
