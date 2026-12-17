import { expect, test } from '@playwright/test';
import { readiness, recheckButton } from '../support/fixtures';

test.describe('Giriş ekranı', { tag: ['@K3'] }, () => {
  test('Host kökünden açılır ve veri tabanının hazır olduğunu gösterir', async ({ page, baseURL }) => {
    const errors: string[] = [];
    const origins = new Set<string>();
    page.on('console', (message) => {
      if (message.type() === 'error') errors.push(`${message.text()} [${message.location().url}]`);
    });
    page.on('pageerror', (error) => errors.push(error.message));
    page.on('request', (request) => origins.add(new URL(request.url()).origin));
    const health = page.waitForResponse('**/health/ready');

    const document = await page.goto('/');

    expect(document?.status()).toBe(200);
    expect(document?.headers()['content-security-policy']).toContain("default-src 'self'");
    await expect(page).toHaveTitle('Giriş · Mey Akademi');
    await expect(page.getByRole('heading', { level: 1, name: 'Giriş' })).toBeVisible();

    // Durum gerçek uç noktadan gelir; yanıt taklit edilmez.
    expect((await health).status()).toBe(200);
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');
    await expect(readiness(page)).toHaveText('Veri tabanı hazır.');

    // Tek kök ve CSP ihlali yok.
    expect([...origins]).toEqual([baseURL]);
    expect(errors).toEqual([]);
  });

  test('gerçek giriş gelene kadar form kapalıdır', async ({ page }) => {
    await page.goto('/');

    await expect(page.getByText('Giriş henüz kullanılamıyor.')).toBeVisible();
    await expect(page.getByLabel('Kullanıcı adı')).toBeDisabled();
    await expect(page.getByLabel('Parola')).toBeDisabled();
    await expect(page.getByRole('button', { name: 'Giriş', exact: true })).toBeDisabled();
  });

  test('bilinmeyen istemci yolu Host tarafından uygulama kabuğuyla karşılanır', async ({ page }) => {
    const document = await page.goto('/olmayan-sayfa');

    expect(document?.status()).toBe(200);
    await expect(page.getByRole('heading', { level: 1, name: 'Sayfa bulunamadı' })).toBeVisible();
    await page.getByRole('link', { name: 'Ana sayfaya dön' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'Giriş' })).toBeVisible();
  });

  test('veri tabanı erişilemiyorsa hazır değil der', async ({ page }) => {
    // İkinci Host örneği dinlenmeyen bir SQL adresine bağlıdır.
    await page.goto(process.env.E2E_NODB_URL!);

    // Sunucunun SQL bağlantı zaman aşımı 3 sn'dir.
    await expect(readiness(page)).toHaveAttribute('data-state', 'not-ready', { timeout: 20_000 });
    await expect(readiness(page)).toHaveText('Veri tabanı hazır değil.');
    await expect(recheckButton(page)).toBeEnabled();
  });
});

test.describe('Yeniden denetle', { tag: ['@K3'] }, () => {
  test('yeni istek gönderir, denetim sürerken kapalıdır ve yeni durumu gösterir', async ({ page }) => {
    let requests = 0;
    let release = () => {};
    const gate = new Promise<void>((resolve) => (release = resolve));
    // İlk yanıt taklit "hazır değil"; ikincisi test bırakana kadar tutulur ve gerçek sunucuya gider.
    await page.route('**/health/ready', async (route) => {
      requests += 1;
      if (requests === 1) {
        await route.fulfill({ status: 503, contentType: 'text/plain', body: 'Unhealthy' });
        return;
      }
      await gate;
      await route.continue();
    });
    // StrictMode yalnız geliştirme derlemesinde çift istek atar; yayın derlemesinde tek istek beklenir.
    await page.goto('/');
    await expect(readiness(page)).toHaveAttribute('data-state', 'not-ready');
    expect(requests).toBe(1);

    await recheckButton(page).click();

    await expect(readiness(page)).toHaveAttribute('data-state', 'checking');
    await expect(recheckButton(page)).toBeDisabled();
    release();
    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');
    await expect(recheckButton(page)).toBeEnabled();
    expect(requests).toBe(2);
  });

  test('sunucuya ulaşılamazsa durumu bilinmiyor gösterir, sonra toparlanır', async ({ page }) => {
    await page.route('**/health/ready', (route) => route.abort('connectionrefused'), { times: 1 });
    await page.goto('/');
    await expect(readiness(page)).toHaveAttribute('data-state', 'unreachable');

    await recheckButton(page).click();

    await expect(readiness(page)).toHaveAttribute('data-state', 'ready');
  });
});
