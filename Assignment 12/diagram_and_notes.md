# Class Diagram & Design Notes – Set 3: Hospital Billing Model

## 1. Mermaid Class Diagram

```mermaid
classDiagram
    class IPayable {
        <<interface>>
        +decimal AmountDue
        +bool IsPaid
        +MarkAsPaid(paymentMethod)
        +GetPaymentStatus() string
    }

    class IDisposable {
        <<interface>>
        +Dispose()
    }

    class Visit {
        <<abstract>>
        -static int _totalVisitsCreated
        +string VisitId
        +DateTime VisitDate
        +Patient Patient
        +Doctor Doctor
        +abstract string VisitType
        +abstract CalculateBill() decimal
        +CalculateBill(discount, tax) decimal
        +GenerateInvoiceSummary() string
        +static CreateOutpatient(...) Visit
        +static CreateInpatient(...) Visit
        +static CreateEmergency(...) Visit
    }

    class OutpatientVisit {
        +decimal LabFee
        -OutpatientVisit(...)
        +CalculateBill() decimal
    }

    class InpatientVisit {
        +int DaysAdmitted
        +decimal RoomRatePerDay
        -InpatientVisit(...)
        +CalculateBill() decimal
    }

    class EmergencyVisit {
        +decimal TraumaSurcharge
        +bool UsedAmbulance
        -EmergencyVisit(...)
        +CalculateBill() decimal
    }

    class Patient {
        +string PatientId
        +string FullName
        +bool HasInsurance
    }

    class Doctor {
        +string DoctorId
        +string FullName
        +string Specialty
        +decimal ConsultationFee
    }

    IPayable <|.. Visit : implements
    IDisposable <|.. Visit : implements
    Visit <|-- OutpatientVisit : inherits
    Visit <|-- InpatientVisit : inherits
    Visit <|-- EmergencyVisit : inherits
    Visit *-- Patient : composition
    Visit *-- Doctor : composition
```

## 2. Why Abstract Class for `Visit` and Interface for `IPayable`? (Task 4)
- **Abstract Class (`Visit`)** is used for shared state (`VisitId`, `Patient`, `Doctor`), constructor logic, the static visit counter, and the common `GenerateInvoiceSummary()` template. All three visit types share an **is-a** relationship with `Visit`.
- **Interface (`IPayable`)** defines a **can-do** capability (`AmountDue`, `IsPaid`, `MarkAsPaid`). Other unrelated hospital items (like `PharmacyReceipt` or `AmbulanceInvoice`) can implement `IPayable` without being forced to inherit from `Visit`.

## 3. Static vs. Instance Constructors & Chaining (Task 3)
- `static Visit()` runs **once** automatically before the first `Visit` is referenced or created, initializing `_totalVisitsCreated`.
- Subclass private constructors chain via `: this(...)` to supply default `DateTime.Today`, and then chain to `: base(...)` to initialize the common `Visit` properties.

## 4. Example of Wrong Inheritance (Task 5)
A classic mistake would be making `Doctor` inherit from `Patient` (or making `Visit` inherit from `Doctor` just to reuse `ConsultationFee`). A visit **is not** a doctor—it *has* a doctor and a patient. Using **composition** avoids tight coupling, prevents invalid substitution, and lets a single `Doctor` or `Patient` be associated with many visits cleanly.
