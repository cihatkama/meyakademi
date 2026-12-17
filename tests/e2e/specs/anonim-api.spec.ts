import { expect, test } from '@playwright/test';

// İskelette modül uç noktası yoktur: her /api yolu varsayılan ret kuralına düşer.
const requests = [
  { method: 'GET', path: '/api/v1/identity/me' },
  { method: 'GET', path: '/api/v1/students' },
  { method: 'POST', path: '/api/v1/students' },
  { method: 'GET', path: '/api' },
];

test.describe('Anonim API erişimi', { tag: ['@K3'] }, () => {
  for (const { method, path } of requests) {
    test(`${method} ${path} 401 döner ve SPA'ya dönüşmez`, async ({ request }) => {
      const response = await request.fetch(path, { method, maxRedirects: 0 });

      expect(response.status()).toBe(401);
      expect(response.headers()['content-type']).toContain('application/problem+json');
      expect(response.headers()['cache-control']).toBe('no-store');
      expect(response.headers()['set-cookie']).toBeUndefined();
      expect(await response.json()).toMatchObject({ status: 401 });
    });
  }
});
