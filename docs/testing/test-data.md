# Test Data Strategy

This document describes recommended test data types, example data, preparation/cleanup approaches, and how Copilot can assist for the eShopOnWeb repository.

1. Types of test data required
- Seeded catalog items and brands: product metadata required for UI smoke tests and Playwright scenarios (the repo seeds data on first run; see `README.md`).
- Users: demo accounts such as `demouser@microsoft.com` (exists in `src/Infrastructure/Identity/AppIdentityDbContextSeed.cs`) and `admin@microsoft.com` referenced in UI.
- Cart/basket state: baskets with 0, 1, multiple items, items with varying quantities and prices.
- Orders: orders with single/multiple line items, different statuses, and payment/address combinations.
- Edge-case data: zero quantity, negative/large quantities, large prices, and rounding-sensitive amounts.

2. Positive and negative test scenarios
- Positive (happy paths):
  - Browse catalog and see seeded items (Playwright smoke).
  - Add single item to basket and proceed to checkout (Playwright critical journey).
  - Create an order and persist it; order total matches expected calculation (integration/unit tests).
- Negative (failure/edge cases):
  - Add item with negative quantity (domain should throw; unit test exists for this case).
  - Checkout with empty basket (expect `EmptyBasketOnCheckoutException` behavior in `ApplicationCore/Exceptions`).
  - Authentication failures (invalid credentials) and unauthorized access to protected endpoints.

3. Test data examples
- User examples
  - Valid: `demouser@microsoft.com` / `Pass@word1` (documented in `docs` and used in tests).
  - Invalid: `demouser@microsoft.com` with wrong password; non-existent user.
- Product examples
  - Seeded catalog items created by the app seeders; tests reference sample IDs in builders: unit tests use `123` and `OrderBuilder.TestCatalogItemId` uses `234`.
  - Edge values: price = `0.00`, price = large decimal, long product name, missing picture URI.
- Cart examples
  - Empty basket (new buyer id).
  - Single-line basket: quantity = 1.
  - Multi-line basket: different catalog item ids and quantities; merged quantity scenarios.
- Order examples
  - Simple order with one `CatalogItemOrdered` and valid address.
  - Order with multiple items and shipping/payment combinations.

4. Data preparation and cleanup approach
- Unit tests: prefer in-memory construction using builders in `tests/UnitTests/Builders/` (no DB). Builders exist for `Order` and `Basket` — reuse them for deterministic data.
- Integration tests: use `Microsoft.AspNetCore.Mvc.Testing` and either the `InMemory` EF provider (central packages include `Microsoft.EntityFrameworkCore.InMemory`) or a disposable SQL instance. Seed required catalog and identity data via the same seeders used by the app or via explicit test fixtures.
- Playwright / End-to-end: rely on the app's normal startup seed (the `BrowserFixture` starts the real app using `dotnet run` which triggers seeding per `README.md`). Before Playwright runs, ensure DB migrations/seed have been applied when not using the fixture's automatic seed.
- Cleanup:
  - Unit tests: no persistent cleanup needed.
  - Integration tests: reset or recreate the test database between tests (delete DB, re-run migrations, or use separate in-memory DB instances per test). Use explicit teardown in fixtures.
  - Playwright: use disposable artifact folders (fixture already writes to `TestResults/PlaywrightArtifacts/`) and rely on seeded data reset between full app runs if required.

5. How AI / Copilot can help generate and maintain test data
- Suggested usages:
  - Draft factories and JSON fixtures from examples (use builders as templates and prefer producing code that uses existing builders).
  - Propose data matrix permutations (positive/negative) to cover edge cases; output to `docs/testing/test-data-cases.md` (human-reviewed) rather than committing unreviewed tests.
  - Generate small helper methods that wrap existing builders (e.g., `CreateBasketWithItems`), but do not replace human review for semantics or hard-coded IDs.
- Review rules for AI-generated data assets:
  - Do not commit generated data that hard-codes environment-specific paths, seeded IDs, or secrets.
  - Ensure generated data uses existing builders, seeders, or WebApplicationFactory fixtures where available.
  - Run and validate generated data-driven tests locally; verify determinism and idempotency.

6. Quick checklist for test data PRs
- Confirm test uses `tests/UnitTests/Builders/*` or repository fixtures when available.
- No hard-coded production secrets or environment-specific values.
- Integration/End-to-end tests include clear setup steps (migrations, Playwright install) in `docs/testing/setup-notes.md` or test README.
- Artifacts and temporary test outputs written under `TestResults/`.

Keep test data small, deterministic, and documented. Use Copilot to accelerate drafting, not as a blind author: always run and review generated artifacts before merging.
