# Copilot Instructions — Artist Marketing Platform

Keep changes strictly scoped to the linked GitHub Issue and PR plan. Refer to `docs/specification.md` for full system requirements and business rules.

## Single Source of Truth
- **Requirements & acceptance criteria:** GitHub Issues (with `docs/specification.md` as the baseline reference).
- **Decisions & progress:** Pull requests, PR timelines/comments, and `docs/adr/`.
- **Validation & coding rules:** This file (`.github/copilot-instructions.md`).
- **Execution & evaluation evidence:** GitHub Actions workflow runs, required checks, and uploaded artifacts. Never commit raw log dumps or secrets to repository files.

## Architecture & Domain Contract
- **Style:** Modular monolith organized into vertical slices (`Identity`, `Artists`, `BioPages`, `Campaigns`, `DspIntegrations`, `Pixels`, `Analytics`) with a background `Worker`, an Angular workspace (SSR for public Bio/Pre-Save pages; SPA for the Creator Dashboard), PostgreSQL, Redis, and Azure Bicep templates in `infra/azure/`.
- **Canonical domain entities:** `User`, `Artist`, `ArtistMembership`, `Campaign`, `CampaignDspLink`, `PreSaveAuthorization`, `BioPage`, `BioBlock`, `RetargetingPixel`, `Fan`, and `AnalyticsEvent` (plus `Organization` where specified). Reuse these names consistently across C# models, EF Core, DTOs, and Angular types.
- **Tenant & security invariants:**
  - Every query, mutation, and test on artist-owned data must enforce `ArtistId` tenancy and RBAC checks (`Owner`, `Admin`, `Editor`, `Viewer`).
  - Never log, expose, or hardcode OAuth tokens, secrets, or connection strings; rely on runtime secret and environment boundaries.
  - Respect consent state and sanitize/validate external URLs, slugs, and pixel/embed configurations.

## Risk-Based Autonomy & Escalation
- **Read-only:** Triage, codebase exploration, root-cause analysis, and drafting plans/issues without modifying files.
- **Propose-only (branch + PR):** Scoped changes in an isolated branch (`agent/<type>/<issue-or-topic>`) submitted via pull request using `.github/PULL_REQUEST_TEMPLATE.md`. Never push directly to `main`; human approval is always required before merge.
- **Human-authorized:** Changes to `.github/workflows/`, `.github/agents/`, `.github/hooks/`, `infra/`, `src/api-dotnet/Modules/Identity/`, `src/api-dotnet/Modules/DspIntegrations/`, and EF Core migrations require explicit human review.
- **Bounded retries:** Stop automated iteration and escalate to a human with a concise summary (what was tried, what failed, and next options) if a required check fails twice with the same error or a PR still conflicts after two rebase attempts.

## Verification Commands
Run the relevant checks for your touched scope before opening or updating a PR:
- **Backend (.NET):** `dotnet restore && dotnet build --no-restore -warnaserror && dotnet test --no-build`
- **Frontend (Angular):** `npm ci && npm run lint && npm run build && npm test -- --watch=false`
- **Infrastructure (Bicep):** `az bicep build --file <template.bicep>`