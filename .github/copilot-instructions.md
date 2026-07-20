
# GitHub Copilot Testing Instructions

## Testing Standards
1. Testing Standards

- Use the repository's existing test stack: xUnit v3, `Microsoft.NET.Test.Sdk`, `NSubstitute` for mocks, and `coverlet.collector` for coverage (see `Directory.Packages.props` and `tests/UnitTests/UnitTests.csproj`).
- Keep tests deterministic and isolated: prefer in-memory providers or explicit test fixtures; avoid relying on developer-local state unless the test is explicitly an integration/end-to-end test.
- Reuse repository helpers and fixtures where available (`tests/UnitTests/Builders/*`, `tests/EndToEndTests/Playwright/BrowserFixture.cs`, `tests/EndToEndTests/Playwright/Pages/*`).

## Test Naming Rules
2. Test Naming Rules

- Follow existing naming patterns: group tests by subject in folders and namespaces (e.g., `tests/UnitTests/ApplicationCore/Entities/BasketTests/BasketAddItem.cs`).
- Class names: use descriptive subject/behavior grouping (`BasketAddItem`, `OrderTotal`).
- Test method names: use readable, intent-revealing phrases (e.g., `AddsBasketItemIfNotPresent`, `CantAddItemWithNegativeQuantity`).

## xUnit Test Guidelines
3. xUnit Test Guidelines

- Use `[Fact]` for single-case tests and `[Theory]` with `[InlineData]` for parameterized cases as needed.
- Use `Assert` for assertions (consistent with existing tests). Use `Assert.Throws<ExceptionType>(...)` for exception expectations.
- Prefer `NSubstitute` for test doubles when mocking dependencies; reuse existing builder classes in `tests/UnitTests/Builders` to construct domain objects.
- Keep Arrange/Act/Assert sections clear and minimal. Favor one logical assertion per behavior where practical.

## Integration Test Guidelines
4. Integration Test Guidelines

- Place integration tests in `tests/IntegrationTests` or `tests/PublicApiIntegrationTests` and reuse `Microsoft.AspNetCore.Mvc.Testing` (available in central packages) with `WebApplicationFactory` where appropriate.
- Prefer `InMemory` EF provider for fast, isolated integration scenarios when database engine specifics are not required; the repo includes `Microsoft.EntityFrameworkCore.InMemory` in central packages.
- Seed known test data explicitly (or use seeding scripts documented in `README.md`) and clean up state between tests.

## Playwright Locator Rules
5. Playwright Locator Rules

- Prefer stable locators: `GetByRole`, `GetByText`, and `GetByTestId` (the repo already uses `page.GetByRole(...)` in `tests/EndToEndTests/Playwright/Pages/CatalogPage.cs`).
- Avoid brittle CSS or XPath selectors unless no stable semantic locator exists. If a CSS selector is required, document why and wrap it in a page helper.
- Organize page helpers under `tests/EndToEndTests/Playwright/Pages/` and expose intent-focused APIs (e.g., `CatalogPage.AddToBasketButton`).

## Assertions Best Practices
6. Assertions Best Practices

- Assert observable, user-facing outcomes (page content, HTTP responses, domain-calculated totals) rather than internal implementation details.
- For Playwright, use `Microsoft.Playwright.Assertions` (`Expect(...)`) for page assertions and capture failure artifacts using the existing `BrowserFixture` helpers.
- Keep assertions focused and explain complex expectations with a short comment when the rationale is not obvious.

## Review Rules for Copilot Generated Code
7. Review Rules for Copilot Generated Code

- Always run and compile generated tests locally before committing.
- Verify generated tests follow repository organization: correct namespace, project placement (`tests/UnitTests`, `tests/IntegrationTests`, `tests/EndToEndTests/Playwright`).
- Ensure generated code reuses existing fixtures/helpers (`BrowserFixture`, page objects, builders) instead of duplicating setup logic.
- Replace any brittle selectors with `GetByRole`/`GetByText`/`GetByTestId` and prefer page helper methods for repeated flows.
- Confirm assertions are deterministic and avoid time-sensitive flakiness (use waits only for explicit conditions and keep `WaitForLoadState` usage consistent with existing Playwright helpers).
- Add a brief human-authored test name and summary comment at the top of each Copilot-generated test file explaining intent and reason for chosen locators/assertions.

If Copilot suggests changes that cannot be validated from the repo (new global conventions, new external tooling), require a short manual verification step in the PR description.
