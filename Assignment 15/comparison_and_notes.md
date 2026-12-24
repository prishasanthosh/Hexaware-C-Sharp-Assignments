# Before/After Comparison & LINQ Notes – Set 3: Fee and Discount Engine

## 1. Before (Procedural) vs. After (Delegates, Lambdas & LINQ)

| Aspect | Before (`ProceduralFeeCalculator`) | After (`FunctionalFeeEngine` + `DiscountRules`) |
|---|---|---|
| **Rule definition** | Hard-coded `if` blocks mutating a local `fee` variable | Composable `Func<decimal, decimal>` delegates chained with `Aggregate` |
| **Extensibility** | Adding a new discount requires editing `CalculateSingleFee` | Add a new rule function and plug it into the pipeline |
| **Batch processing** | `for` loop with manual `List.Add(...)` | Declarative `students.Select(CalculateSingle).ToList()` |
| **Observability** | No notification hook | `FeeCalculated` event (`Action<StudentFeeResult>`) fires per student |
| **Behaviour parity** | Identical results across all 8 students (`All outputs identical? True`) | Identical results |

---

## 2. Why Order of Application Matters (Task 1)
When combining percentage discounts (`EarlyBird` 5%, `Scholarship` 20%) with a flat discount (`Sibling` Rs. 2,000) on a **Rs. 50,000** base fee:
- `EarlyBird -> Sibling -> Scholarship`: `50,000 -> 47,500 -> 45,500 -> 36,400`
- `Scholarship -> EarlyBird -> Sibling`: `50,000 -> 40,000 -> 38,000 -> 36,000`

Because a flat subtraction happens *before* vs. *after* percentage scaling, changing the order changes the final fee by **Rs. 400.00**.

---

## 3. `IEnumerable<T>` vs. `IQueryable<T>` & Calling `ToList()` Too Early (Task 3)
| Feature | `IEnumerable<T>` | `IQueryable<T>` |
|---|---|---|
| **Where filtering runs** | In-memory (LINQ to Objects) | Translated to provider query (e.g., SQL via EF Core) |
| **Delegates vs Expressions** | Uses compiled `Func<...>` delegates | Uses `Expression<Func<...>>` expression trees |
| **Best for** | In-memory collections | Remote data sources (databases, APIs) |

**Pitfall of calling `ToList()` too early:**
```csharp
// BAD: Fetches EVERY row from the database into memory before filtering!
var results = dbContext.Students.ToList().Where(s => s.TotalDiscount > 5000);

// GOOD: Keeps query as IQueryable so the database runs WHERE TotalDiscount > 5000
var results = dbContext.Students.Where(s => s.TotalDiscount > 5000).ToList();
```
Calling `ToList()` prematurely defeats deferred execution, wastes RAM and network bandwidth, and turns fast indexed SQL filtering into slow in-memory scanning.
