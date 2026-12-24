using Moq;
using NUnit.Framework;

namespace DiscountEngine.Tests;

[TestFixture]
public class DiscountCalculatorTests
{
    private Mock<ILoyaltyService> _loyaltyMock = null!;
    private DiscountCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        _loyaltyMock = new Mock<ILoyaltyService>();
        _calculator = new DiscountCalculator(_loyaltyMock.Object, maxDiscountCapRate: 0.30m);
    }

    // ========================================================================
    // Task 1: Defect Reproduction Test (failed against BuggyDiscountCalculator)
    // ========================================================================
    [Test]
    public void Calculate_WhenCouponAndLoyaltyBothApply_ShouldNotStackDiscounts()
    {
        // Arrange
        _loyaltyMock
            .Setup(s => s.GetLoyaltyDiscount("C-101", 1000m))
            .Returns(150m);

        var request = new OrderDiscountRequest("C-101", OrderAmount: 1000m, CouponDiscount: 100m, HasLoyaltyReward: true);

        // Act
        DiscountResult result = _calculator.Calculate(request);

        // Assert (NUnit 4.x Constraint Model)
        Assert.That(result.TotalDiscountApplied, Is.EqualTo(150m));
        Assert.That(result.FinalAmount, Is.EqualTo(850m));
        Assert.That(result.RuleApplied, Is.EqualTo("Loyalty"));
    }

    // ========================================================================
    // Task 2: TDD Red-Green-Refactor — Discount Cap Rule (30% max)
    // ========================================================================
    [TestCase(1000, 400, false, 300, 700, "Coupon (Capped)")]
    [TestCase(1000, 200, false, 200, 800, "Coupon")]
    [TestCase(500,  0,   false, 0,   500, "None")]
    public void Calculate_RespectsMaximumDiscountCap(
        decimal orderAmount,
        decimal coupon,
        bool hasLoyalty,
        decimal expectedDiscount,
        decimal expectedFinal,
        string expectedRule)
    {
        var request = new OrderDiscountRequest("C-202", orderAmount, coupon, hasLoyalty);

        DiscountResult result = _calculator.Calculate(request);

        Assert.That(result.TotalDiscountApplied, Is.EqualTo(expectedDiscount));
        Assert.That(result.FinalAmount, Is.EqualTo(expectedFinal));
        Assert.That(result.RuleApplied, Is.EqualTo(expectedRule));
    }

    // ========================================================================
    // Task 4: Strengthened version of a weak AI-generated test
    // ========================================================================
    // Weak AI version was: Assert.That(result.FinalAmount, Is.LessThan(1000m));
    // Strengthened version verifies exact discount, final amount, rule name, and mock call count.
    [Test]
    public void Calculate_WhenCouponExceedsLoyalty_AppliesOnlyCouponAndVerifiesLoyaltyCall()
    {
        _loyaltyMock
            .Setup(s => s.GetLoyaltyDiscount("C-303", 1000m))
            .Returns(100m);

        var request = new OrderDiscountRequest("C-303", 1000m, CouponDiscount: 200m, HasLoyaltyReward: true);

        DiscountResult result = _calculator.Calculate(request);

        Assert.Multiple(() =>
        {
            Assert.That(result.TotalDiscountApplied, Is.EqualTo(200m));
            Assert.That(result.FinalAmount, Is.EqualTo(800m));
            Assert.That(result.RuleApplied, Is.EqualTo("Coupon"));
        });
        _loyaltyMock.Verify(s => s.GetLoyaltyDiscount("C-303", 1000m), Times.Once);
    }

    // TestCaseSource example for negative input guard validation
    private static IEnumerable<TestCaseData> InvalidInputs()
    {
        yield return new TestCaseData(-100m, 0m).SetName("NegativeOrderAmount_Throws");
        yield return new TestCaseData(100m, -10m).SetName("NegativeCoupon_Throws");
    }

    [TestCaseSource(nameof(InvalidInputs))]
    public void Calculate_NegativeInputs_ThrowsArgumentOutOfRangeException(decimal orderAmount, decimal coupon)
    {
        var request = new OrderDiscountRequest("C-404", orderAmount, coupon, false);

        Assert.That(() => _calculator.Calculate(request), Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
