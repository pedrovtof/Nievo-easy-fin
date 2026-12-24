const BUILD_ENV = {
  VITE_GOOGLE_CLIENT_ID: import.meta.env?.VITE_GOOGLE_CLIENT_ID,
  VITE_BASE_AUTH_URL: import.meta.env?.VITE_BASE_AUTH_URL,
  VITE_API_AUTH_URL: import.meta.env?.VITE_API_AUTH_URL,
  VITE_API_BASE_URL: import.meta.env?.VITE_API_BASE_URL,
  VITE_BASE_CORE_URL: import.meta.env?.VITE_BASE_CORE_URL,
  VITE_API_CORE_URL: import.meta.env?.VITE_API_CORE_URL,
  VITE_BASE_ANALYTICS_URL: import.meta.env?.VITE_BASE_ANALYTICS_URL,
  VITE_API_ANALYTICS_URL: import.meta.env?.VITE_API_ANALYTICS_URL,
  VITE_TIMEOUT_API: import.meta.env?.VITE_TIMEOUT_API,
  VITE_USE_MOCK: import.meta.env?.VITE_USE_MOCK,
};

/**
 * Resolves a frontend environment variable with runtime-first precedence.
 * Checks window.__ENV__ (injected at container startup) before Vite build-time
 * values, and falls back to the provided default when missing or empty.
 *
 * @param {string} key - Environment variable name (for example, VITE_BASE_AUTH_URL).
 * @param {string} [fallback=''] - Default value used when no non-empty value is found.
 * @returns {string} The resolved environment variable value.
 */
export const getEnv = (key, fallback = '') => {
  const runtimeValue =
    typeof window !== 'undefined' && window.__ENV__ ? window.__ENV__[key] : undefined;

  if (runtimeValue !== undefined && runtimeValue !== null && String(runtimeValue).trim() !== '') {
    return String(runtimeValue);
  }

  const buildValue = BUILD_ENV[key];
  if (buildValue !== undefined && buildValue !== null && String(buildValue).trim() !== '') {
    return String(buildValue);
  }

  return fallback;
};

/**
 * Reports whether the in-memory mock data adapter is enabled.
 *
 * @returns {boolean} True when VITE_USE_MOCK resolves to "true".
 */
export const isMockEnabled = () => getEnv('VITE_USE_MOCK', 'false') === 'true';
