/** Decodes the JWT payload (no verification: the API validates every token). */
export function decodeJwt(token) {
  try {
    const payload = token.split('.')[1];
    return JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')));
  } catch {
    return null;
  }
}

export function userFromToken(token) {
  const payload = decodeJwt(token);
  if (!payload) return null;
  return {
    id: payload.sub,
    username: payload.preferred_username,
    name: payload.name ?? payload.preferred_username,
    roles: payload.realm_access?.roles ?? [],
  };
}

export const hasRole = (user, ...roles) => roles.some((r) => user?.roles?.includes(r));