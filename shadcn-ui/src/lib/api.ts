const configuredApiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim();
const apiBaseUrl = (
  import.meta.env.DEV
    ? (configuredApiBaseUrl || 'http://127.0.0.1:8080')
    : (configuredApiBaseUrl || 'https://lamp-wisdom-backend-staging.up.railway.app')
).replace(/\/+$/, '');

export interface ApiAuthUser {
  id: string;
  name: string;
  email: string;
  role: string;
  grade?: string | null;
  school?: string | null;
  accountNumber?: string;
  activeRoleAssignmentId?: string;
  workspaces?: ApiWorkspace[];
}

export interface ApiWorkspace {
  assignmentId: string;
  roleCode: string;
  displayName: string;
  organisationId: string | null;
  organisationUnitId: string | null;
  requiresMfa: boolean;
}

export interface ApiAuthSession {
  accessToken: string;
  expiresAtUtc: string;
  user: ApiAuthUser;
}

let accessToken: string | null = null;
let refreshInFlight: Promise<ApiAuthSession | null> | null = null;

export function apiUrl(path: string): string {
  return `${apiBaseUrl}/${path.replace(/^\/+/, '')}`;
}

export function setApiAccessToken(token: string | null): void {
  accessToken = token;
}

export async function refreshApiSession(): Promise<ApiAuthSession | null> {
  if (!refreshInFlight) {
    refreshInFlight = fetch(apiUrl('/api/v1/auth/refresh'), {
      method: 'POST',
      credentials: 'include',
      headers: { Accept: 'application/json' }
    })
      .then(async (response) => {
        if (!response.ok) {
          accessToken = null;
          return null;
        }

        const session = (await response.json()) as ApiAuthSession;
        if (!session.accessToken || !session.user) {
          accessToken = null;
          throw new Error('The authentication service returned an invalid session.');
        }

        accessToken = session.accessToken;
        return session;
      })
      .finally(() => {
        refreshInFlight = null;
      });
  }

  return refreshInFlight;
}

export async function apiFetch(input: RequestInfo | URL, init: RequestInit = {}): Promise<Response> {
  const requestUrl = typeof input === 'string' ? input : input instanceof URL ? input.href : input.url;
  const isAuthRequest = requestUrl.includes('/api/v1/auth/');
  const send = () => {
    const headers = new Headers(input instanceof Request ? input.headers : undefined);
    new Headers(init.headers).forEach((value, key) => headers.set(key, value));
    if (accessToken) {
      headers.set('Authorization', `Bearer ${accessToken}`);
    }
    return fetch(input, { ...init, headers, credentials: 'include' });
  };

  const response = await send();
  if (response.status !== 401 || isAuthRequest) {
    return response;
  }

  const session = await refreshApiSession();
  return session ? send() : response;
}
