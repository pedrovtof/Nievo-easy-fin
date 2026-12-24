import { afterEach, describe, it } from 'node:test';
import assert from 'node:assert/strict';
import { getEnv, isMockEnabled } from './env.js';

const originalWindow = globalThis.window;

afterEach(() => {
  if (originalWindow === undefined) {
    delete globalThis.window;
  } else {
    globalThis.window = originalWindow;
  }
});

describe('runtime env config helper', () => {
  it('returns the fallback when window.__ENV__ is absent', () => {
    delete globalThis.window;
    assert.equal(getEnv('VITE_BASE_AUTH_URL', 'http://localhost:5090'), 'http://localhost:5090');
  });

  it('prefers non-empty window.__ENV__ values over fallbacks', () => {
    globalThis.window = {
      __ENV__: {
        VITE_BASE_AUTH_URL: 'http://localhost:8000/auth',
        VITE_BASE_CORE_URL: 'http://localhost:8000/core',
        VITE_BASE_ANALYTICS_URL: 'http://localhost:8000/analytics',
      },
    };

    assert.equal(getEnv('VITE_BASE_AUTH_URL', 'http://localhost:5090'), 'http://localhost:8000/auth');
    assert.equal(getEnv('VITE_BASE_CORE_URL', 'http://localhost:5203'), 'http://localhost:8000/core');
    assert.equal(getEnv('VITE_BASE_ANALYTICS_URL', 'http://localhost:5204'), 'http://localhost:8000/analytics');
  });

  it('falls back when window.__ENV__ contains an empty string', () => {
    globalThis.window = {
      __ENV__: {
        VITE_BASE_AUTH_URL: '   ',
      },
    };

    assert.equal(getEnv('VITE_BASE_AUTH_URL', 'http://localhost:5090'), 'http://localhost:5090');
  });

  it('evaluates isMockEnabled from runtime VITE_USE_MOCK', () => {
    globalThis.window = { __ENV__: { VITE_USE_MOCK: 'true' } };
    assert.equal(isMockEnabled(), true);

    globalThis.window = { __ENV__: { VITE_USE_MOCK: 'false' } };
    assert.equal(isMockEnabled(), false);
  });
});
