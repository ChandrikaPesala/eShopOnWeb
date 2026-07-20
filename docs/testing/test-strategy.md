# Test Strategy

This strategy defines how testing will be performed using traditional automation practices along with GitHub Copilot assisted development.

## Scope

- Features covered by testing
  - Catalog: `src/ApplicationCore/Entities/CatalogItem.cs`, catalog view services in `src/Web/Services`.
  - Basket: `src/ApplicationCore/Entities/BasketAggregate/*`, `src/ApplicationCore/Services/BasketService.cs`.
  - Orders: `src/ApplicationCore/Entities/OrderAggregate/*`, `src/ApplicationCore/Services/OrderService.cs`.
  - Checkout / order creation flows exercised by integration and end-to-end tests.
  - Authentication/Identity: identity database and seed behavior referenced in `README.md` (demo user). Manual verification recommended for SSO configuration.

- In Scope
  - Unit tests for domain logic in `src/ApplicationCore` (entities, services, specifications).
  - Integration tests for API and server-side flows using `tests/IntegrationTests` and `tests/PublicApiIntegrationTests` with `Microsoft.AspNetCore.Mvc.Testing`.
  - End-to-end UI smoke and critical-journey tests using Playwright in `tests/EndToEndTests/Playwright`.

- Out of Scope
  - Performance/load testing and long-running non-functional tests (not present in this repo by default).
  - External third-party system integrations that are not part of the sample app.

## Test Types

- Unit Testing
  - Purpose: validate small, isolated pieces of business logic (entities, specs, services) quickly and deterministically.
  - Where: `tests/UnitTests/` (examples: `ApplicationCore/Entities/*`, `Services/*`, `Builders/*`).

- Integration Testing
  - Purpose: validate interactions between components — repositories, EF Core, controllers, and API contracts.
  - Where: `tests/IntegrationTests/` and `tests/PublicApiIntegrationTests/` using `Microsoft.AspNetCore.Mvc.Testing` and (where appropriate) the `InMemory` EF provider declared in central packages.

- End-to-End Testing (Playwright)
  - Purpose: validate critical user journeys from the UI (smoke checks + critical flows such as browse → add to basket → checkout).
  - Where: `tests/EndToEndTests/Playwright/` — uses `BrowserFixture` to start the Web app and `Pages/*` helpers; artifacts are written to `TestResults/PlaywrightArtifacts/`.

## AI Usage Rules

- Follow repository conventions and the dedicated Copilot guidance in `.github/copilot-instructions.md`.
- Generate tests as drafts only; always manually review generated tests for:
  - Correct namespace and project placement (`tests/UnitTests`, `tests/IntegrationTests`, `tests/EndToEndTests/Playwright`).
  - Use of existing fixtures/helpers (`tests/UnitTests/Builders/*`, `BrowserFixture`, Playwright page objects).
  - Deterministic assertions and no brittle waits or sleeps.
- Validate generated code locally before accepting:
  - Compile the solution and run the specific test(s) locally.
  - For Playwright, ensure browser binaries are installed (see `tests/EndToEndTests/README.md`) and that the fixture can start the app at `https://localhost:5001`.
- Avoid assumptions: do not hard-code test data IDs or environment-specific paths unless verified. Prefer using builders/seed data or explicit test fixtures.
- If a generated test requires new conventions or dependencies not present in the repo, document the changes in the PR and request a manual verification step.

## Risk Areas

- Catalog
  - Risk: incorrect filtering, pagination, or seeded data visibility.
  - Primary tests: unit (specifications), integration (catalog endpoints), Playwright (smoke visibility).

- Basket
  - Risk: incorrect quantity updates, price calculations, and item merging logic.
  - Primary tests: unit (entity rules), integration (service + repo behavior), Playwright (user flows: add/remove items).

- Orders
  - Risk: order creation, persistence, and event handling (order events present under `OrderAggregate`).
  - Primary tests: integration (transactional behavior), unit (order totals), Playwright (checkout end-to-end for critical journeys).

- Pricing
  - Risk: total calculation, rounding, discounts — ensure unit tests cover arithmetic and edge cases.

- Checkout
  - Risk: orchestration across basket, order creation, and persistence — focus integration tests and a small set of Playwright journeys.

- Authentication
  - Risk: identity database seeding and SSO configuration (README documents demo user and SSO notes). Treat SSO configuration as manual verification in CI unless automated test credentials are provided.

---

See also: `docs/testing/setup-notes.md` for environment/setup steps and `.github/copilot-instructions.md` for AI test-generation rules.
