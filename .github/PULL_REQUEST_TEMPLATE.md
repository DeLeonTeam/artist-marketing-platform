<!-- File: .github/pull_request_template.md -->
## Linked Issue
Closes #

## Execution Plan
- **Goal:** <!-- Concise statement of intent and problem solved -->
- **Scope & Affected Paths:**
  - <!-- List directories/files to create or modify -->
- **Steps:**
  1. <!-- Step 1 -->
- **Success Criteria:**
  - [ ] Linked issue acceptance criteria are met
  - [ ] Required status checks (`api-build-test`, `web-build-test`, `infra-bicep-lint`, `plan-gate`) pass
  - [ ] Tenant isolation (`ArtistId`), RBAC, and security/secret hygiene verified

## Risk Level
- **Level:** <!-- Low | Medium | High -->
- **Risks & Mitigations:** <!-- Key risks and how blast radius is bounded -->
- **Rollback / Escalation Plan:** <!-- Revert steps or human escalation trigger/owner (required for Medium/High risk) -->

## Decisions & Handoffs
- **Decision(s) & Rationale:** <!-- Key trade-offs or plan updates made during execution -->
- **Reviewer / Next Owner:** <!-- @mention responsible reviewer or escalation owner -->

## Verification Evidence
- **Checks Run:** <!-- `dotnet build/test`, `npm run lint/build/test`, `az bicep build` -->
- **Workflow Run(s) & Artifact(s):** <!-- Links to GitHub Actions runs and uploaded artifacts -->
- **Security / Scan Notes:** <!-- Secret scanning, CodeQL/dependency scan notes, or N/A -->

## Review Checklist
- [ ] Plan reviewed and approved; changes stay within scope (no context drift)
- [ ] Canonical entity names and `ArtistId` tenancy match `docs/specification.md`
- [ ] Required checks satisfied and evidence linked
- [ ] `CODEOWNERS` review and human approval completed before merge