# Type System Explanation – Set 3: Insurance Premium Bands

## 1. Value Types vs. Reference Types (Task 5)
In .NET / C#, every type falls into one of two categories:

| Aspect | Value Type (`struct`, `int`, `double`, `bool`) | Reference Type (`class`, `record`, `string`, arrays) |
|---|---|---|
| **Storage** | Stores the actual data directly (typically on the stack, or inline inside a containing object). | Stores a reference (pointer) to an object allocated on the managed heap. |
| **Assignment (`b = a`)** | Copies the **data itself**. Changing `b` does not affect `a`. | Copies the **reference**. Both variables point to the same object, so changing `b.Prop` also changes `a.Prop`. |
| **Nullability** | Non-nullable by default; use `Nullable<T>` (e.g., `int?`) to allow `null`. | Nullable when nullable annotations are enabled (`string?`). |

In `Program.cs`:
- Copying `QuoteStruct s2 = s1` creates two separate values, so `s1.BasePremium` stays `10000` when `s2.BasePremium` changes to `15000`.
- Copying `QuoteClass c2 = c1` copies the reference, so changing `c2.BasePremium` to `15000` mutates the same object seen by `c1.BasePremium`.

## 2. `class` vs. `record` Output (Task 2)
- `ApplicantClass.ToString()` prints only the fully qualified type name (`InsurancePremiumBands.ApplicantClass`) unless you override `ToString()`.
- `ApplicantRecord.ToString()` automatically generates a readable summary showing every property name and value (`ApplicantRecord { Name = Aarav Sharma, ... }`), and records also provide value-based equality out of the box.

## 3. Nullable Value Types & Operators (Task 3)
- `int? PriorClaims` lets optional claim history be `null` (not provided) instead of forcing a magic number like `-1`.
- `applicant.PriorClaims ??= 0;` assigns `0` only if `PriorClaims` is currently `null`.
- `applicant.PriorClaims ?? 0;` safely reads the value with a fallback of `0`.

## 4. Boxing Note
Boxing happens when a value type (like `int` or `QuoteStruct`) is converted to `object` or an interface—allocating a wrapper on the heap. Using generics (`List<ApplicantClass>`), strongly typed interpolation (`$"{applicant.Age}"`), and avoiding `object` collections keeps hot loops free of unnecessary boxing.
