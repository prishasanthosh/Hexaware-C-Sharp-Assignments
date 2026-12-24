namespace InsurancePremiumBands;

public static class PremiumClassifier
{
    // Task 1: Classify BMI using a switch expression with relational patterns
    public static string ClassifyBmi(double bmi) => bmi switch
    {
        < 18.5 => "Underweight",
        >= 18.5 and < 25.0 => "Normal",
        >= 25.0 and < 30.0 => "Overweight",
        >= 30.0 => "Obese",
        _ => "Unknown"
    };

    // Task 1: Classify premium band using a switch expression with property and relational patterns
    public static string GetPremiumBand(ApplicantClass applicant) => applicant switch
    {
        { Age: < 30, IsSmoker: false, Bmi: >= 18.5 and < 25.0, PriorClaims: null or 0 }
            => "Band A (Preferred Plus)",
        { Age: <= 45, IsSmoker: false, Bmi: < 30.0, PriorClaims: <= 1 }
            => "Band B (Standard)",
        { IsSmoker: true, Age: >= 50 } or { Bmi: >= 30.0, PriorClaims: >= 2 }
            => "Band D (High Risk)",
        { PolicyTermYears: >= 20, Age: > 45 } or { IsSmoker: true }
            => "Band C (Rated)",
        _ => "Band B (Standard)"
    };
}
