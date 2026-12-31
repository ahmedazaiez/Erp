export class ApiError extends Error {
  constructor(status, data) {
    super(data?.error ?? data?.title ?? 'Request failed.');
    this.status = status;
    this.data = data;
  }
}

/** Human-readable text from an ApiError, a rejected thunk payload, or ASP.NET validation. */
export const errorText = (e) =>
  e?.data?.error ??
  Object.values(e?.data?.errors ?? {})[0]?.[0] ??
  e?.data?.title ??
  (e?.status === 403 ? 'You are not allowed to do this.' : null) ??
  (typeof e === 'string' ? e : null) ??
  e?.message ??
  'Request failed.';