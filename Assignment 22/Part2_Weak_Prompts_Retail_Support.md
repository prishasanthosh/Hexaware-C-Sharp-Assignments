# Day 22 – Part 2: Set 3 – Weak Prompts – Retail Support
**Topic:** Prompt Engineering Foundations · Constraints, Context, Few-Shot & Iterative Refinement

## 1. Before / After Prompt Table (Tasks 1–3)

| Task | Weak Prompt (Before) | Rewritten Prompt (After) | Why It Improves Quality |
|---|---|---|---|
| **1. Product Description** | `Describe this product` | "Write a **50-word** product description for a **stainless-steel insulated water bottle (750 ml)**. Audience: **urban commuters**. Tone: **warm, concise, benefit-focused**. **Do not claim** it is 'indestructible', 'medical-grade', or 'cures dehydration'. End with a short 5-word call to action." | Locks length, audience, tone, and legal/prohibited claims—producing repeatable, compliant copy. |
| **2. Delayed-Delivery Complaint** | `Answer this customer` | "You are a retail support agent replying to a delayed-delivery complaint. **Policy context:** orders delayed >3 days qualify for a ₹250 goodwill voucher; do not promise exact courier arrival times. **Expected structure:** (1) Empathetic apology, (2) Brief order status placeholder `[Order # / New ETA]`, (3) ₹250 voucher offer with code `[VOUCHER]`, (4) Clear next step. Keep under 120 words, polite tone." | Grounds the reply in store policy, prevents unauthorized promises, and enforces a consistent support structure. |
| **3. Coupon-Validation Test Cases** | `Give me test cases` | "Generate test cases for `ValidateCoupon(string code, decimal cartTotal, DateOnly today)`. **Rules:** code must be 6–10 uppercase alphanumeric chars; minimum `cartTotal` is ₹500; valid only between `2026-12-01` and `2026-12-31`; expired or duplicate codes are rejected. **Output format:** Markdown table with columns `ID | Input (code, cartTotal, today) | Expected Result | Edge Case Category`. Include 8 cases covering boundary and negative paths." | Supplies exact business rules and locks the output into a ready-to-use QA table covering boundaries and negative paths. |

---

## 2. Few-Shot Prompt for Feedback Classification (Task 4)

```text
Classify each customer feedback message as exactly one of: Positive, Neutral, or Negative.
Return only the label and a 5-word reason.

Example 1:
Feedback: "Delivery arrived a day early and the fabric feels great!"
Classification: Positive — Early delivery and great quality.

Example 2:
Feedback: "The shirt fits fine, though the color looks slightly darker than the photo."
Classification: Neutral — Acceptable fit, minor color mismatch.

Now classify:
Feedback: "I was charged twice at checkout and support still hasn't replied after 4 days."
Classification:
```
*Why it works:* Showing two formatted input/output examples anchors both the **label vocabulary** (`Positive` / `Neutral` / `Negative`) and the **exact output format** without verbose instructions.

---

## 3. Iterative Refinement in Three Steps (Task 5)
*Target prompt:* Delayed-delivery customer response.

| Step | Prompt Version | Change Made & Justification |
|---|---|---|
| **v1 (Baseline)** | "Write an apology email for a delayed order." | Minimal baseline; produces generic, overly long prose with risky promises like "it will arrive tomorrow." |
| **v2 (+ Policy & Structure)** | "Write a polite apology email for an order delayed by >3 days. Mention our policy: offer a ₹250 goodwill voucher. Include apology, status placeholder, voucher offer, and next step." | **Added policy context and structure.** Prevents agents from inventing compensation or missing required recovery steps. |
| **v3 (+ Guardrails & Length)** | "Same as v2, plus: **Do not promise an exact delivery date** (use `[Courier ETA]`). **Keep under 120 words.** Do not include customer's full address or phone number." | **Added negative constraints, length limit, and PII safety.** Eliminates hallucinated courier ETAs, improves readability on mobile, and reduces privacy exposure. |
