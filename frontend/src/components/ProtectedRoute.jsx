import { getAuthToken, hasAnyRole } from '../utils/auth';

export default function ProtectedRoute({ children, roles }) {
  const token = getAuthToken();

  if (!token || !hasAnyRole(token, roles)) {
    window.location.replace('/login');
    return null;
  }

  return children;
}
