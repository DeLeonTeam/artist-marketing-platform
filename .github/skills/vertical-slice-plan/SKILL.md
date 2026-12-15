---
name: vertical-slice-plan
description: Generate a reviewable vertical-slice Execution Plan from a GitHub Issue and docs/specification.md
disable-model-invocation: true
---
Analyze the target GitHub Issue and the corresponding section of `docs/specification.md`.

Produce a concise, reviewable **Plan-First** specification formatted to drop directly into `.github/pull_request_template.md`:

1. **Goal & Scope:** State the exact module (`Identity`, `Artists`, etc.), affected paths, and explicit out-of-scope boundaries.
2. **Vertical-Slice Steps:** Break down the work into ordered, atomic steps (domain models, EF Core migration, endpoints/validation, OpenAPI contract, and tests).
3. **Tenancy & Security Check:** Identify required `ArtistId` filters, RBAC roles (`Owner`/`Admin`/`Editor`/`Viewer`), secret/token boundaries, and mandatory cross-tenant isolation tests.
4. **Risk & Rollback:** Assign `Low`, `Medium`, or `High` risk, list mitigations, and define a concrete rollback/escalation path if the risk level is `Medium` or `High`.
5. **Verifiable Success Criteria:** List the exact acceptance criteria and required CI checks (`api-build-test`, `web-build-test`, `infra-bicep-lint`, `dependency-review`, `plan-gate`).

Do not modify any files. Stop after presenting the plan for human approval.
