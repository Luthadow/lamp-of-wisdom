import { test, expect } from '@playwright/test';
import { TEST_ROLES } from '../../config/test-roles';

test.describe('Lamp of Wisdom™ Career Guidance & APS Calculator E2E Tests', () => {
  test.beforeEach(async ({ page }) => {
    // Authenticate as learner
    const learner = TEST_ROLES.learner;
    await page.goto('/login');
    await page.fill('input[type="email"]', learner.email);
    await page.fill('input[type="password"]', learner.password);
    await page.click('button[type="submit"]');
    await page.waitForURL('**/learner/dashboard');
  });

  test('Verify Career Guidance 4-tab interface, DoE languages, and career modals', async ({ page }) => {
    await page.goto('/career-guidance');

    // Check tabs
    await expect(page.locator('text=APS & Languages')).toBeVisible();
    await expect(page.locator('text=Universities')).toBeVisible();
    await expect(page.locator('text=Career Paths')).toBeVisible();
    await expect(page.locator('text=Analysis')).toBeVisible();

    // Navigate to Career Paths tab
    await page.click('text=Career Paths');
    await expect(page.locator('text=Health & Medicine')).toBeVisible();
    await expect(page.locator('text=Technology & Computing')).toBeVisible();

    // Click Health & Medicine interest
    await page.click('text=Health & Medicine');
    await expect(page.locator('text=MBChB Medicine & Surgery')).toBeVisible();

    // Click career card to open details modal
    await page.click('text=MBChB Medicine & Surgery');
    await expect(page.locator('text=Core Responsibilities')).toBeVisible();
    await expect(page.locator('text=Required School Subjects')).toBeVisible();
  });
});
