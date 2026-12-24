namespace HospitalBilling;

// Task 4: Interface representing payable behavior.
// Any billable entity (Visit, PharmacyOrder, LabTest, etc.) can implement IPayable
// without being forced into the Visit inheritance hierarchy.
public interface IPayable
{
    decimal AmountDue { get; }
    bool IsPaid { get; }
    void MarkAsPaid(string paymentMethod);
    string GetPaymentStatus();
}
