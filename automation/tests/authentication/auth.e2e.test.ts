import { test, expect } from '@playwright/test';
import { TEST_ROLES } from '../../config/test-roles';

test.describe('Lamp of Wisdom™ Autonomous Multi-Role Authentication Tests', () => {
  for (const [key, account] of Object.entries(TEST_ROLES)) {
    test(`Verify login and role redirection for ${account.role} (${account.email})`, async ({ page }) => {
      await page.goto('/login');

      // Fill login form
      await page.fill('input[type="email"]', account.email);
      await page.fill('input[type="password"]', account.password);
      await page.click('button[type="submit"]');

      // Verify redirection to expected dashboard
      await page.waitForURL(`**${account.expectedDashboardRoute}`, { timeout: 10000 });
      expect(page.url()).toContain(account.expectedDashboardRoute);
    });
  }
});
