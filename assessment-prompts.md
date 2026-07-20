# GitHub Copilot Prompts Used

## Prompt
@workspace

Analyze this eShopOnWeb solution for a GitHub Copilot assisted testing assessment.

Without generating any code, provide:

1. The solution structure.
2. The projects contained in the solution.
3. Existing test projects.
4. Existing testing frameworks used.
5. Where unit tests are located.
6. Where integration tests are located.
7. Whether Playwright tests already exist.
8. The important business classes related to Basket, Catalog and Orders.
9. Recommend where each of the following assessment deliverables should be created:

- setup-notes.md
- copilot-instructions.md
- test-strategy.md
- unit tests
- integration tests
- Playwright tests
- test-data.md
- defect-analysis.md
- copilot-review-checklist.md
- README-AI-TESTING-SUBMISSION.md

Do not generate code or files yet.

##############
Response I got : the folder structure not specified by me, so it wasn't as i expected

## Revised prompt

@workspace

Create the file exactly at:

docs/testing/setup-notes.md

This file is for the GitHub Copilot Assisted Testing assessment.

Use the current eShopOnWeb repository to determine the content.

The document must include the following sections exactly:

1. SDK Version
2. Restore Command
3. Build Command
4. Test Command
5. Application Run Steps
6. Setup Issues / Prerequisites

Do not invent information.

If any information cannot be verified from the repository, explicitly state that manual verification is required.

Do not create the file in any other location.

# Prompt for Task - 2
@workspace

Create the file exactly at:

.github/copilot-instructions.md

This file is for the GitHub Copilot Assisted Testing assessment.

Generate instructions specifically for AI-assisted test generation in this eShopOnWeb repository.

The document must contain the following sections:

1. Testing Standards
2. Test Naming Rules
3. xUnit Test Guidelines
4. Integration Test Guidelines
5. Playwright Locator Rules
6. Assertions Best Practices
7. Review Rules for Copilot Generated Code

Requirements:

- Follow the existing coding and testing patterns in this repository.
- Prefer existing helper classes and fixtures where available.
- Prefer stable Playwright locators (role, label, test id) over brittle CSS or XPath selectors.
- Do not invent project conventions that cannot be verified from the repository.
- Keep the document concise and in Markdown.
- Create the file only at .github/copilot-instructions.md.


# Prompt for Task - 3

@workspace

Create the file exactly at:

docs/testing/test-strategy.md

This document is for the GitHub Copilot Assisted Testing assessment.

Create a testing strategy specifically for the eShopOnWeb solution by analyzing the current repository.

The document must contain the following sections:

# Test Strategy

## Scope
- Features covered by testing
- In Scope
- Out of Scope

## Test Types
- Unit Testing
- Integration Testing
- End-to-End Testing (Playwright)

Explain the purpose of each test type and where it fits in this repository.

## AI Usage Rules

Describe how GitHub Copilot should be used responsibly during testing.

Include guidance about:
- reviewing generated tests
- validating generated code
- avoiding assumptions
- following repository conventions
- executing tests before accepting generated code

## Risk Areas

Identify the highest-risk areas of this e-commerce application.

Consider areas such as:
- Catalog
- Basket
- Orders
- Pricing
- Checkout
- Authentication (if applicable)

Requirements:

- Base the content on the current repository.
- Keep the document concise and professional.
- Do not invent repository features.
- Create the file only at:

docs/testing/test-strategy.md

## Prompt for Task - 4

Create a test data strategy document for the eShopOnWeb application.

The document should explain:
- types of test data required
- positive and negative test scenarios
- user, product, cart, and order related test data examples
- data preparation and cleanup approach
- how AI/Copilot can help generate and maintain test data

Keep it concise and suitable for a QA automation assessment.

## Prompt for Task - 5

@workspace
Create docs/testing/defect-analysis.md for the eShopOnWeb application.

Include:
- purpose of defect management
- defect identification process
- severity and priority classification
- defect lifecycle
- root cause analysis approach
- regression impact assessment
- how AI/Copilot can assist in defect analysis

Keep it concise and suitable for a QA automation assessment.

## Prompt for Task - 6

@workspace
Create docs/testing/copilot-review-checklist.md for the eShopOnWeb application.

Include:
- purpose of reviewing AI generated code and test suggestions
- code quality checks
- security considerations
- test coverage validation
- maintainability checks
- human review guidelines when using GitHub Copilot

Keep it concise and suitable for a QA automation assessment.



## Prompt for Task - 7
@workspace

Create a new xUnit unit test file:

tests/UnitTests/ApplicationCore/Entities/BasketTests/BasketSetNewBuyerId.cs

Follow the existing style used in BasketTotalItems.cs and BasketAddItem.cs.

The test should:
- use Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate
- create a Basket with an initial buyerId
- call SetNewBuyerId with a new buyerId
- verify the BuyerId property is updated

Use:
- the same namespace pattern
- xUnit [Fact]
- Assert.Equal style

## Prompt Task - 8

@workspace

Create README-AI-TESTING-SUBMISSION.md for the eShopOnWeb AI testing assessment.

Include:
- assessment objective
- testing documentation created
- automated test implementation added
- how GitHub Copilot was used
- test validation approach
- key learnings and responsible AI usage

Keep it concise and professional for submission review.

