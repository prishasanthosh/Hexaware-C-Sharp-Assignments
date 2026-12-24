# Design Notes – Set 3: Attendance Records and Reports

## 1. Choices of `record`, `struct`, and `class`

| Type | Used For | Why It Fits |
|---|---|---|
| **`record`** (`AttendanceRecord`) | Immutable attendance log entries | Gives value-based equality (`rec1 == rec2` is `True` even for distinct references), clean `ToString()`, and non-destructive `with` copies (`rec1 with { ... }`). |
| **`readonly struct`** (`Duration`) | Small, single-value unit (minutes) | Value type stored inline with zero heap allocation; `readonly` guarantees immutability and prevents defensive copies. Implements `IEquatable<Duration>` to avoid boxing on comparisons. |
| **`sealed partial class`** (`AttendanceReport`) | Report container combining generated data + hand-written behaviour | Reference type suited for larger aggregate objects; `partial` cleanly separates generated properties (`AttendanceReport.Generated.cs`) from business logic (`AttendanceReport.Behavior.cs`); `sealed` signals it is not designed for inheritance. |

## 2. Covariance & Contravariance (Task 5)
- **Covariance (`IEnumerable<out T>`)**: Because `T` only appears in **output** positions (reading items out), an `IEnumerable<Trainee>` can be safely assigned to `IEnumerable<Person>`. Every `Trainee` *is* a `Person`.
- **Contravariance (`Action<in T>`)**: Because `T` only appears in **input** positions (accepting an argument), an `Action<Person>` can be safely assigned to `Action<Trainee>`. A delegate that knows how to handle any `Person` can safely handle a more specific `Trainee`.
- **What is NOT allowed:** Mutable interfaces like `List<T>` are invariant—you cannot assign `List<Trainee>` to `List<Person>` because otherwise code could insert a non-`Trainee` `Person` into the list and break type safety.

## 3. Guard Clauses, Custom Exceptions & `ILogger` (Task 4)
- Guard clauses fail fast on invalid data (`null`/whitespace strings, negative duration, `attendedMinutes > scheduledMinutes`).
- `AttendanceGuard.ValidateAndCreate` catches low-level `ArgumentException` / `ArgumentOutOfRangeException` errors and wraps them inside `InvalidAttendanceDataException` via `innerException`, preserving the root cause for diagnostics while giving callers a domain-specific exception type.
- `ILogger.LogError` records the trainee ID, high-level message, and inner exception message cleanly without crashing the whole batch.
