namespace InsurancePremiumBands;

// Task 2a: Init-only class with required members
public class ApplicantClass
{
    public required string Name { get; init; }
    public required int Age { get; init; }
    public required bool IsSmoker { get; init; }
    public required double HeightMeters { get; init; }
    public required double WeightKg { get; init; }
    public required int PolicyTermYears { get; init; }

    // Task 3: Nullable value type for optional prior claims
    public int? PriorClaims { get; set; }

    // Computed property for BMI
    public double Bmi => Math.Round(WeightKg / (HeightMeters * HeightMeters), 2);
}

// Task 2b: Record version (gives value-based equality and a clean ToString() out of the box)
public record ApplicantRecord(
    string Name,
    int Age,
    bool IsSmoker,
    double HeightMeters,
    double WeightKg,
    int PolicyTermYears,
    int? PriorClaims = null
)
{
    public double Bmi => Math.Round(WeightKg / (HeightMeters * HeightMeters), 2);
}

// Task 5: Struct (value type) vs Class (reference type) copy demonstration
public struct QuoteStruct
{
    public decimal BasePremium;
}

public class QuoteClass
{
    public decimal BasePremium;
}
