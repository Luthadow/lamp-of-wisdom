export interface ApiConfigurationOptions {
  isDevelopment?: boolean;
  environment?: string;
  apiBaseUrl?: string;
  pageHost?: string;
}

export interface ApiConfiguration {
  baseUrl: string | null;
  error: string | null;
}

export const STAGING_API_BASE_URL: string;
export function resolveApiConfiguration(options: ApiConfigurationOptions): ApiConfiguration;
