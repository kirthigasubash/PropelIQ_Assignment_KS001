# DemoWebshop Test Cases

## Overview

This test suite contains comprehensive Playwright test cases for the DemoWebshop (https://demowebshop.tricentis.com/books).

The tests cover:
- Menu item verification and navigation
- Product browsing and selection
- Add to cart functionality
- Cart management
- Checkout process
- End-to-end shopping workflows

## Test Files

### 1. demowebshop-books-menu.spec.ts
Tests for menu items and navigation on the Books page.

**Test Cases:**
- TC-001: Verify all main menu items are visible
- TC-002: Verify Books menu item is highlighted/active
- TC-003: Verify Books category displays book items
- TC-004: Verify page navigation to Home
- TC-005: Verify categories sidebar menu items
- TC-006: Verify Computers & Internet category navigation
- TC-007: Verify page title is correct
- TC-008: Verify menu items are clickable

### 2. demowebshop-add-to-cart-checkout.spec.ts
Tests for cart operations and checkout flow.

**Test Cases:**
- TC-009: Verify Add to Cart button visibility
- TC-010: Add single book to cart
- TC-011: Add multiple books to cart
- TC-012: Navigate to shopping cart
- TC-013: Verify cart contains added items
- TC-014: Verify Checkout button visibility
- TC-015: Proceed to checkout
- TC-016: Verify user login option on checkout
- TC-017: Verify Guest checkout option
- TC-018: Remove item from cart
- TC-019: Verify product price display
- TC-020: Verify total price in cart

### 3. demowebshop-e2e-flow.spec.ts
End-to-end tests covering complete shopping workflows.

**Test Cases:**
- TC-021: Complete E2E Books to Checkout Flow
- TC-022: Navigate through multiple product categories
- TC-023: Search for product functionality
- TC-024: Verify product details page
- TC-025: Verify page responsiveness
- TC-026: Verify shopping cart persistence
- TC-027: Verify page footer elements

## Installation

### Prerequisites
- Node.js (v14 or higher)
- npm or yarn

### Setup Steps

1. Install dependencies:
```bash
npm install
```

This will install:
- @playwright/test (v1.40.0)
- @types/node (v20.10.0)

2. Install Playwright browsers:
```bash
npx playwright install
```

## Running Tests

### Run all tests
```bash
npm test
```

### Run tests in UI mode (recommended for debugging)
```bash
npm run test:ui
```

### Run tests in headed mode (visible browser)
```bash
npm run test:headed
```

### Run tests in debug mode
```bash
npm run test:debug
```

### Run specific test file
```bash
npx playwright test tests/demowebshop-books-menu.spec.ts
```

### Run tests matching a pattern
```bash
npx playwright test --grep "TC-010"
```

### View test report
```bash
npm run test:report
```

## Test Configuration

The Playwright configuration is defined in `playwright.config.ts`:

- **Base URL**: https://demowebshop.tricentis.com
- **Test Directory**: ./tests
- **Reporters**: HTML report
- **Screenshots**: Captured on test failure
- **Trace**: Recorded on first retry
- **Browsers**: Chromium, Firefox, WebKit

## Parallel Execution

Tests run in parallel by default (across different workers). You can configure this in `playwright.config.ts`:

```typescript
fullyParallel: true  // Run all tests in parallel
workers: 1           // Run tests serially (for single worker)
```

## Debugging

### Debug a specific test
```bash
npx playwright test tests/demowebshop-books-menu.spec.ts --debug
```

### Run with verbose output
```bash
npx playwright test --verbose
```

### Check trace files (from failed tests)
```bash
npx playwright show-trace path/to/trace.zip
```

## Test Structure

Each test follows this pattern:

1. **Setup**: Navigate to page and wait for loading
2. **Action**: Perform user action (click, fill, etc.)
3. **Assert**: Verify expected outcome

Example:
```typescript
test('TC-010: Add single book to cart', async ({ page }) => {
  // Setup
  await page.goto('/books');
  await page.waitForLoadState('networkidle');

  // Action
  const button = page.locator('button:has-text("Add to cart")').first();
  await button.click();

  // Assert
  expect(page.url()).toContain('books');
});
```

## Locators Used

The tests use the following locator strategies:

- **Text selectors**: `page.locator('button:has-text("Add to cart")')`
- **Class selectors**: `page.locator('[class*="product"]')`
- **Attribute selectors**: `page.locator('input[type="search"]')`
- **Composite selectors**: `page.locator('nav a').filter({hasText: /Books/i})`

## Expected Behaviors

### Menu Navigation
- All main menu items are visible and clickable
- Current page menu item is highlighted
- Navigation updates page content

### Product Display
- Books page loads with product list
- Each product has Add to Cart button
- Product prices are displayed

### Cart Operations
- Add to Cart updates cart counter
- Multiple items can be added
- Cart page displays all added items
- Items can be removed from cart

### Checkout
- Checkout button available on cart page
- Checkout page loads successfully
- Login/Guest options are available

## Troubleshooting

### Tests timeout
- Increase timeout in playwright.config.ts
- Check internet connection
- Verify DemoWebshop site is accessible

### Selectors not finding elements
- The site structure might have changed
- Run tests in UI mode to inspect current selectors
- Update selector patterns as needed

### Cart not persisting
- Clear browser storage if testing locally
- Cart should persist via cookies or session

## Best Practices

1. **Use explicit waits**: Always wait for page load or element visibility
2. **Use meaningful assertions**: Verify what matters for the business logic
3. **Keep tests independent**: Each test should be able to run alone
4. **Use data-testid**: Consider adding test IDs to the application for reliability

## Notes

- Tests run against the live DemoWebshop site
- No test data is persisted (separate account per test run)
- Tests may fail if DemoWebshop site is down or structure changes
- Some tests use `.catch(() => false)` to handle optional UI elements

## CI/CD Integration

For continuous integration, use:
```bash
CI=true npm test
```

This enables:
- Automatic test retry on failure
- Strict test-only mode
- Single worker execution

## Support

For issues or questions about the tests:
1. Check the test comments for expected behavior
2. Run in UI mode to inspect actions
3. Review Playwright documentation: https://playwright.dev
4. Check DemoWebshop structure for any changes
