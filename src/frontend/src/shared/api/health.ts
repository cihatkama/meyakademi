export type Readiness = 'ready' | 'not-ready' | 'unreachable';

/** /health/ready düz metin döner: Healthy, Degraded (200) veya Unhealthy (503). */
export async function getReadiness(signal?: AbortSignal): Promise<Readiness> {
  try {
    const response = await fetch('/health/ready', { cache: 'no-store', signal: signal ?? null });
    const body = (await response.text()).trim();
    if (response.status === 200 && (body === 'Healthy' || body === 'Degraded')) return 'ready';
    if (response.status === 503 && body === 'Unhealthy') return 'not-ready';
    return 'unreachable';
  } catch {
    return 'unreachable';
  }
}
