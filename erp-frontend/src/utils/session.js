const KEY = 'erp.session';

/** Token persistence, shared by the auth slice and the HTTP layer (no Redux import,
 * so services stay independent of the store). */
export const session = {
  read() {
    try {
      return JSON.parse(localStorage.getItem(KEY)) ?? null;
    } catch {
      return null;
    }
  },
  save(tokens) {
    localStorage.setItem(KEY, JSON.stringify({ ...tokens, expiresAt: Date.now() + tokens.expiresIn * 1000 }));
  },
  clear() {
    localStorage.removeItem(KEY);
  },
  getAccessToken() {
    return this.read()?.accessToken ?? null;
  },
  getRefreshToken() {
    return this.read()?.refreshToken ?? null;
  },
  isExpired() {
    const expiresAt = this.read()?.expiresAt;
    return !expiresAt || expiresAt < Date.now() + 30_000;
  },
};