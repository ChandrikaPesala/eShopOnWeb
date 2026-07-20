# Copilot Review Checklist

Purpose
- Ensure AI/Copilot-generated tests and code meet repository standards, are secure, deterministic, and maintainable before merging.

Code quality checks
- Compile the solution and run the targeted test(s) locally.
- Confirm test placement, namespace, and naming follow existing patterns (`tests/UnitTests`, `tests/IntegrationTests`, `tests/EndToEndTests/Playwright`).
- Reuse existing builders and fixtures (`tests/UnitTests/Builders/*`, `BrowserFixture`, `tests/EndToEndTests/Playwright/Pages/*`) instead of duplicating setup logic.
- Prefer `Assert`/`[Fact]`/`[Theory]` patterns consistent with the repo; use `NSubstitute` for mocks where appropriate.
- Ensure tests are deterministic: no sleeps, no reliance on local state, no flaky timing assumptions.

Security considerations
- Do not commit secrets, API keys, or real user credentials. Replace sensitive values with test fixtures or configuration.
- Do not hard-code production connection strings; prefer `appsettings.*` overrides or dev container configurations.
- Avoid logging sensitive data in test output or artifacts. Use test accounts (e.g., `demouser@microsoft.com`) only for documented demo scenarios.

Test coverage validation
- Verify generated tests add meaningful coverage: unit tests for logic, integration tests for contracts, Playwright for critical user journeys.
- Use `dotnet test` and `coverlet.collector` to measure coverage; prefer small, focused tests that assert observable behavior.
- For bug fixes, ensure a unit or integration test reproduces the bug before fixing and remains in the suite afterwards.

Maintainability checks
- Prefer page objects and helpers for Playwright (`tests/EndToEndTests/Playwright/Pages`) and keep selectors stable (`GetByRole`, `GetByText`, `GetByTestId`).
- Keep tests short and intent-revealing; one logical assertion per test where practical.
- Avoid duplicating setup/fixtures; factor common flows into builders or test helpers.
- Add concise comments when a non-obvious assertion or selector is used.

Human review guidelines when using GitHub Copilot
- Treat generated code as a draft: always human-review, compile, and run tests before merging.
- Check for assumptions: hard-coded IDs, environment paths, or unverified external dependencies.
- Document changes in the PR description: why the test was added, which artifact reproduces the issue, and which fixtures/seed data it depends on.
- If a generated Playwright test is brittle, refactor selectors to use existing page helpers and re-run locally.

Reference
- See `.github/copilot-instructions.md`, `docs/testing/setup-notes.md`, and Playwright helpers under `tests/EndToEndTests/Playwright/Pages` for repository conventions.
