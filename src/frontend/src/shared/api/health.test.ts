import { afterEach, describe, expect, it, vi } from 'vitest';
import { getReadiness } from './health';

afterEach(() => {
  vi.unstubAllGlobals();
});

describe('getReadiness', () => {
  it.each([
    [200, 'Healthy', 'ready'],
    [200, 'Degraded', 'ready'],
    [503, 'Unhealthy', 'not-ready'],
    [502, '', 'unreachable'],
    [200, '<!doctype html>', 'unreachable'],
  ])('%i "%s" yanıtı %s sayılır', async (status, body, expected) => {
    const fetchMock = vi.fn(() => Promise.resolve(new Response(body, { status })));
    vi.stubGlobal('fetch', fetchMock);

    expect(await getReadiness()).toBe(expected);
    expect(fetchMock).toHaveBeenCalledWith('/health/ready', expect.anything());
  });

  it('ağ hatasında ulaşılamadı döner', async () => {
    vi.stubGlobal('fetch', () => Promise.reject(new TypeError('network')));

    expect(await getReadiness()).toBe('unreachable');
  });
});
