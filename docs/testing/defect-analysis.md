# Defect Analysis

Purpose of defect management
- Provide a concise, consistent process for capturing, triaging, and resolving defects discovered by automated tests (unit, integration, Playwright) and manual verification.

Defect identification process
- Capture failing test output, stack traces, logs, and artifacts. Playwright failures produce artifacts under `TestResults/PlaywrightArtifacts/` (screenshots, traces, video) via `BrowserFixture`.
- Reproduce failure locally by running the specific test(s) and, if applicable, the same environment (migrations/seeders) referenced in `docs/testing/setup-notes.md`.
- Record reproduction steps, test name (fully-qualified), environment, time, and test artifacts in the defect report.

Severity and priority classification
- Severity (technical impact):
  - Critical: data loss, incorrect charges, checkout/create-order failures.
  - Major: broken critical journey (browse → add to basket → checkout) or server-side exceptions affecting customers.
  - Minor: UI layout issues, non-blocking errors, cosmetic problems.
- Priority (fix order):
  - P0: fixes required before release (maps to Critical).
  - P1: high priority for next sprint (maps to Major).
  - P2: backlog or discretionary (maps to Minor).

Defect lifecycle
- New: reported with reproducible steps, artifacts, and test reference.
- Triage: validate, assign severity/priority, and assign owner (dev or triage engineer).
- In Progress: developer investigates and implements fix; include unit/integration tests where relevant.
- Verified: QA reruns failing tests and verifies artifacts are resolved.
- Closed: fix merged and regression covered; update documentation if needed.

Root cause analysis (RCA) approach
- Start with failing test logs and stack traces; reproduce locally with same seed data or builders from `tests/UnitTests/Builders`.
- For Playwright failures, inspect `trace.zip` with Playwright trace viewer to see DOM and network activity.
- Categorize root cause: test issue (selector/timing), environment/config, data/seed mismatch, application bug, or infrastructure.
- If test is at fault, refactor test to use stable locators (see `.github/copilot-instructions.md` and `tests/EndToEndTests/Playwright/Pages/*`) and re-run.

Regression impact assessment
- Determine what areas the change touches (catalog, basket, orders, pricing, checkout, auth).
- Run related test suites: unit tests for logic, integration tests for server behavior, and Playwright critical-journey tests for end-to-end coverage.
- Add regression tests when a bug fix exposes a missing test; prefer unit/integration tests to cover logic and a small set of Playwright tests for user-visible behavior.

How AI / Copilot can assist in defect analysis
- Quickly draft reproduction steps, test descriptions, and PR summaries from failing test output — always verify and edit before use.
- Propose test fixes or additional unit/integration tests using existing builders and fixtures; review generated code for hard-coded IDs, brittle selectors, or incorrect assumptions.
- Help generate minimal example inputs for edge cases (e.g., large prices, zero quantities) based on existing test patterns in `tests/UnitTests`.
- Do not accept AI-generated fixes without human review: compile, run tests, and inspect Playwright artifacts (`failure.png`, `trace.zip`) to validate behavioral fixes.

Keep defect records concise, reproducible, and linked to test artifacts. Use AI to accelerate drafting and suggestions, not to replace technical validation.
