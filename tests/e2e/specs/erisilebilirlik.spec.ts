import { expect, test } from '@playwright/test';
import { expectNoAccessibilityViolations, readiness, recheckButton } from '../support/fixtures';

test.describe('Erişilebilirlik', { tag: ['@REQ-GNL-05'] }, () => {
  test('giriş ekranı, veri tabanı hazırken', async ({ page }) => {
    await page.goto('/');
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');

    await expect(page.locator('html')).toHaveAttribute('lang', 'tr');
    await expectNoAccessibilityViolations(page);
  });

  test('giriş ekranı, veri tabanı hazır değilken (hata rengi)', async ({ page }) => {
    await page.route('**/health/ready', (route) =>
      route.fulfill({ status: 503, contentType: 'text/plain', body: 'Unhealthy' }),
    );
    await page.goto('/');
    await expect(readiness(page)).toHaveAttribute('data-state', 'not-ready');

    await expectNoAccessibilityViolations(page);
  });

  test('sayfa bulunamadı ekranı', async ({ page }) => {
    await page.goto('/olmayan-sayfa');
    await expect(page.getByRole('heading', { level: 1, name: 'Sayfa bulunamadı' })).toBeVisible();

    await expectNoAccessibilityViolations(page);
  });

  test('klavyeyle atlama bağlantısına ve Yeniden denetle düğmesine ulaşılır', async ({ page }) => {
    await page.goto('/');
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');

    await page.keyboard.press('Tab');
    const skip = page.getByRole('link', { name: 'İçeriğe geç' });
    await expect(skip).toBeFocused();
    await expect(skip).toBeInViewport();

    // Form kapalı olduğu için sıradaki odak durağı düğmedir.
    await page.keyboard.press('Tab');
    await expect(recheckButton(page)).toBeFocused();
    const health = page.waitForResponse('**/health/ready');
    await page.keyboard.press('Enter');
    expect((await health).status()).toBe(200);
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');
  });
});
