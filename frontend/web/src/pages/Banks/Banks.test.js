import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  resolveUserBankId,
  validateBankNickname,
  buildPutUserBankPayload,
  resolveDeleteBankName,
  buildDeleteUserBankParams,
} from './helpers.js';
import { setupMockAdapter, resetMockState } from '../../services/mockData.js';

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
  resetMockState();
});

test('Banks API service exposes deleteUserBank calling DELETE /api/public/v1/User/banks with bank_name query param', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const deleteUserBank\s*=/);
  assert.match(apiSource, /coreApi\.delete\(['"]\/api\/public\/v1\/User\/banks['"],\s*\{\s*params:\s*\{\s*bank_name:\s*bankName\s*\},?\s*\}\)/);
});

test('Banks delete helpers prefer bank.nick_name and fall back safely to bank.name', () => {
  assert.equal(resolveDeleteBankName({ nick_name: '  Main Checking Account  ', name: 'Itaú Unibanco' }), 'Main Checking Account');
  assert.equal(resolveDeleteBankName({ nick_name: '   ', name: 'Nubank' }), 'Nubank');
  assert.deepEqual(buildDeleteUserBankParams({ nick_name: 'Daily Reserve', name: 'Nubank' }), {
    bank_name: 'Daily Reserve',
  });
});

test('Banks View integrates trash icon and EntityDeleteModal with bank cascade explanation', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  assert.match(viewSource, /DeleteOutlineIcon/);
  assert.match(viewSource, /onOpenDeleteModal\(bank\)/);
  assert.match(viewSource, /<EntityDeleteModal[\s\S]*?description=\{t\('Banks\.deleteDescription'\)\}/);
});

test('Mock interceptor supports DELETE /api/public/v1/User/banks with cascading card inactivation and transaction cancellation', async () => {
  resetMockState();
  const client = createMockClient();

  const badReq = await client.request({
    method: 'delete',
    url: '/api/public/v1/User/banks',
    params: { bank_name: '' },
  });
  assert.equal(badReq.status, 400);

  const deleteRes = await client.request({
    method: 'delete',
    url: '/api/public/v1/User/banks',
    params: { bank_name: 'Main Checking Account' },
  });
  assert.equal(deleteRes.status, 200);
  assert.equal(deleteRes.data.success, true);
  assert.equal(deleteRes.data.data.code, 293);
  assert.equal(deleteRes.data.data.message, 'User bank account removed successfully.');

  // Bank removed from active banks list
  const banksRes = await client.request({ method: 'get', url: '/api/public/v1/User/banks' });
  assert.equal(banksRes.data.data.some((b) => b.nick_name === 'Main Checking Account'), false);

  // Linked Itaú card inactivated, Nubank card remains active
  const activeCardsRes = await client.request({
    method: 'get',
    url: '/api/public/v1/User/bank-card',
    params: { active: true },
  });
  assert.equal(activeCardsRes.data.data.items.some((c) => c.user_bank_card_id === 1), false);
  assert.equal(activeCardsRes.data.data.items.some((c) => c.user_bank_card_id === 2), true);

  // Linked transactions marked as Cancelado while Nubank transaction remains Pending
  const txRes = await client.request({ method: 'get', url: '/api/public/v1/Payment' });
  const tx1 = txRes.data.data.items.find((t) => t.id === 'a1b2c3d4-0001-4000-8000-000000000001');
  const tx2 = txRes.data.data.items.find((t) => t.id === 'a1b2c3d4-0002-4000-8000-000000000002');
  const tx3 = txRes.data.data.items.find((t) => t.id === 'a1b2c3d4-0003-4000-8000-000000000003');
  assert.equal(tx1.status, 'Cancelado');
  assert.equal(tx2.status, 'Cancelado');
  assert.equal(tx3.status, 'Pending');

  // Re-deleting already inactivated bank returns 404
  const secondDelete = await client.request({
    method: 'delete',
    url: '/api/public/v1/User/banks',
    params: { bank_name: 'Main Checking Account' },
  });
  assert.equal(secondDelete.status, 404);
  resetMockState();
});
