namespace FeeDiscountEngine;

public sealed record StudentFeeInput(
    string StudentId,
    string Name,
    string ClassName,
    decimal BaseFee,
    bool IsEarlyBird,
    bool HasSibling,
    bool HasScholarship
);

public sealed record StudentFeeResult(
    string StudentId,
    string Name,
    string ClassName,
    decimal BaseFee,
    decimal FinalFee,
    decimal TotalDiscount
);
