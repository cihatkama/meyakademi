import { afterEach, describe, expect, it, vi } from 'vitest';
import { apiFetch } from './client';

afterEach(() => {
  vi.unstubAllGlobals();
});

describe('apiFetch', () => {
  it('ProblemDetails yanıtını ApiError yapar', async () => {
    const problem = { code: 'sample.item-not-found', title: 'Kayıt bulunamadı.', traceId: 'iz-1' };
    vi.stubGlobal('fetch', () => Promise.resolve(Response.json(problem, { status: 404 })));

    await expect(apiFetch('/api/v1/sample')).rejects.toMatchObject({ status: 404, ...problem });
  });

  it('gövdesiz hatada durum kodunu korur', async () => {
    vi.stubGlobal('fetch', () => Promise.resolve(new Response('', { status: 502 })));

    await expect(apiFetch('/api/v1/sample')).rejects.toMatchObject({ status: 502, code: undefined });
  });
});
