/** Sunucunun ProblemDetails hata yanıtı (ADR-008). */
export class ApiError extends Error {
  constructor(
    readonly status: number,
    readonly code: string | undefined,
    readonly title: string | undefined,
    readonly traceId: string | undefined,
  ) {
    super(title ?? `HTTP ${status}`);
    this.name = 'ApiError';
  }
}

const text = (value: unknown) => (typeof value === 'string' ? value : undefined);

export async function toApiError(response: Response): Promise<ApiError> {
  const body: unknown = await response.json().catch(() => undefined);
  const problem = typeof body === 'object' && body !== null ? (body as Record<string, unknown>) : {};
  return new ApiError(response.status, text(problem.code), text(problem.title), text(problem.traceId));
}

/**
 * Aynı kökten istek; oturum çerezi tarayıcı tarafından eklenir.
 * Uç nokta tipleri sözleşmeden üretilecek istemciyle gelecek; değiştiren isteklerin antiforgery başlığı A4.1'dedir.
 */
export async function apiFetch(path: string, init?: RequestInit): Promise<Response> {
  const response = await fetch(path, { ...init, credentials: 'same-origin' });
  if (!response.ok) throw await toApiError(response);
  return response;
}
