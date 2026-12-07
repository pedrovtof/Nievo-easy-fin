import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  resolveUserBankId,
  validateBankNickname,
  buildPutUserBankPayload,
} from './helpers.js';
import { setupMockAdapter } from '../../services/mockData.js';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Helper to create a minimal Axios-like mock client for testing mockData.js handlers.
 */
const createMockClient = () => {
  let reqHandler;
  let resErrorHandler;
  const client = {
    interceptors: {
      request: { use: (fn) => { reqHandler = fn; } },
      response: { use: (_ok, errFn) => { resErrorHandler = errFn; } },
    },
    async request(config) {
      try {
        return await reqHandler(config);
      } catch (err) {
        return resErrorHandler(err);
      }
    },
  };
  setupMockAdapter(client, { forceMock: true });
  return client;
};

test('Banks API service exposes updateUserBank calling PUT /api/public/v1/User/banks', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const updateUserBank\s*=/);
  assert.match(apiSource, /coreApi\.put\(['"]\/api\/public\/v1\/User\/banks['"],\s*data\)/);
});

test('Banks helpers resolve bank_id directly or via catalog fallback and validate nickname length', () => {
  const catalog = [
    { bank_id: 1, name: 'Itaú Unibanco' },
    { bank_id: 2, name: 'Nubank' },
  ];

  assert.equal(resolveUserBankId({ bank_id: 2, name: 'Nubank' }, catalog), 2);
  assert.equal(resolveUserBankId({ name: 'itaú unibanco' }, catalog), 1);
  assert.equal(resolveUserBankId({ name: 'Unknown Bank' }, catalog), null);

  assert.ok(validateBankNickname('   '));
  assert.ok(validateBankNickname('a'.repeat(151)));
  assert.equal(validateBankNickname('Family Checking'), null);

  assert.deepEqual(
    buildPutUserBankPayload({ name: 'Nubank' }, { nickname: '  Daily Savings  ' }, catalog),
    { bank_id: 2, nickname: 'Daily Savings' }
  );
});

test('Banks View integrates EntityEditModal (without onDelete), Edit trigger, and NotificationPopup', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  assert.match(viewSource, /import EntityEditModal/);
  assert.match(viewSource, /import NotificationPopup/);
  assert.match(viewSource, /entityLabel="Bank"/);
  assert.match(viewSource, /onOpenEditModal\(bank\)/);
  assert.match(viewSource, /<NotificationPopup[\s\S]*?notification=\{notification\}/);
  assert.doesNotMatch(viewSource, /\bonDelete\s*=/);
});

test('Mock interceptor supports PUT /api/public/v1/User/banks and returns code/message confirmation', async () => {
  const client = createMockClient();

  const updateRes = await client.request({
    method: 'put',
    url: '/api/public/v1/User/banks',
    data: { bank_id: 1, nickname: 'Household Primary Checking' },
  });
  assert.equal(updateRes.status, 200);
  assert.equal(updateRes.data.success, true);
  assert.equal(updateRes.data.data.code, 200);
  assert.ok(updateRes.data.data.message);

  const listRes = await client.request({ method: 'get', url: '/api/public/v1/User/banks' });
  const updated = listRes.data.data.find((b) => b.bank_id === 1);
  assert.equal(updated.nick_name, 'Household Primary Checking');

  const notFoundRes = await client.request({
    method: 'put',
    url: '/api/public/v1/User/banks',
    data: { bank_id: 9999, nickname: 'Ghost Bank' },
  });
  assert.equal(notFoundRes.status, 404);
  assert.equal(notFoundRes.data.error, true);
});
