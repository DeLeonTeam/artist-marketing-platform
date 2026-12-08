# Artist Marketing Platform — Product & Technical Specification

| Field | Value |
| :--- | :--- |
| **Document Version** | 1.0 |
| **Date** | December 2, 2026 |
| **Status** | Baseline Approved — Ready for Phase 0 Scaffolding |
| **Product Model** | Open-Source Self-Hostable Tool (Private Label / Artist Use, Public GitHub Repo) |
| **Target Stack** | ASP.NET Core, Angular (SSR + SPA), PostgreSQL, Azure Cloud |
| **Development Approach** | Agentic AI SDLC + Deterministic CI/CD |

## 1. Executive Summary & Vision

This document defines the product, functional, non-functional, and technical specifications for a self-hostable, open-source web application that supports digital marketing activities for music artists, managers, and record labels. Developed publicly on GitHub to demonstrate production-grade software delivery using [GitHub Agentic Workflows](https://docs.github.com/en/copilot/concepts/agent-capabilities/agent-powered-workflows-and-operations/about-github-agentic-workflows) on an ASP.NET Core, Angular (SSR + SPA), PostgreSQL, and Azure Cloud stack, the platform centralizes artist release marketing, pre-release (Pre-Save) campaigns across digital streaming platforms (DSPs), customizable Artist Bio landing pages ("Link in Bio"), social media retargeting pixel management, fan audience capture, and conversion analytics.

The specification is structured as the authoritative baseline for decomposing work into vertical-slice GitHub Issues and executing development with GitHub Agentic Workflows. Phase 1 (MVP) focuses on Spotify Pre-Saves alongside Artist Bio Landing Pages, retargeting pixels, and core analytics, while designing an extensible DSP adapter architecture for Apple Music, YouTube Music, Tidal, and other services in Phase 2+.

### 1.1 Core Capabilities (MVP & Beyond)

- **Multi-Artist & Multi-User Collaboration:** Any user can create or manage one or more artists, and each artist can be managed collaboratively by multiple users with role-based permissions.
- **Pre-Release (Pre-Save) & Smart Links:** Create pre-release campaigns for Spotify (Phase 1) and Apple Music, YouTube Music, Tidal, and other DSPs (Phase 2+) that automatically deliver saved releases on release day and seamlessly convert into post-release Smart Links.
- **Artist Bio Landing Pages:** Publish fast, mobile-first bio landing pages featuring customizable links, release cards, embedded media, social icons, and fan email capture.
- **Retargeting Pixels & Attribution:** Attach social media and ad platform retargeting pixels (Meta, TikTok, Google Ads/GA4, Snapchat, X) at the artist or campaign level with privacy-compliant consent controls.
- **Fan Audience & Analytics:** Track page visits, DSP click-throughs, Pre-Save conversion and delivery statuses, UTM parameters, and collected fan contacts.

## 2. Users, Multi-Tenancy & Access Control (RBAC)

The platform uses a flexible many-to-many tenancy model centered on Artist workspaces. A single user account can belong to multiple artists (e.g., an artist manager or label marketer), and a single artist can have multiple team members with distinct roles.

### 2.1 Core Identity & Tenancy Entities

- **User:** Authenticated individual (email/password, OAuth/SSO) with profile metadata and global account settings.
- **Artist (Tenant Boundary):** Primary isolation boundary for campaigns, bio pages, pixels, fan records, and analytics. Every API query and database read/write on artist assets must enforce `ArtistId` authorization.
- **Artist Membership:** Join entity linking a `User` to an `Artist` with an assigned `Role`, invitation status (`Pending`, `Active`, `Revoked`), and audit timestamps.
- **Organization (Optional Phase 2 Grouping):** Parent container for record labels or management agencies to group shared pixel presets and cross-artist analytics.

### 2.2 Role-Based Access Control (RBAC) Matrix

| Capability | Owner | Admin / Manager | Editor / Marketer | Viewer / Analyst |
| :--- | :---: | :---: | :---: | :---: |
| Manage instance/artist settings & delete artist | Yes | No | No | No |
| Invite, remove, and change member roles | Yes | Yes (non-Owner) | No | No |
| Configure artist branding & custom domains | Yes | Yes | No | No |
| Manage retargeting pixels & consent settings | Yes | Yes | Yes | No |
| Create, edit, and publish Pre-Saves & Bio Pages | Yes | Yes | Yes | No |
| View analytics dashboards & delivery reports | Yes | Yes | Yes | Yes |
| Export fan contact lists (CSV / ESP sync) | Yes | Yes | No | No |

### 2.3 Team Invitation Flow

- Owners and Admins invite collaborators by email and assign an initial role.
- The system generates a single-use, time-limited signed invitation token (e.g., 72-hour expiry) delivered via email.
- Existing users accept and immediately see the artist in their Workspace Switcher; new users complete registration and are automatically attached to the artist.
- All role changes, invitations, and revocations are recorded in an immutable audit log.
- **Private Instance Gating:** Because this is a private self-hosted tool for a label or artist roster, public open registration is disabled by default (invite-only or bootstrap admin account via environment configuration).

## 3. Functional Requirements

### 3.1 Module 1 — Artist & Workspace Management

- **Artist Profile:** Artist display name, unique URL slug, short bio, avatar, cover image, default color theme, and linked external DSP identifiers (Spotify Artist ID, Apple Music Artist ID, YouTube Channel ID, Tidal Artist ID).
- **Workspace Switcher:** Persistent navigation switcher allowing users who manage multiple artists to switch context without re-authenticating.
- **Default Settings:** Artist-level default retargeting pixels, default DSP ordering, and default social links inherited by new campaigns unless overridden.

### 3.2 Module 2 — Pre-Release (Pre-Save) & Smart Release Links

- **Campaign Setup:** Users create a campaign with release title, release type (`Single`, `EP`, `Album`), cover artwork, release date/time (supporting both global UTC release and local-midnight territory release), UPC/ISRC codes, and a customizable short slug.
- **DSP Configuration & Integration Strategy:** Users enable target streaming services, configure optional post-save actions (e.g., follow artist on Spotify, add track to a specified playlist), and set fallback links. Phase 1 (MVP) implements Spotify end-to-end behind an extensible `IDspProvider` interface, and Phase 2 adds Apple Music, YouTube Music, Tidal, Deezer, and Amazon Music as pluggable providers.
- **Fan Pre-Save Flow:**
  1. Fan visits the public Pre-Save landing page and clicks their preferred DSP.
  2. Fan completes OAuth authorization (or MusicKit authorization for Apple Music in Phase 2) and optionally submits their email with marketing consent.
  3. System securely stores encrypted OAuth tokens and records the Pre-Save intent.
- **Release-Day Fulfillment Engine:**
  - Background worker monitors scheduled releases and resolves final DSP track/album URIs via UPC/ISRC lookup or manually entered release URLs.
  - Delivers library saves, artist follows, and playlist additions asynchronously with retry logic and rate-limit handling per DSP API.
  - Tracks four delivery states: **Queued for Delivery**, **Pending Source** (missing/invalid UPC, ISRC, or DSP link), **Successfully Delivered**, and **Could Not Be Delivered** (e.g., revoked fan token or unresolved source after a 72-hour grace window).
- **Automatic Post-Release Conversion:** Once the release timestamp passes, the Pre-Save URL automatically converts into a post-release Smart Link routing fans directly to listen on their chosen DSP—preserving link equity and historical analytics.
- **Future Save (Phase 2):** Optional fan opt-in to automatically save all future releases by the artist.

| Streaming Service | Target Phase | Pre-Save Mechanism | Automated Post-Save Actions | Notes / Fallback Strategy |
| :--- | :--- | :--- | :--- | :--- |
| **Spotify** | Phase 1 (MVP) | OAuth 2.0 Web API (`user-library-modify`, `user-follow-modify`) | Library save, Artist follow, Playlist add | Refresh tokens encrypted at rest; handle token expiry gracefully |
| **Apple Music** | Phase 2 | MusicKit JS + Apple Music API (`Music-User-Token`) | Library pre-add | Requires Apple Developer MusicKit key; client-assisted token flow |
| **YouTube Music / YouTube** | Phase 2 | Google OAuth 2.0 (YouTube Data API) | Channel subscribe, Playlist add | Release-day email + deep link fallback where direct pre-save is unavailable |
| **Tidal** | Phase 2 | Tidal OAuth / Partner API | Library/Favorites add (where API permits) | Fallback to release-day notification + verified deep link if partner scope pending |
| **Deezer & Amazon Music** | Phase 3 | OAuth / Deep link + Notification | Favorites add (Deezer) | Added via `IDspProvider` adapter without modifying core campaign flow |

### 3.3 Module 3 — Artist Bio Landing Pages ("Link in Bio")

- **Public Page URL:** Accessible at a clean platform URL (e.g., `appdomain.com/{artist-slug}`) with Phase 2 support for custom subdomains and custom apex domains.
- **Modular Content Blocks (Ordered & Toggleable):**
  - **Featured Release / Pre-Save Block:** Highlights the latest release or active Pre-Save with artwork, CTA button, and optional 30-second audio preview.
  - **Custom Link Block:** Title, destination URL, optional thumbnail/icon, optional start/end visibility schedule, and visual emphasis style.
  - **Social Links Bar:** Standardized icons for Instagram, TikTok, YouTube, Spotify, Apple Music, X, Facebook, Website, etc.
  - **Embedded Media Block:** Responsive embeds for YouTube videos, Spotify/Apple Music players, or SoundCloud.
  - **Fan Capture Block:** Inline email/name collection form with explicit marketing consent checkbox and confirmation message.
  - **Tour Dates & Merch Blocks (Phase 2):** Manual entries or sync with Bandsintown/Shopify.
- **Visual Customization:** Pre-built themes, custom color palette, background image/gradient, font pairings, button corner radius/fill style, and Open Graph / Twitter Card metadata for rich social link previews.
- **Live Preview & Publishing:** Instant mobile/desktop preview in the editor with draft vs. published state control.

### 3.4 Module 4 — Retargeting Pixels & Privacy Compliance

- **Supported Pixel Platforms:** Meta (Facebook/Instagram) Pixel, TikTok Pixel, Google Analytics 4 (GA4) / Google Ads Tag, Snapchat Pixel, X (Twitter) Pixel, and optional sanitized custom scripts (restricted to Owner/Admin).
- **Inheritance Model:** Pixels configured at the Artist level automatically apply to the Artist Bio Page and all Smart/Pre-Save Links, with per-page opt-out or additional pixel overrides.
- **Standardized Event Taxonomy:**
  - `PageView`: Fired on landing page load (subject to consent).
  - `OutboundLinkClick`: Fired when a fan clicks a DSP button or custom link (includes destination label and block type).
  - `PreSaveInitiated`: Fired when a fan starts DSP OAuth.
  - `PreSaveCompleted`: Fired upon confirmed Pre-Save registration (includes DSP name and campaign ID).
  - `FanLeadCaptured`: Fired when a fan submits their email address.
- **Consent Management:** Built-in lightweight cookie/tracking consent banner for GDPR/ePrivacy and CCPA regions. Non-essential retargeting pixels must remain blocked until explicit opt-in where required by visitor geolocation.
- **Server-Side Conversion APIs (Phase 2):** Support Meta CAPI and TikTok Events API to mitigate browser ad-blocker loss.

### 3.5 Module 5 — Analytics, Insights & Fan Audience

- **Campaign & Bio Page Metrics:** Total visits, unique visitors (privacy-preserving hashed fingerprint/session), total clicks, CTR, clicks per DSP/link, Pre-Save conversion rate, and Pre-Save delivery status breakdown.
- **Attribution & Breakdowns:** Filterable by date range (`7d`, `28d`, `90d`, custom), UTM parameters (`utm_source`, `utm_medium`, `utm_campaign`, `utm_content`), referrer domain, country/city (GeoIP), and device/OS.
- **Fan Directory:** Per-artist searchable list of captured fans showing email, country, acquisition source (Bio Page or specific Pre-Save), preferred DSP, consent timestamp, and Pre-Save delivery status. Supports CSV export and Phase 2 integrations with Mailchimp, Brevo, and ActiveCampaign.

## 4. Non-Functional Requirements (NFRs)

| Category | Target / Requirement |
| :--- | :--- |
| **Public Page Performance** | TTFB < 200ms (cached); Lighthouse Mobile Performance > 90; minimal JS bundle on public Bio and Pre-Save pages |
| **Availability & Resilience** | 99.9% uptime SLA target; graceful degradation if a third-party DSP API experiences downtime |
| **Scalability** | Handle viral release-day spikes (e.g., 1,000+ req/sec on public links) via edge caching and horizontal scaling |
| **Security & Secrets** | All DSP OAuth tokens encrypted at rest (envelope encryption via Azure Key Vault); HTTPS/TLS 1.3 enforced; strict CSP headers; rate limiting on auth and public capture endpoints |
| **Privacy & Compliance** | GDPR and CCPA readiness: explicit consent timestamps, pixel gating, fan data export, and right-to-erasure deletion workflows |
| **Observability** | OpenTelemetry structured logs, distributed traces, and metrics exported to Azure Application Insights |

## 5. Technical Architecture (ASP.NET Core, Angular, PostgreSQL, Azure Cloud)

### 5.1 Architectural Pattern: Modular Monolith with Vertical Slices

To maximize maintainability and optimize for AI-assisted coding with GitHub Agentic Workflows, the application should be built as a Modular Monolith using Vertical Slice Architecture. Each business domain is isolated into a clear module with explicit boundaries, minimizing cross-cutting regressions when autonomous agents implement or refactor individual features.

**Core Backend Modules:**

- `Identity`: Authentication, user profiles, artist memberships, RBAC policies, invitation tokens.
- `Artists`: Artist profiles, slugs, themes, default settings.
- `BioPages`: Bio page layout, ordered content blocks, publishing, public rendering APIs.
- `Campaigns`: Pre-Save and Smart Link lifecycle, UPC/ISRC resolution, release-day auto-conversion.
- `DspIntegrations`: Extensible `IDspProvider` adapter pattern (Spotify in Phase 1; Apple Music, YouTube Music, Tidal in Phase 2+), OAuth state management, encrypted token storage, fulfillment workers.
- `Pixels`: Pixel configuration, script/tag rendering helpers, consent enforcement.
- `Analytics`: Event ingestion endpoint, rollup aggregation jobs, fan directory, CSV exports.

### 5.2 Recommended Technology Stack

- **Backend Runtime:** ASP.NET Core (.NET 9 / .NET 10 LTS) REST API (Minimal APIs or Controllers), FluentValidation, and OpenAPI spec generation (used to auto-generate typed Angular API clients).
- **Frontend Framework:** Angular (latest LTS, Standalone Components, Signals, Tailwind CSS) organized in a clean workspace:
  - **Public Bio & Pre-Save Pages:** Angular SSR (Server-Side Rendering) for fast TTFB, mobile performance, and accurate Open Graph / Twitter Card metadata for social link previews.
  - **Creator & Label Dashboard:** Angular SPA communicating with the ASP.NET Core API via typed OpenAPI clients.
- **Database & ORM:** PostgreSQL 16+ (Azure Database for PostgreSQL Flexible Server) accessed via Entity Framework Core (Npgsql) for transactional domains and Dapper/raw SQL for high-throughput analytics queries.
- **Background Jobs:** Hangfire (with PostgreSQL storage) or Azure Service Bus + .NET Worker Service for release-day Pre-Save delivery, token refresh, and analytics rollups.
- **Caching:** Azure Cache for Redis for public Bio/Smart Link read-through caching, OAuth state nonces, and distributed rate limiting.

### 5.3 High-Level PostgreSQL Data Model

| Table | Key Columns & Notes |
| :--- | :--- |
| `users` | `id` (UUID), `email`, `password_hash`, `display_name`, `created_at` |
| `artists` | `id` (UUID), `name`, `slug` (unique), `bio`, `avatar_url`, `theme_json` (JSONB), `dsp_ids_json` (JSONB), `created_at` |
| `artist_members` | `id`, `artist_id` (FK), `user_id` (FK), `role` (Owner/Admin/Editor/Viewer), `status`, `invited_by`, `created_at` |
| `campaigns` | `id` (UUID), `artist_id` (FK), `type` (PreSave/SmartLink), `title`, `slug`, `artwork_url`, `upc`, `isrc`, `release_at_utc`, `use_local_midnight`, `status`, `converted_at` |
| `campaign_dsp_links` | `id`, `campaign_id` (FK), `dsp_provider`, `target_url`, `dsp_entity_id`, `display_order`, `is_enabled` |
| `pre_save_authorizations` | `id`, `campaign_id` (FK), `fan_id` (FK), `dsp_provider`, `encrypted_access_token`, `encrypted_refresh_token`, `token_expires_at`, `delivery_status`, `delivery_error`, `delivered_at` |
| `bio_pages` | `id` (UUID), `artist_id` (FK), `slug`, `theme_json` (JSONB), `seo_json` (JSONB), `is_published`, `published_at` |
| `bio_blocks` | `id` (UUID), `bio_page_id` (FK), `block_type`, `sort_order`, `config_json` (JSONB), `starts_at`, `ends_at`, `is_enabled` |
| `retargeting_pixels` | `id`, `artist_id` (FK), `campaign_id` (nullable FK), `platform` (Meta/TikTok/GA4/Snap/X), `pixel_id`, `config_json` (JSONB), `is_enabled` |
| `fans` | `id` (UUID), `artist_id` (FK), `email`, `name`, `country_code`, `consent_given`, `consent_at`, `source_type`, `source_id`, `created_at` |
| `analytics_events` | `id` (BIGINT), `artist_id`, `entity_type` (BioPage/Campaign), `entity_id`, `event_type`, `dsp_provider`, `block_id`, `country_code`, `utm_source`, `utm_medium`, `utm_campaign`, `referrer`, `occurred_at` (monthly partitioned) |

### 5.4 Azure Cloud Deployment Topology

- **Compute:** Azure Container Apps (recommended for running Web/API + Background Workers with scale-to-zero/burst scaling) or Azure App Service (Linux).
- **Data Tier:** Azure Database for PostgreSQL Flexible Server (with automated backups and point-in-time recovery) + Azure Cache for Redis.
- **Edge & Media:** Azure Blob Storage for artist/release imagery fronted by Azure Front Door (CDN, WAF, custom domain TLS termination, and geo-headers for country detection).
- **Security:** Azure Key Vault for DSP OAuth client secrets, encryption keys, and connection strings accessed via Managed Identities (no hardcoded secrets).
- **Messaging & Email:** Azure Communication Services (or SendGrid) for team invites and release-day fan notifications.
- **Monitoring:** Azure Application Insights + Azure Monitor alerts (error rate, Pre-Save job queue lag, DB CPU/connections).
- **Infrastructure as Code (IaC):** Bicep templates stored in `/infra` with separate parameter files for `dev`, `staging`, and `prod`.

### 5.5 Open-Source & Public Repository Hygiene

- **License & Governance:** MIT or Apache-2.0 license, `CONTRIBUTING.md`, `SECURITY.md`, and zero secrets committed to Git (use .NET User Secrets locally and Azure Key Vault in cloud).
- **One-Command Local Dev:** Docker Compose setup spinning up PostgreSQL, Redis, ASP.NET Core API, and Angular dev server so any contributor or coding agent can bootstrap and test locally.

## 6. GitHub Agentic Workflows & Agentic Engineering Practices

This specification is designed to pair probabilistic AI reasoning via [GitHub Agentic Workflows](https://docs.github.com/en/copilot/concepts/agent-capabilities/agent-powered-workflows-and-operations/about-github-agentic-workflows) with deterministic GitHub Actions quality gates. Agentic workflows are defined as Markdown files with YAML frontmatter (triggers, minimal permissions, and safe outputs) and execute inside firewalled containers with human review required before merging.

### 6.1 Repository Scaffolding for Agentic Development

- `AGENTS.md` & `.github/copilot-instructions.md`: Authoritative agent guide defining vertical slice conventions, strict multi-tenant `ArtistId` enforcement rules, EF Core migration commands, naming standards, and forbidden patterns (e.g., never log OAuth tokens, never bypass authorization policies).
- `/docs/specs/`: Granular feature specifications (one Markdown file per epic/module) and OpenAPI contract snapshots.
- `/docs/adr/`: Architecture Decision Records capturing major choices (e.g., Frontend framework, Hangfire vs. Azure Service Bus, DSP token encryption).
- `/src/`: Clean modular folder layout (`api-dotnet`, `web-angular`, `Worker`, `Modules/{Identity,Artists,BioPages,Campaigns,DspIntegrations,Pixels,Analytics}`).
- `/tests/`: Unit tests (xUnit & Angular Vitest/Jest), Integration tests using Testcontainers for PostgreSQL (real DB verification), and End-to-End smoke tests (Playwright).
- `/infra/`: Azure Bicep templates and deployment scripts.

### 6.2 Recommended GitHub Agentic Workflows

| Workflow Name | Trigger | Agent Responsibility | Safe Output / Guardrail |
| :--- | :--- | :--- | :--- |
| **Spec-to-Issues Planner** | Manual / PR merge on `/docs/specs` | Breaks a feature spec into atomic, vertical-slice GitHub Issues with acceptance criteria and test cases | Creates draft issues labeled `agent-ready`; human prioritizes |
| **Issue-to-PR Implementer** | Issue labeled `agent-ready` | Implements the vertical slice, EF Core migration, and xUnit/Testcontainers tests | Opens Draft PR; cannot push directly to `main` |
| **Tenant & Security Reviewer** | Pull Request opened/updated | Audits diffs for missing `ArtistId` scoping, XSS in pixel/link rendering, and secret leakage | Posts structured review comments; flags blockers |
| **CI Failure Investigator** | GitHub Actions workflow failure | Reads build/test logs, identifies root cause, and proposes a minimal fix | Posts root-cause comment or opens fix PR |
| **Continuous Docs Maintainer** | Weekly / Release PR merge | Syncs API documentation, DB schema tables, and `README.md` with merged code changes | Opens PR for human approval |

### 6.3 Deterministic Quality Gates (Traditional GitHub Actions)

Every pull request—human or agent-generated—must pass deterministic CI checks before merge:

- **Build, Lint & Contract Validation:** `dotnet build` with warnings-as-errors, Angular lint, and OpenAPI contract drift validation against auto-generated API clients.
- **Automated Test Suite:** .NET unit tests, Angular unit tests, PostgreSQL Testcontainers integration tests, and Playwright E2E UI smoke tests including mandatory multi-tenant isolation tests verifying User A cannot read or modify Artist B's resources.
- **Security Scanning:** GitHub CodeQL, Dependabot alerts, and secret scanning.
- **Infrastructure Validation:** Bicep build/lint and `what-if` preview on `/infra` changes.

### 6.4 Core Agentic Engineering Pillars

This repository doubles as a structured implementation for core agentic engineering pillars:

| Agentic Engineering Pillar | Concrete Implementation in This Project |
| :--- | :--- |
| **1. Agent Architecture & SDLC Processes** | Separate planning agents (Spec-to-Issues) from execution agents (Issue-to-PR); require human approval of structured plans before code generation; define explicit autonomy levels (L0–L3) in `AGENTS.md` |
| **2. Tool Use & Environment Interaction** | Configure `.github/copilot-instructions.md`, custom agents, and MCP servers (GitHub MCP, PostgreSQL MCP, Playwright MCP for Angular UI checks); scope tool permissions per branch and workflow |
| **3. Memory, State, & Execution** | Persist architectural context in `/docs/adr/` and `/docs/specs/`; implement idempotent agent workflows with retry, rollback, and human escalation paths on failed migrations or CI runs |
| **4. Evaluation, Error Analysis, & Tuning** | Combine quantitative signals (`dotnet test` + Testcontainers, Angular unit/Playwright tests, CodeQL) with qualitative PR review rubrics; log and classify agent failures (reasoning, tool misuse, context gaps) in `/docs/agent-evals/` to tune prompts |
| **5. Multi-Agent Coordination** | Coordinate parallel specialized agents (Backend ASP.NET Core Agent + Frontend Angular Agent) synchronized via OpenAPI contract; practice conflict detection/resolution when adding Phase 2 DSP adapters in parallel |
| **6. Guardrails & Accountability** | Enforce least-privilege GitHub tokens, `safe-outputs` in agentic workflows, branch protection, mandatory human-in-the-loop approval for security/DB/Azure IaC changes, and full PR audit trails |

## 7. Phased Delivery Roadmap (Initial Implementation Plan)

| Phase | Scope & Key Deliverables | Exit Criteria |
| :--- | :--- | :--- |
| **Phase 0: Foundation & Agentic Scaffolding** | Public GitHub repo setup, `AGENTS.md`, Copilot instructions, MCP config, CI/CD (ASP.NET Core + Angular + Testcontainers), Docker Compose, Azure Bicep skeleton, Auth + Multi-Artist RBAC + Invite-only onboarding | Deployed Azure staging environment; auth, RBAC, and baseline agentic workflows verified |
| **Phase 1: MVP — Bio Pages, Pixels & Spotify Pre-Saves** | Angular Creator Dashboard + Angular SSR Public Bio Page & Pre-Save pages, Retargeting Pixels + GDPR consent banner, Spotify OAuth Pre-Save + release-day fulfillment worker + Smart Link auto-conversion, core visit/click/delivery analytics | Live MVP running real Spotify Pre-Save & Artist Bio campaigns with pixel tracking and analytics |
| **Phase 2: Multi-DSP Expansion & Fan CRM (Multi-Agent Lab)** | Pluggable Apple Music, YouTube Music, and Tidal adapters (built using parallel multi-agent workflows), Future Save opt-in, Fan Directory with CSV export & ESP sync, custom domains via Azure Front Door, geo & UTM analytics | Multi-DSP Pre-Saves operational; multi-agent conflict resolution and evaluation logs documented |
| **Phase 3: Pro Marketing & Self-Hosting Polish** | Server-side Conversion APIs (Meta CAPI / TikTok Events API), Contest/Unlock pages, Tour Date & Merch blocks, conditional geo-routing short links, and polished 1-click Azure Bicep deployment | Feature-complete open-source release with full operational documentation and agentic workflow evaluations |

## 8. Finalized Decisions & Remaining Planning Items

The core project parameters have been approved and locked into the baseline specification:

| Decision Area | Locked Architectural Choice |
| :--- | :--- |
| **Product Model** | Open-source, self-hostable private tool for record labels / artist rosters developed publicly on GitHub |
| **Development Approach** | Agentic AI SDLC + Deterministic CI/CD using GitHub Agentic Workflows |
| **Frontend Architecture** | Angular (latest LTS) workspace: SSR for public Bio/Pre-Save pages + SPA for Creator Dashboard |
| **Backend & Infrastructure** | ASP.NET Core REST API, PostgreSQL (EF Core + Npgsql), Azure Container Apps / Azure Cloud |
| **MVP DSP Scope** | Spotify Pre-Save end-to-end for Phase 1 MVP; Apple Music, YouTube Music & Tidal in Phase 2+ |

The following two planning items remain to be finalized when kicking off Phase 1:

1. **Custom Domains Timing:** Keep platform/instance URLs for Phase 1 MVP and add custom artist domains via Azure Front Door in Phase 2 (recommended default).
2. **Release-Day Fan Emails & Consent Banner:** Include basic GDPR/CCPA pixel consent banner in Phase 1, and choose whether release-day fan email notifications (via Azure Communication Services / SendGrid) launch in Phase 1 or Phase 2.
