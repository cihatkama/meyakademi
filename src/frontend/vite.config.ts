import { defineConfig } from 'vitest/config';

// Geliştirmede Host http://localhost:5080 adresindedir; tarayıcı tek kök görür (CORS yok).
const host = 'http://localhost:5080';

export default defineConfig({
  resolve: { tsconfigPaths: true },
  server: { proxy: { '/api': host, '/health': host } },
  // Host CSP'si "data:" kaynaklarına izin vermez; küçük dosyalar gömülmez.
  build: { assetsInlineLimit: 0 },
  test: { include: ['src/**/*.test.{ts,tsx}'] },
});
