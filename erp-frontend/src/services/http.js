import { ApiError } from '../utils/errors';
import { session } from '../utils/session';
import * as authService from './authService';

// One refresh at a time: concurrent 401s share the same refresh promise.
let refreshing = null;

function tryRefresh() {
  const refreshToken = session.getRefreshToken();
  if (!refreshToken) return Promise.resolve(false);
  refreshing ??= authService.refresh(refreshToken)
    .then((tokens) => { session.save(tokens); return true; })
    .catch(() => false)
    .finally(() => { refreshing = null; });
  return refreshing;
}

async function request(method, path, body, retried = false) {
  // Refresh proactively when the access token is about to expire.
  if (!retried && session.getAccessToken() && session.isExpired() && await tryRefresh()) {
    // token refreshed; fall through with the new token
  }

  const headers = { 'Content-Type': 'application/json' };
  const token = session.getAccessToken();
  if (token) headers.Authorization = `Bearer ${token}`;

  const res = await fetch(`/api${path}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  });

  if (res.status === 401 && !retried && await tryRefresh()) {
    return request(method, path, body, true);
  }
  if (res.status === 401) {
    session.clear();
    window.dispatchEvent(new Event('erp:session-expired'));
  }
  if (!res.ok) {
    let data = null;
    try { data = await res.json(); } catch { /* empty body */ }
    throw new ApiError(res.status, data);
  }
  return res.status === 204 ? null : res.json();
}

/** Thin HTTP client used by every service module. */
export const http = {
  get: (path) => request('GET', path),
  post: (path, body) => request('POST', path, body),
  put: (path, body) => request('PUT', path, body),
  del: (path) => request('DELETE', path),
};