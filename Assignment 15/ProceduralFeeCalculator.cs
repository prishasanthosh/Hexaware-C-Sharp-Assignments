namespace FeeDiscountEngine;

// Task 5 (BEFORE): Procedural implementation using loops, if-else chains, and mutable accumulators
public sealed class ProceduralFeeCalculator
{
    public decimal CalculateSingleFee(StudentFeeInput student)
    {
        decimal fee = student.BaseFee;

        // 1. Early-bird discount: 5% off
        if (student.IsEarlyBird)
        {
            fee = fee - (fee * 0.05m);
        }

        // 2. Sibling discount: flat Rs. 2,000 off
        if (student.HasSibling)
        {
            fee = fee - 2000m;
            if (fee < 0m) fee = 0m;
        }

        // 3. Scholarship discount: 20% off
        if (student.HasScholarship)
        {
            fee = fee - (fee * 0.20m);
        }

        return Math.Round(fee, 2);
    }

    public List<StudentFeeResult> CalculateBatch(List<StudentFeeInput> students)
    {
        var results = new List<StudentFeeResult>();
        for (int i = 0; i < students.Count; i++)
        {
            StudentFeeInput s = students[i];
            decimal finalFee = CalculateSingleFee(s);
            decimal discount = s.BaseFee - finalFee;
            results.Add(new StudentFeeResult(s.StudentId, s.Name, s.ClassName, s.BaseFee, finalFee, discount));
        }
        return results;
    }
}
