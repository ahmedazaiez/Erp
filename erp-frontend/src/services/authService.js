import { ApiError } from '../utils/errors';

async function post(path, body) {
  const res = await fetch(`/api/auth/${path}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });
  if (!res.ok) {
    let data = null;
    try { data = await res.json(); } catch { /* empty body */ }
    throw new ApiError(res.status, data);
  }
  return res.status === 204 ? null : res.json();
}

export const login = (username, password) => post('login', { username, password });
export const refresh = (refreshToken) => post('refresh', { refreshToken });
export const logout = (refreshToken) => post('logout', { refreshToken });