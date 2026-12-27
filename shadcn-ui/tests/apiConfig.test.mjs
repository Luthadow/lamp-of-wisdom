import assert from 'node:assert/strict';
import test from 'node:test';
import {
  resolveApiConfiguration,
  STAGING_API_BASE_URL
} from '../src/lib/apiConfig.js';

test('development retains its localhost default', () => {
  assert.deepEqual(resolveApiConfiguration({ isDevelopment: true }), {
    baseUrl: 'http://127.0.0.1:8080',
    error: null
  });
});

test('staging defaults only to the verified staging endpoint', () => {
  assert.deepEqual(resolveApiConfiguration({
    environment: 'staging',
    pageHost: 'lamp-wisdom-frontend-staging.up.railway.app'
  }), {
    baseUrl: STAGING_API_BASE_URL,
    error: null
  });
});

test('production fails explicitly when its API URL is missing', () => {
  const result = resolveApiConfiguration({
    environment: 'production',
    pageHost: 'lampofwisdom.com'
  });
  assert.equal(result.baseUrl, null);
  assert.match(result.error, /VITE_API_BASE_URL/);
});

test('production cannot use the staging backend', () => {
  const result = resolveApiConfiguration({
    environment: 'production',
    apiBaseUrl: STAGING_API_BASE_URL,
    pageHost: 'lampofwisdom.com'
  });
  assert.equal(result.baseUrl, null);
  assert.match(result.error, /must not point to staging/i);
});

test('production website fails closed when served by a staging Railway environment', () => {
  const result = resolveApiConfiguration({
    environment: 'staging',
    pageHost: 'www.lampofwisdom.com'
  });
  assert.equal(result.baseUrl, null);
  assert.match(result.error, /production domain is being served by the staging/i);
});

test('staging rejects an unverified or production API URL', () => {
  const result = resolveApiConfiguration({
    environment: 'staging',
    apiBaseUrl: 'https://api.lampofwisdom.com',
    pageHost: 'lamp-wisdom-frontend-staging.up.railway.app'
  });
  assert.equal(result.baseUrl, null);
  assert.match(result.error, /verified staging backend/i);
});

test('production accepts only an explicit secure non-staging URL', () => {
  assert.deepEqual(resolveApiConfiguration({
    environment: 'production',
    apiBaseUrl: 'https://api.lampofwisdom.com/',
    pageHost: 'lampofwisdom.com'
  }), {
    baseUrl: 'https://api.lampofwisdom.com',
    error: null
  });
});
