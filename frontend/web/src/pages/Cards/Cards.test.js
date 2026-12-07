import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  formatCardDateForInput,
  isFutureCardDate,
  validateEditCardForm,
  buildPutUserCardPayload,
} from './helpers.js';
import { setupMockAdapter } from '../../services/mockData.js';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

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

test('Cards API service exposes updateUserCard calling PUT /api/public/v1/User/bank-card', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const updateUserCard\s*=/);
  assert.match(apiSource, /coreApi\.put\(['"]\/api\/public\/v1\/User\/bank-card['"],\s*data\)/);
});

test('Cards helpers validate future expiration dates, nickname bounds, and build exact PUT payload', () => {
  const refDate = new Date('2026-06-15T12:00:00Z');

  assert.equal(formatCardDateForInput('2029-12-31T00:00:00Z'), '2029-12-31');
  assert.equal(isFutureCardDate('2026-06-15', refDate), false);
  assert.equal(isFutureCardDate('2026-06-14', refDate), false);
  assert.equal(isFutureCardDate('2026-06-16', refDate), true);

  assert.ok(validateEditCardForm({ nickname: '', expire_at: '2029-12-31' }, refDate));
  assert.ok(validateEditCardForm({ nickname: 'a'.repeat(151), expire_at: '2029-12-31' }, refDate));
  assert.ok(validateEditCardForm({ nickname: 'Travel Card', expire_at: '2026-06-15' }, refDate));
  assert.equal(validateEditCardForm({ nickname: 'Travel Card', expire_at: '2029-12-31' }, refDate), null);

  assert.deepEqual(
    buildPutUserCardPayload(
      { user_bank_card_id: 2 },
      { nickname: '  Virtual Card Updated  ', expire_at: '2030-08-20' }
    ),
    {
      id: 2,
      nickname: 'Virtual Card Updated',
      expire_at: '2030-08-20T23:59:59.000Z',
    }
  );
});

test('Cards View integrates EntityEditModal (without onDelete), Edit trigger, and NotificationPopup', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  assert.match(viewSource, /import EntityEditModal/);
  assert.match(viewSource, /import NotificationPopup/);
  assert.match(viewSource, /entityLabel="Card"/);
  assert.match(viewSource, /onOpenEditModal\(card\)/);
  assert.match(viewSource, /<NotificationPopup[\s\S]*?notification=\{notification\}/);
  assert.doesNotMatch(viewSource, /\bonDelete\s*=/);
});

test('Mock interceptor supports PUT /api/public/v1/User/bank-card and enforces future expiration date', async () => {
  const client = createMockClient();

  const updateRes = await client.request({
    method: 'put',
    url: '/api/public/v1/User/bank-card',
    data: { id: 1, nickname: 'Black Travel Card', expire_at: '2031-11-30T23:59:59.000Z' },
  });
  assert.equal(updateRes.status, 200);
  assert.equal(updateRes.data.success, true);
  assert.equal(updateRes.data.data.code, 200);

  const pastRes = await client.request({
    method: 'put',
    url: '/api/public/v1/User/bank-card',
    data: { id: 1, nickname: 'Expired Card', expire_at: '2020-01-01T23:59:59.000Z' },
  });
  assert.equal(pastRes.status, 400);
  assert.equal(pastRes.data.error, true);
});
