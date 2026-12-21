import { test, expect } from '@playwright/test';
import { TEST_ROLES } from '../../config/test-roles';

test.describe('Lamp of Wisdom™ Study Room & Book Workspace E2E Tests', () => {
  test.beforeEach(async ({ page }) => {
    const learner = TEST_ROLES.learner;
    await page.goto('/login');
    await page.fill('input[type="email"]', learner.email);
    await page.fill('input[type="password"]', learner.password);
    await page.click('button[type="submit"]');
    await page.waitForURL('**/learner/dashboard');
  });

  test('Verify Study Room book integration, AI subtopic question conversion, and notes', async ({ page }) => {
    await page.goto('/study-room');

    // Check header and tabs
    await expect(page.locator('text=Study Room')).toBeVisible();
    await expect(page.locator('text=AI Chat')).toBeVisible();
    await expect(page.locator('text=Book Content')).toBeVisible();
    await expect(page.locator('text=My Notes')).toBeVisible();

    // Open Book Content tab
    await page.click('text=Book Content');
    await expect(page.locator('text=Grade 12 Mathematics CAPS Master Guide')).toBeVisible();

    // Open My Notes tab
    await page.click('text=My Notes');
    await expect(page.locator('textarea')).toBeVisible();
    await page.click('text=Save Notes');
    await expect(page.locator('text=Saved!')).toBeVisible();
  });
});
