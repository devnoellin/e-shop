# E-Shop — Agent Instructions

Inherits the global `side-project-factory` engineering constitution. Follow the project-specific boundaries and invariants below.

## Stack & Layout
- **Frontend (`frontend/`)**: Vue 3.5 + TypeScript 5.8 + Pinia + Vue Router + Vue I18n (`zh-TW` / `en-US`) + Axios + Tailwind CSS + Vite 8 + Vitest.
- **Backend (`backend/`)**: .NET 10 Clean Vertical DDD (`EShop.Domain`, `EShop.Application`, `EShop.Infrastructure`, `EShop.Api`) + EF Core 10 + PostgreSQL 16 + xUnit.
- **Docs (`docs/`)**: Freeze capability boundaries in `docs/SPEC.md` and contracts in `docs/contracts/` before adding modules.

## Module & Boundary Rules
- **Capabilities (`frontend/src/modules/`)**: Use Enterprise capability layout (`<capability>/` or `<domain>/<capability>/`). Never use `*Module` suffixes, `view/action/store/api` technical subdirs, or UI-container folder names.
- **UI Controls (`frontend/src/components/<controlType>/`)**: Stateless shared controls only; import `.vue`/`.ts` files directly (zero `index.ts` barrels) with zero coupling to `modules`, `router`, `http`, `toast`, `state`, or `mocks`.
- **Core & API**: `frontend/src/core/` holds pure technical infrastructure only (zero `state/`, `stores/`, `__tests__/`, or `use*Store/State/Action.ts`); all REST wrappers live in `frontend/src/api/*Api.ts`.
- **Unidirectional Flow**: Pinia stores (`use*Store.ts`) hold pure state and `computed` only (zero functions or side effects); `use*Action.ts` never imports or calls Vue lifecycle hooks (registered in views); views are strictly declarative.
- **Tests**: Frontend unit tests live in `frontend/tests/`; backend unit, integration, and reflection `ArchitectureTests` live in `backend/tests/`.
- **Backend DDD**: `Api -> Application -> Domain`, `Infrastructure -> Application -> Domain`; `Domain` has zero framework deps; `Application/Features/` splits by resource capability; one public type per file in `Infrastructure`.

## Domain Invariants
- **Checkout Concurrency**: Stock deduction and order creation require fixed-order pessimistic row locks (`FOR UPDATE`) + optimistic `Version` checks + `Idempotency-Key` deduplication.
- **Role Split**: Strictly enforce `Member` vs `Admin` boundaries across routes, layouts, and API authorization.
- **Auth & Zero Production Mocks**: In-memory `AccessToken` + `HttpOnly` `SameSite=Lax` Refresh Cookie with SHA-256 hash rotation (zero `localStorage` tokens); production builds exclude all mock code and never expose `DEV MOCK` or demo controls.
- **Visual System**: Follow `docs/contracts/design-tokens.md` (Scheme B Gallery Magazine low-saturation palette) with `font-mono tabular-nums` for prices and quantities.

## Verification Commands
- `npm run verify` — full DoD gate (i18n sync, guardrails, type-check, lint, Vitest, zero-mock build, `.NET` build & xUnit tests).
- `npm run verify:frontend` — frontend-only verification pipeline.
- `npm run verify:backend` — backend-only verification pipeline.
- `npm run test:frontend:unit` / `npm run test:backend` — run unit/integration test suites directly.

## Commit & Forbidden Terms
- Use Taiwan Traditional Chinese commits: `[Feature|Fix|Docs|Test|Chore] <verb><concise description>` (never `--no-verify`).
- Keep UI copy, docs, code, and commit messages compliant with the shared `side-project-factory` `rules/forbidden-terms.json` list.
