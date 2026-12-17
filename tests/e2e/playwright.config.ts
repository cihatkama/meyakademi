import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { defineConfig, devices } from '@playwright/test';
import { databaseConnection, freePort, unreachableDatabaseConnection } from './support/environment';

// Yayımlanmış Host (deploy/pipeline/Test-E2E.ps1 üretir): API ve SPA aynı kökten.
const app = fileURLToPath(new URL('./.publish', import.meta.url));
if (!existsSync(`${app}/MeyAkademi.Host.dll`) || !existsSync(`${app}/wwwroot/index.html`)) {
  throw new Error('Yayın çıktısı yok. Önce: deploy/pipeline/ci.ps1 -Step E2E');
}

const port = await freePort('E2E_APP_PORT');
const noDbPort = await freePort('E2E_APP_NODB_PORT');
const baseURL = `http://127.0.0.1:${port}`;
process.env.E2E_NODB_URL = `http://127.0.0.1:${noDbPort}`;

// Tarayıcı indirilmez; makinede kurulu olan kullanılır.
const channel = process.env.E2E_BROWSER_CHANNEL || 'msedge';

function host(url: string, connection: string) {
  return {
    command: 'dotnet MeyAkademi.Host.dll',
    cwd: app,
    url: `${url}/health/live`,
    reuseExistingServer: false,
    timeout: 60_000,
    env: {
      ASPNETCORE_ENVIRONMENT: 'Production',
      ASPNETCORE_URLS: url,
      ConnectionStrings__Default: connection,
    },
  };
}

export default defineConfig({
  testDir: './specs',
  fullyParallel: true,
  // Kararsız test gizlenmez (test stratejisi Bölüm 7).
  retries: 0,
  forbidOnly: true,
  reporter: [['list'], ['html', { open: 'never' }]],
  use: {
    baseURL,
    channel,
    locale: 'tr-TR',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },
  projects: [
    // Telefona özgü testler masaüstünde hiç listelenmez (atlanan test olmaz).
    { name: 'masaustu', testIgnore: '**/telefon.spec.ts', use: { ...devices['Desktop Edge'], channel } },
    {
      name: 'telefon',
      // 360 px: test stratejisi Bölüm 2.
      use: { viewport: { width: 360, height: 740 }, deviceScaleFactor: 3, isMobile: true, hasTouch: true, channel },
    },
  ],
  webServer: [host(baseURL, databaseConnection()), host(process.env.E2E_NODB_URL, unreachableDatabaseConnection())],
});
