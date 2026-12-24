namespace HospitalBilling;

// Task 1 & 4: Abstract base class holding shared billing state, invoice format,
// and IPayable implementation.
public abstract class Visit : IPayable, IDisposable
{
    // Task 3: Static field & static constructor (runs ONCE per type before first use)
    private static int _totalVisitsCreated;
    public static int TotalVisitsCreated => _totalVisitsCreated;

    static Visit()
    {
        _totalVisitsCreated = 0;
        Console.WriteLine("[Static Constructor] Visit billing engine initialized.");
    }

    // Encapsulated fields/properties
    public string VisitId { get; }
    public DateTime VisitDate { get; }
    public Patient Patient { get; }      // Composition
    public Doctor Doctor { get; }        // Composition
    public abstract string VisitType { get; }

    // IPayable state
    private bool _isPaid;
    private string _paymentMethod = "Unpaid";
    public bool IsPaid => _isPaid;
    public decimal AmountDue => CalculateBill();

    private bool _disposed;

    // Task 3: Base constructor called by subclasses via `: base(...)`
    protected Visit(string visitId, Patient patient, Doctor doctor, DateTime visitDate)
    {
        VisitId = visitId;
        Patient = patient;
        Doctor = doctor;
        VisitDate = visitDate;
        _totalVisitsCreated++;
    }

    // Task 1: Abstract method overridden by each subclass
    public abstract decimal CalculateBill();

    // Task 2: Method overloading — variant with optional discount & tax rate
    public decimal CalculateBill(decimal discountPercent, decimal taxRatePercent = 0m)
    {
        decimal baseAmount = CalculateBill();
        decimal discounted = baseAmount - (baseAmount * (discountPercent / 100m));
        decimal total = discounted + (discounted * (taxRatePercent / 100m));
        return Math.Round(total, 2);
    }

    // Shared invoice format for all visit types
    public virtual string GenerateInvoiceSummary()
    {
        return $"""
            --------------------------------------------------
            INVOICE  : {VisitId} ({VisitType})
            Date     : {VisitDate:yyyy-MM-dd}
            Patient  : {Patient} | Insured: {(Patient.HasInsurance ? "Yes" : "No")}
            Doctor   : {Doctor}
            Total    : Rs. {CalculateBill():N2}
            Status   : {GetPaymentStatus()}
            --------------------------------------------------
            """;
    }

    // IPayable implementation
    public void MarkAsPaid(string paymentMethod)
    {
        _isPaid = true;
        _paymentMethod = paymentMethod;
    }

    public string GetPaymentStatus() => _isPaid ? $"PAID ({_paymentMethod})" : "PENDING";

    // Task 1: Static Factory Methods (hide private constructors of subclasses)
    public static Visit CreateOutpatient(string visitId, Patient patient, Doctor doctor, decimal labFee = 0m)
        => OutpatientVisit.Create(visitId, patient, doctor, labFee);

    public static Visit CreateInpatient(string visitId, Patient patient, Doctor doctor, int daysAdmitted, decimal roomRatePerDay)
        => InpatientVisit.Create(visitId, patient, doctor, daysAdmitted, roomRatePerDay);

    public static Visit CreateEmergency(string visitId, Patient patient, Doctor doctor, decimal traumaSurcharge, bool usedAmbulance)
        => EmergencyVisit.Create(visitId, patient, doctor, traumaSurcharge, usedAmbulance);

    // IDisposable implementation
    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}

// ============================================================================
// Subclass 1: OutpatientVisit (private constructors + constructor chaining)
// ============================================================================
public sealed class OutpatientVisit : Visit
{
    public decimal LabFee { get; }
    public override string VisitType => "Outpatient";

    // Private constructor 1: full parameters -> chains to base(...)
    private OutpatientVisit(string visitId, Patient patient, Doctor doctor, DateTime visitDate, decimal labFee)
        : base(visitId, patient, doctor, visitDate)
    {
        LabFee = labFee;
    }

    // Private constructor 2: demonstrates `this(...)` constructor chaining
    private OutpatientVisit(string visitId, Patient patient, Doctor doctor, decimal labFee)
        : this(visitId, patient, doctor, DateTime.Today, labFee)
    {
    }

    internal static OutpatientVisit Create(string visitId, Patient patient, Doctor doctor, decimal labFee)
        => new(visitId, patient, doctor, labFee);

    public override decimal CalculateBill()
    {
        decimal subtotal = Doctor.ConsultationFee + LabFee;
        // Insurance covers 20% for outpatient visits
        return Patient.HasInsurance ? Math.Round(subtotal * 0.80m, 2) : subtotal;
    }
}

// ============================================================================
// Subclass 2: InpatientVisit
// ============================================================================
public sealed class InpatientVisit : Visit
{
    public int DaysAdmitted { get; }
    public decimal RoomRatePerDay { get; }
    public override string VisitType => "Inpatient";

    private InpatientVisit(string visitId, Patient patient, Doctor doctor, DateTime visitDate, int daysAdmitted, decimal roomRatePerDay)
        : base(visitId, patient, doctor, visitDate)
    {
        DaysAdmitted = daysAdmitted;
        RoomRatePerDay = roomRatePerDay;
    }

    private InpatientVisit(string visitId, Patient patient, Doctor doctor, int daysAdmitted, decimal roomRatePerDay)
        : this(visitId, patient, doctor, DateTime.Today, daysAdmitted, roomRatePerDay)
    {
    }

    internal static InpatientVisit Create(string visitId, Patient patient, Doctor doctor, int daysAdmitted, decimal roomRatePerDay)
        => new(visitId, patient, doctor, daysAdmitted, roomRatePerDay);

    public override decimal CalculateBill()
    {
        decimal roomCharges = DaysAdmitted * RoomRatePerDay;
        decimal nursingFee = DaysAdmitted * 500m;
        decimal subtotal = Doctor.ConsultationFee + roomCharges + nursingFee;
        // Insurance covers 50% for inpatient stays
        return Patient.HasInsurance ? Math.Round(subtotal * 0.50m, 2) : subtotal;
    }
}

// ============================================================================
// Subclass 3: EmergencyVisit
// ============================================================================
public sealed class EmergencyVisit : Visit
{
    public decimal TraumaSurcharge { get; }
    public bool UsedAmbulance { get; }
    public override string VisitType => "Emergency";

    private EmergencyVisit(string visitId, Patient patient, Doctor doctor, DateTime visitDate, decimal traumaSurcharge, bool usedAmbulance)
        : base(visitId, patient, doctor, visitDate)
    {
        TraumaSurcharge = traumaSurcharge;
        UsedAmbulance = usedAmbulance;
    }

    private EmergencyVisit(string visitId, Patient patient, Doctor doctor, decimal traumaSurcharge, bool usedAmbulance)
        : this(visitId, patient, doctor, DateTime.Today, traumaSurcharge, usedAmbulance)
    {
    }

    internal static EmergencyVisit Create(string visitId, Patient patient, Doctor doctor, decimal traumaSurcharge, bool usedAmbulance)
        => new(visitId, patient, doctor, traumaSurcharge, usedAmbulance);

    public override decimal CalculateBill()
    {
        decimal ambulanceFee = UsedAmbulance ? 2500m : 0m;
        decimal subtotal = Doctor.ConsultationFee + TraumaSurcharge + ambulanceFee;
        // Emergency priority fee of 10%
        decimal withPriority = subtotal * 1.10m;
        return Math.Round(withPriority, 2);
    }
}
