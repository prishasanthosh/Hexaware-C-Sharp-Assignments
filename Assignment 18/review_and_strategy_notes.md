# AI Review Notes & Testing Strategy – Set 3: Defect Reproduction and TDD

## 1. AI-Proposed Edge Cases Review (Task 3)

| # | AI-Proposed Edge Case | Decision | Reason |
|---|---|---|---|
| 1 | Coupon and loyalty reward are equal (e.g., both Rs. 150) | **ACCEPT** | Confirms deterministic tie-breaking (`Coupon` wins when `>=`) without double-applying. |
| 2 | Negative `OrderAmount` or negative `CouponDiscount` | **ACCEPT** | Protects against malformed payloads and guarantees `ArgumentOutOfRangeException`. |
| 3 | Coupon exceeds 30% discount cap on an order | **ACCEPT** | Validates the new TDD cap rule (`Coupon (Capped)`). |
| 4 | Zero-value order (`OrderAmount = 0`) | **ACCEPT** | Ensures no division-by-zero or negative final total occurs. |
| 5 | Floating-point rounding test using `double` literals | **REJECT** | Financial calculations in C# must use `decimal`, not `double`; testing `double` adds noise. |
| 6 | Stress test calling `Calculate` 1,000,000 times inside a unit test | **REJECT** | Belongs in a BenchmarkDotNet performance suite, not a fast unit test run. |

---

## 2. Weak AI-Generated Test & Strengthening (Task 4)

**Weak AI Test (False Confidence):**
```csharp
// WEAK: Passes even if the defect is STILL PRESENT (e.g. FinalAmount = 750 instead of 800)!
Assert.That(result.FinalAmount, Is.LessThan(1000m));
```
*Why it gives false confidence:* Almost any bug that reduces the price—including double-discounting—still satisfies `FinalAmount < 1000m`.

**Strengthened Test:**
Asserts the **exact** `TotalDiscountApplied` (`200m`), **exact** `FinalAmount` (`800m`), **exact** `RuleApplied` (`"Coupon"`), and verifies via Moq that `ILoyaltyService.GetLoyaltyDiscount` was invoked `Times.Once`.

---

## 3. Manual vs. Automated Testing Strategy (Task 5)
- **Automated Unit Tests (NUnit + Moq):** Fast, repeatable, run on every commit/PR. Best for business rules like non-stacking discounts, caps, and guard clauses.
- **Manual Testing:** Best for exploratory testing, visual/UX checks on checkout screens, and validating ambiguous real-world support tickets before automating the repro case.
- **Where Integration Testing Fits:** Verifies the `DiscountCalculator` wired to a real database/loyalty API (e.g., EF Core + SQL Server) to catch serialization, schema, or HTTP errors that mocks hide.
- **Where Performance Testing Fits:** Run separately in CI/staging using tools like BenchmarkDotNet or k6 to validate throughput, p95 latency, and memory allocation under peak promo traffic.
