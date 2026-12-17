import { expect, test } from '@playwright/test';
import { readiness, recheckButton } from '../support/fixtures';

test.describe('Telefon genişliği', { tag: ['@REQ-GNL-05'] }, () => {

  test('giriş ekranı yatay kaydırmasız sığar ve dokunma hedefleri yeterlidir', async ({ page }) => {
    await page.goto('/');
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');

    expect(await page.evaluate(() => window.innerWidth)).toBe(360);
    expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(360);
    for (const element of [
      page.getByLabel('Kullanıcı adı'),
      page.getByLabel('Parola'),
      page.getByRole('button', { name: 'Giriş', exact: true }),
      recheckButton(page),
    ]) {
      await expect(element).toBeInViewport({ ratio: 1 });
      expect((await element.boundingBox())?.height).toBeGreaterThanOrEqual(44);
    }
  });

  test('Yeniden denetle dokunmayla çalışır', async ({ page }) => {
    await page.goto('/');
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');
    const health = page.waitForResponse('**/health/ready');

    await recheckButton(page).tap();

    expect((await health).status()).toBe(200);
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');
  });
});
