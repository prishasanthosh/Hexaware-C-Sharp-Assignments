namespace DiscountEngine;

public interface ILoyaltyService
{
    decimal GetLoyaltyDiscount(string customerId, decimal orderAmount);
}

public sealed record OrderDiscountRequest(
    string CustomerId,
    decimal OrderAmount,
    decimal CouponDiscount,
    bool HasLoyaltyReward
);

public sealed record DiscountResult(
    decimal OriginalAmount,
    decimal TotalDiscountApplied,
    decimal FinalAmount,
    string RuleApplied
);

// BEFORE (Defect): Applies coupon and loyalty discounts independently without preventing double-discounting
public sealed class BuggyDiscountCalculator(ILoyaltyService loyaltyService)
{
    public DiscountResult Calculate(OrderDiscountRequest request)
    {
        decimal loyaltyDiscount = request.HasLoyaltyReward
            ? loyaltyService.GetLoyaltyDiscount(request.CustomerId, request.OrderAmount)
            : 0m;

        // DEFECT: Sums both discounts blindly, allowing double-discounting!
        decimal totalDiscount = request.CouponDiscount + loyaltyDiscount;
        decimal finalAmount = Math.Max(0m, request.OrderAmount - totalDiscount);

        return new DiscountResult(request.OrderAmount, totalDiscount, finalAmount, "Combined (Buggy)");
    }
}

// AFTER (Fixed + TDD Discount Cap rule):
// Rule 1: Coupon and loyalty reward are mutually exclusive — apply whichever is higher (never stack).
// Rule 2 (TDD): Cap total discount at 30% of OrderAmount (maxDiscountCapRate = 0.30m).
public sealed class DiscountCalculator(ILoyaltyService loyaltyService, decimal maxDiscountCapRate = 0.30m)
{
    public DiscountResult Calculate(OrderDiscountRequest request)
    {
        if (request.OrderAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(request.OrderAmount), "Order amount cannot be negative.");
        if (request.CouponDiscount < 0m)
            throw new ArgumentOutOfRangeException(nameof(request.CouponDiscount), "Coupon discount cannot be negative.");

        decimal loyaltyDiscount = request.HasLoyaltyReward
            ? loyaltyService.GetLoyaltyDiscount(request.CustomerId, request.OrderAmount)
            : 0m;

        decimal bestDiscount;
        string ruleApplied;

        if (request.CouponDiscount >= loyaltyDiscount && request.CouponDiscount > 0m)
        {
            bestDiscount = request.CouponDiscount;
            ruleApplied = "Coupon";
        }
        else if (loyaltyDiscount > 0m)
        {
            bestDiscount = loyaltyDiscount;
            ruleApplied = "Loyalty";
        }
        else
        {
            bestDiscount = 0m;
            ruleApplied = "None";
        }

        // TDD Rule 2: Enforce maximum discount cap
        decimal capAmount = Math.Round(request.OrderAmount * maxDiscountCapRate, 2);
        if (bestDiscount > capAmount)
        {
            bestDiscount = capAmount;
            ruleApplied += " (Capped)";
        }

        decimal finalAmount = Math.Round(request.OrderAmount - bestDiscount, 2);
        return new DiscountResult(request.OrderAmount, bestDiscount, finalAmount, ruleApplied);
    }
}
