# Day 22 – Part 1: Set 3 – Retail Technology Team
**Topic:** Introduction to Generative AI · Governance, Suitability & Verification

## 1. Activity Classification Table (Task 1)

| # | Activity | Suitability | Justification |
|---|---|---|---|
| 1 | Generating SQL for a report | **Suitable (with review)** | GenAI excels at boilerplate SQL joins, grouping, and window functions; requires schema validation and execution-plan checks before running on production. |
| 2 | Writing a promotional email draft | **Suitable (with review)** | Fast first-draft ideation for tone, subject lines, and structure; human must verify offers, dates, and brand compliance. |
| 3 | Setting product prices automatically with no review | **Unsuitable** | High financial and legal risk—hallucinations or missing cost/margin constraints can cause severe revenue loss or mispricing disputes. |
| 4 | Explaining a stack trace | **Suitable (with review)** | Strong at parsing error chains and pointing to likely root causes, though the actual fix must be verified against local code. |
| 5 | Summarising customer feedback with names included in the prompt | **Unsuitable (as stated)** | **Privacy/PII risk:** Sending customer names or personal data to an external LLM violates data-minimization and privacy policies. Safe only after PII redaction/anonymization. |
| 6 | Producing a first draft of API documentation | **Suitable (with review)** | Great at turning OpenAPI specs/signatures into clear endpoint descriptions, request/response examples, and error tables. |
| 7 | Generating a regex | **Suitable (with review)** | Saves time writing tricky patterns; must be tested against valid, invalid, and edge-case inputs to prevent false positives or ReDoS. |
| 8 | Confirming a library version from memory | **Unsuitable** | LLMs have training-cutoff limits and frequently hallucinate package versions, patch numbers, or CVEs; always verify via NuGet/npm/official docs. |

---

## 2. Three Suitable Cases: Prompts & Verification Checklists (Task 2)

### A. Generating SQL for a Report
* **Prompt:**
  > "Using SQL Server 2025, write a read-only query joining `Orders(OrderId, CustomerId, OrderDate, TotalAmount)` and `OrderItems(ItemId, OrderId, Category, LineTotal)`. Return monthly revenue and order count per `Category` for Q4 2026, ordered by revenue descending. Use parameterized date bounds `@StartDate` and `@EndDate`."
* **What to Check in the Answer:**
  * Confirm table/column names match the actual schema.
  * Ensure no `SELECT *`, unintended cartesian joins, or `COUNT(*)` inflation from one-to-many joins (use `COUNT(DISTINCT o.OrderId)`).
  * Verify date boundaries (`>= @StartDate AND < @EndDate`) and run `EXPLAIN`/execution plan on staging.

### B. Explaining a Stack Trace
* **Prompt:**
  > "Explain the root cause of this .NET 10 `NullReferenceException` stack trace and suggest two concrete debugging steps. Do not rewrite unrelated code. [Paste redacted stack trace]"
* **What to Check in the Answer:**
  * Confirm the referenced line number and method match the current commit.
  * Verify that no secrets, tokens, or customer data were included in the pasted trace.
  * Reproduce the fix with a unit test rather than blindly applying a guessed null-check.

### C. Generating a Regex
* **Prompt:**
  > "Write a C#/.NET regex to validate an Indian 6-digit retail PIN code (digits only, first digit 1–9, optional single space after the 3rd digit). Include 5 valid and 5 invalid test strings and avoid catastrophic backtracking."
* **What to Check in the Answer:**
  * Run all 10 test strings plus edge cases (leading/trailing spaces, newlines, Unicode digits) using `RegexOptions.NonBacktracking` or a timeout.
  * Confirm anchors (`^` and `$` or `\A` and `\z`) are present so partial matches don't pass.

---

## 3. Three Unsuitable Cases & Their Failure Modes (Task 3)

| Unsuitable Case | Primary Failure Mode | Explanation |
|---|---|---|
| **Confirming a library version from memory** | **Outdated information** | Model weights are frozen at a training cutoff. It cannot know whether a package released a security patch yesterday or deprecated an API in a newer minor version. |
| **Setting product prices automatically with no review** | **Incomplete context** | Pricing depends on live ERP inventory, competitor prices, supplier contracts, tax rules, and minimum-margin guardrails that the prompt lacks. |
| **Summarising customer feedback with names included in the prompt** | **Incomplete context / Policy violation & Incorrect reasoning** | Beyond exposing PII to third-party servers, models can misattribute a complaint to the wrong named customer when summarizing long threads. |

---

## 4. Why AI Output Is an Aid, Not a Source of Truth (Task 4)
Generative AI predicts **statistically plausible tokens**, not verified facts. It does not query your live database, check your legal policies, or execute code before answering. As a result, outputs can sound authoritative while still being subtly wrong (hallucinations, outdated versions, or missed edge cases). Treating AI as a **co-pilot/drafting aid** keeps humans accountable for accuracy, privacy, security, and business judgment—verified through tests, authoritative docs, and peer review.
