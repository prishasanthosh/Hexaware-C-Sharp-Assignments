using HospitalBilling;

Console.WriteLine("=== Set 3: Hospital Billing Model (OOP in C#) ===");
Console.WriteLine();

// Composition objects: Patients and Doctors
var p1 = new Patient("P-101", "Aarav Sharma", hasInsurance: true);
var p2 = new Patient("P-102", "Priya Nair",   hasInsurance: false);
var p3 = new Patient("P-103", "Rohan Verma",  hasInsurance: true);

var drCardio = new Doctor("D-201", "Meera Iyer",   "Cardiology", 1200m);
var drGen    = new Doctor("D-202", "Vikram Desai", "General Medicine", 600m);
var drEmerg  = new Doctor("D-203", "Ananya Rao",   "Emergency Medicine", 1500m);

// Task 1: Create visits via the static factory (private constructors cannot be called directly)
// Notice the static constructor message prints ONCE right before the first Visit is created.
Visit opVisit = Visit.CreateOutpatient("V-1001", p1, drGen, labFee: 450m);
Visit ipVisit = Visit.CreateInpatient("V-1002", p2, drCardio, daysAdmitted: 3, roomRatePerDay: 3000m);
Visit emVisit = Visit.CreateEmergency("V-1003", p3, drEmerg, traumaSurcharge: 4000m, usedAmbulance: true);

// Mark two visits as paid via IPayable
opVisit.MarkAsPaid("UPI");
emVisit.MarkAsPaid("Insurance Card");

Console.WriteLine();
Console.WriteLine($"Total visits created (via static counter): {Visit.TotalVisitsCreated}");
Console.WriteLine();

// Task 5: Polymorphic loop over Visit references (common invoice format, different billing rules)
List<Visit> visits = [opVisit, ipVisit, emVisit];
decimal grandTotal = 0m;

Console.WriteLine("--- Task 5: Polymorphic Billing Summary ---");
foreach (Visit v in visits)
{
    Console.WriteLine(v.GenerateInvoiceSummary());
    grandTotal += v.CalculateBill();
}

Console.WriteLine($"GRAND TOTAL ACROSS ALL VISITS: Rs. {grandTotal:N2}");
Console.WriteLine();

// Task 2: Method overloading demo (discount + tax variant)
Console.WriteLine("--- Task 2: Overloaded CalculateBill(discount%, tax%) ---");
decimal baseOp = opVisit.CalculateBill();
decimal discountedTaxedOp = opVisit.CalculateBill(discountPercent: 10m, taxRatePercent: 5m);
Console.WriteLine($"Outpatient Base Bill                  : Rs. {baseOp:N2}");
Console.WriteLine($"Outpatient (10% discount, 5% GST)     : Rs. {discountedTaxedOp:N2}");

// Clean up disposable objects
foreach (var v in visits)
{
    v.Dispose();
}
