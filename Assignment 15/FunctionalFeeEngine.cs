namespace FeeDiscountEngine;

// Task 1, 2, 4 & 5 (AFTER): Refactored into delegates, lambdas, expression-bodied members, and LINQ
public static class DiscountRules
{
    // Task 1: Discount rules built as Func<decimal, decimal> delegates
    public static Func<decimal, decimal> EarlyBird(decimal rate = 0.05m) =>
        fee => fee * (1m - rate);

    public static Func<decimal, decimal> Sibling(decimal flatAmount = 2000m) =>
        fee => Math.Max(0m, fee - flatAmount);

    public static Func<decimal, decimal> Scholarship(decimal rate = 0.20m) =>
        fee => fee * (1m - rate);

    // Task 2: Expression-bodied member + lambda parameters with default value & modifier (in)
    public static decimal ApplyPipeline(
        in decimal baseFee,
        IEnumerable<Func<decimal, decimal>> rules) =>
        Math.Round(rules.Aggregate(baseFee, (current, rule) => rule(current)), 2);

    // Task 2: Lambda with default parameter value (C# 12+ / C# 14)
    public static readonly Func<decimal, decimal, decimal> CustomPercentageDiscount =
        (decimal fee, decimal percent = 10m) => Math.Round(fee * (1m - (percent / 100m)), 2);
}

public sealed class FunctionalFeeEngine
{
    // Event raised whenever a fee calculation completes (demonstrating events/Action)
    public event Action<StudentFeeResult>? FeeCalculated;

    // Expression-bodied helper returning the ordered delegate pipeline for a student
    public IEnumerable<Func<decimal, decimal>> BuildRules(StudentFeeInput s) =>
        new (bool Applies, Func<decimal, decimal> Rule)[]
        {
            (s.IsEarlyBird,    DiscountRules.EarlyBird()),
            (s.HasSibling,     DiscountRules.Sibling()),
            (s.HasScholarship, DiscountRules.Scholarship())
        }
        .Where(item => item.Applies)
        .Select(item => item.Rule);

    public StudentFeeResult CalculateSingle(StudentFeeInput s)
    {
        decimal finalFee = DiscountRules.ApplyPipeline(s.BaseFee, BuildRules(s));
        var result = new StudentFeeResult(s.StudentId, s.Name, s.ClassName, s.BaseFee, finalFee, s.BaseFee - finalFee);
        FeeCalculated?.Invoke(result);
        return result;
    }

    public List<StudentFeeResult> CalculateBatch(IEnumerable<StudentFeeInput> students) =>
        students.Select(CalculateSingle).ToList();
}
