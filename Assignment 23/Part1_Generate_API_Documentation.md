# Day 23 – Part 1: Set 3 – Generate API Documentation
**Topic:** Agentic SDLC Foundations

## 1. Agentic SDLC Flow Diagram (Tasks 1 & 3)

```text
+-----------------------+
|  Git Push / PR Merge  |  (Trigger on main/release branch)
+-----------+-----------+
            |
            v
+-----------------------+
| 1. Detect API Change  |  Agent diffs OpenAPI/Swagger spec & controller signatures
+-----------+-----------+
            |
            v
+-----------------------+
| 2. Draft Doc Updates  |  Agent queries repo, API definition & existing doc style
+-----------+-----------+
            |
            v
+-----------------------+
| 3. Automated Checks   |  Lint OpenAPI, run secret/PII scanner, check broken links
+-----------+-----------+
            |
            v
+-----------------------+
| 4. Raise Review PR    |  Agent opens a Pull Request against the docs system/repo
+-----------+-----------+
            |
            v
+-----------------------+       Rejected / Issues Found
| [HUMAN APPROVAL GATE] +---------------------------------> +-----------------------+
| Platform Eng Review   |                                   |    Rollback Path      |
+-----------+-----------+                                   | Revert docs PR /      |
            | Approved                                      | restore previous tag  |
            v                                               +-----------------------+
+-----------------------+
| 5. Publish Docs Live  |  CI deploys versioned API docs (e.g., Redoc / Docusaurus)
+-----------------------+
```

---

## 2. Tools and Data Sources Used (Task 2)
* **Source Repository (Git/GitHub):** Pulls commit diffs, controller/endpoint attributes, DTOs, and XML/doc comments.
* **API Definition (OpenAPI 3.1 / Swagger JSON):** Provides the authoritative contract—routes, HTTP methods, query/body schemas, status codes, and auth requirements.
* **Documentation System (Docs-as-Code Repo / Confluence / ReadMe):** Supplies existing documentation templates, tone guidelines, and navigation structure; receives the draft PR.
* **Static Checks / CI Tools:** OpenAPI linter (Spectral), secret/internal-endpoint scanner, and markdown link checker.

---

## 3. Risks and Controls Table (Task 4)

| Risk | Impact | Control |
|---|---|---|
| **Incorrect description** | Developers call endpoints incorrectly, causing bugs or broken integrations. | Ground the agent strictly in the OpenAPI schema diff; require automated schema validation + mandatory human engineer approval on the PR before publishing. |
| **Leaked internal details** | Exposes internal hostnames, admin-only endpoints, debug fields, or API keys to external consumers. | Apply an allowlist filter for public endpoints (`x-public: true`), run automated secret/regex scanning in CI before the PR opens, and redact internal metadata. |
| **Outdated references** | Docs point to deprecated fields, old API versions (`v1` instead of `v2`), or dead links. | Version documentation alongside Git tags, trigger link-checking in CI, and compare every referenced endpoint/field against the current OpenAPI spec. |

---

## 4. Agentic SDLC vs. AI-Assisted Code Completion (Task 5)

| Dimension | AI-Assisted Code Completion (e.g., Inline Copilot) | Agentic SDLC Workflow |
|---|---|---|
| **Scope** | Single file or snippet at the developer's cursor. | Multi-step, end-to-end process (detect -> draft -> validate -> open PR). |
| **Initiation** | Reactive (waits for developer typing/prompting). | Proactive/event-driven (triggered automatically by a Git commit or PR merge). |
| **Tool use** | Mostly editor context only. | Invokes external tools (Git API, OpenAPI diff, linters, docs PR creation). |
| **Human role** | Accepts/edits suggestions line by line. | Shifts to **reviewer/approver** at a defined quality gate with a rollback path. |
