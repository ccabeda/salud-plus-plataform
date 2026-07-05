const roleClaim = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

export { getAuthToken } from '../services/authStorageService';

export const decodeToken = (token) => {
  if (!token) {
    return null;
  }

  try {
    const payload = token.split('.')[1];
    const normalizedPayload = payload.replace(/-/g, '+').replace(/_/g, '/');
    const decodedPayload = atob(normalizedPayload.padEnd(Math.ceil(normalizedPayload.length / 4) * 4, '='));

    return JSON.parse(decodedPayload);
  } catch {
    return null;
  }
};

export const getTokenRoles = (token) => {
  const decodedToken = decodeToken(token);
  const roles = decodedToken?.[roleClaim] ?? decodedToken?.role ?? decodedToken?.roles ?? [];

  return Array.isArray(roles) ? roles : [roles];
};

export const hasAnyRole = (token, allowedRoles) => {
  const roles = getTokenRoles(token);
  return allowedRoles.some(role => roles.includes(role));
};

export const getHomePathForToken = (token) => {
  if (hasAnyRole(token, ['Admin', 'Administrator'])) {
    return '/admin';
  }

  if (hasAnyRole(token, ['Secretary'])) {
    return '/secretary';
  }

  if (hasAnyRole(token, ['Professional'])) {
    return '/doctor';
  }

  return '/user';
};
