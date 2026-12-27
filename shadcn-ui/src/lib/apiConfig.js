export const STAGING_API_BASE_URL = 'https://lamp-wisdom-backend-staging.up.railway.app';

function environmentForHost(hostname) {
  const host = hostname?.toLowerCase();
  if (host === 'lampofwisdom.com' || host === 'www.lampofwisdom.com') {
    return 'production';
  }
  if (host === 'lamp-wisdom-frontend-staging.up.railway.app') {
    return 'staging';
  }
  return null;
}

function getEnvironmentKind(environment) {
  if (environment === 'staging') {
    return 'staging';
  }
  if (environment === 'production' || environment?.startsWith('production-')) {
    return 'production';
  }
  return null;
}

function invalidConfiguration(message) {
  return { baseUrl: null, error: message };
}

/**
 * @param {{isDevelopment?: boolean, environment?: string, apiBaseUrl?: string, pageHost?: string}} options
 * @returns {{baseUrl: string | null, error: string | null}}
 */
export function resolveApiConfiguration({
  isDevelopment = false,
  environment,
  apiBaseUrl,
  pageHost
}) {
  const configuredBaseUrl = apiBaseUrl?.trim().replace(/\/+$/, '');
  if (isDevelopment) {
    return {
      baseUrl: configuredBaseUrl || 'http://127.0.0.1:8080',
      error: null
    };
  }

  const environmentKind = getEnvironmentKind(environment);
  if (!environmentKind) {
    return invalidConfiguration(
      'The API environment is not configured. Set the Railway environment explicitly; production never falls back to staging.'
    );
  }

  const hostKind = environmentForHost(pageHost);
  if (hostKind && hostKind !== environmentKind) {
    return invalidConfiguration(
      `This ${hostKind} domain is being served by the ${environmentKind} frontend environment. API requests are disabled until the matching Railway environment is deployed.`
    );
  }

  if (environmentKind === 'staging') {
    const stagingBaseUrl = configuredBaseUrl || STAGING_API_BASE_URL;
    try {
      const parsed = new URL(stagingBaseUrl);
      if (
        parsed.protocol !== 'https:' ||
        parsed.hostname !== 'lamp-wisdom-backend-staging.up.railway.app' ||
        parsed.username ||
        parsed.password
      ) {
        return invalidConfiguration(
          'The staging frontend must use the verified staging backend endpoint.'
        );
      }
    } catch {
      return invalidConfiguration('The staging API URL is invalid.');
    }
    return { baseUrl: stagingBaseUrl, error: null };
  }

  if (!configuredBaseUrl) {
    return invalidConfiguration(
      'The production API endpoint is not configured. Set VITE_API_BASE_URL to a verified HTTPS production API endpoint.'
    );
  }

  try {
    const parsed = new URL(configuredBaseUrl);
    if (
      parsed.protocol !== 'https:' ||
      parsed.username ||
      parsed.password ||
      parsed.hostname.includes('staging')
    ) {
      return invalidConfiguration(
        'The production API endpoint must be HTTPS and must not point to staging.'
      );
    }
  } catch {
    return invalidConfiguration('The production API URL is invalid.');
  }

  return { baseUrl: configuredBaseUrl, error: null };
}
