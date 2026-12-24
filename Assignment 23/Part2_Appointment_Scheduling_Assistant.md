# Day 23 – Part 2: Set 3 – Appointment Scheduling Assistant
**Topic:** Context Engineering and MCP (Model Context Protocol) Introduction

## 1. Context Checklist (Task 1)

| Context Category | Required Details | Why It Matters |
|---|---|---|
| **Doctor Schedules** | Real-time open slots, clinic location, department, shift timings, and leave/blockouts. | Prevents double-booking or proposing unavailable times. |
| **Patient Preferences** | Preferred day/time window, doctor gender/language preference, in-person vs. telehealth. | Improves acceptance rate and reduces back-and-forth turns. |
| **Emergency Slot Rules** | Reserved buffer slots for urgent/triage cases, override permissions, and escalation contact. | Ensures routine bookings never consume protected emergency capacity. |
| **Expected Answer Format** | Structured list (max 3 proposed slots) with Date, Time (IST), Doctor, Location, and Booking Ref placeholder. | Keeps responses predictable, readable, and easy for UI/patients to confirm. |

---

## 2. MCP Flow Diagram for One Scheduling Request (Task 2)

```text
[User: "Book a cardiology follow-up next Tuesday morning"]
                         |
                         v
+--------------------------------------------------------+
| AI Agent / Host App                                    |
| Orchestrates intent, applies emergency & format rules  |
+------------------------+-------------------------------+
                         |
                         v
+--------------------------------------------------------+
| MCP Client (inside Host App)                           |
| Discovers available MCP tools & resources, sends JSON- |
| RPC request over stdio / HTTP SSE                      |
+------------------------+-------------------------------+
                         |  Tool Call: find_available_slots(
                         |    dept="Cardiology",
                         |    date="2026-12-29",
                         |    window="09:00-12:00")
                         v
+--------------------------------------------------------+
| MCP Server (Hospital Scheduling Integration)           |
| Reads clinic DB/calendar, enforces emergency buffers   |
+------------------------+-------------------------------+
                         |  Tool Result: [
                         |    { slotId: "S-402", time: "09:30", dr: "Dr. Nair" },
                         |    { slotId: "S-405", time: "10:15", dr: "Dr. Nair" }
                         |  ]
                         v
+--------------------------------------------------------+
| Agent formats top 2–3 options per Expected Answer      |
| Format and asks patient to confirm before booking      |
+--------------------------------------------------------+
```

---

## 3. MCP Tool vs. MCP Resource (Task 3)
* **MCP Tool (`find_available_slots`, `book_appointment`):** An **action/operation** the agent actively invokes with parameters to query live state or make a change (like searching open slots or reserving a slot). Tools are model-controlled and may have side effects.
* **MCP Resource (`hospital://policies/emergency-rules`, `hospital://doctors/directory`):** **Read-only contextual data** (documents, policies, schedules, reference files) attached to the model's context. Resources do not mutate state—they give the agent the background rules needed to decide *which* tool call to make and *how* to answer.

---

## 4. How Context Quality Affects a Rescheduling Request (Task 4)
If context is **stale, incomplete, or ambiguous** (e.g., missing the patient's existing `appointmentId`, omitting a doctor's newly added surgery blockout, or lacking the hospital's 24-hour cancellation fee policy), the assistant can:
* Propose a slot that is already taken (causing booking failures).
* Cancel the wrong appointment or accidentally consume a protected emergency slot.
* Fail to warn the patient about a rescheduling fee or required fasting/prep instructions.

High-quality, fresh, structured context ensures accurate conflict detection, policy compliance, and fewer patient escalations.
