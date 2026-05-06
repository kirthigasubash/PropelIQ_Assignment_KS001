import { test, expect } from '@playwright/test';

// simple test to open Google and verify the title

test('open google homepage', async ({ page }) => {
  await page.goto('https://www.google.com');
  await expect(page).toHaveTitle(/Google/);
});
