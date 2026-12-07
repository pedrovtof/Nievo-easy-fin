import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  mapTransactionToEditForm,
  buildPatchTransactionPayload,
  validateEditTransactionForm,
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

/**
 * Unit and integration test suite for Transactions module, Payment Situation API contract,
 * and partial transaction editing via PATCH /api/public/v1/Payment.
 */
test('Transactions API service exposes getTransactionSituations calling /api/public/v1/Payment/situation', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const getTransactionSituations\s*=/);
  assert.match(apiSource, /\/api\/public\/v1\/Payment\/situation/);
});

test('Transactions Controller (index.jsx) integrates situations metadata, filter, and creation payload', () => {
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');
  assert.match(controllerSource, /getTransactionSituations/);
  assert.match(controllerSource, /transaction_situation_id/);
  assert.match(controllerSource, /transaction_situation:\s*Number\(formData\.transaction_situation\)/);
});

test('Transactions View (View.jsx) renders Situation filter, Situation chip, and Situation form select', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  assert.match(viewSource, /label="Situation"/);
  assert.match(viewSource, /All Situations/);
  assert.match(viewSource, /tx\.situation/);
  assert.match(viewSource, /formData\.transaction_situation/);
});

test('Mock interceptor (mockData.js) supports /Payment/situation and filters/creates transactions with situation', () => {
  const mockSource = fs.readFileSync(
    path.join(__dirname, '../../services/mockData.js'),
    'utf-8'
  );
  assert.match(mockSource, /mockTransactionSituations/);
  assert.match(mockSource, /\/Payment\/situation/);
  assert.match(mockSource, /params\.transaction_situation_id/);
  assert.match(mockSource, /body\.transaction_situation/);
});

test('Transactions Controller (index.jsx) validates max 2 decimal places on creation and preserves financial decimal amount without integer rounding', () => {
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');
  assert.doesNotMatch(controllerSource, /Math\.round\(Number\(formData\.amount\)\)/);
  assert.match(controllerSource, /export const isValidTransactionAmountInput\s*=/);
  assert.match(controllerSource, /export const parseTransactionAmount\s*=/);
  assert.match(controllerSource, /amount:\s*parseTransactionAmount\(formData\.amount\)/);
  assert.match(controllerSource, /toFixed\(2\)/);
});

test('Transactions View (View.jsx) configures Amount input with step 0.01 and min 0.01 and formats multi-precision amounts safely', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  assert.match(viewSource, /export const formatTransactionAmount\s*=/);
  assert.match(viewSource, /min:\s*0\.01,\s*step:\s*'0\.01'/);
  assert.match(viewSource, /formatTransactionAmount\(tx\.amount\)/);
});

test('Mock interceptor (mockData.js) stores float transaction amounts and enforces 2-decimal validation on POST /Payment', () => {
  const mockSource = fs.readFileSync(
    path.join(__dirname, '../../services/mockData.js'),
    'utf-8'
  );
  assert.match(mockSource, /-285\.50/);
  assert.match(mockSource, /-195\.75/);
  assert.match(mockSource, /parsedAmount\.toFixed\(2\)/);
});

test('Transactions API service exposes updatePaymentTransaction calling PATCH /api/public/v1/Payment', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const updatePaymentTransaction\s*=/);
  assert.match(apiSource, /coreApi\.patch\(['"]\/api\/public\/v1\/Payment['"],\s*data\)/);
});

test('Transactions edit helpers pre-fill unsigned amount, compute partial diff, and support card: 0 and scheduler: 0 clearing', () => {
  const catalogs = {
    statuses: [{ id: 1, name: 'Completed' }, { id: 2, name: 'Pending' }],
    situations: [{ id: 1, name: 'Entrada' }, { id: 2, name: 'Saida' }],
    types: [{ id: 1, name: 'Expense' }, { id: 2, name: 'Income' }],
    schedulers: [{ id: 1, name: 'One-Time', cron_tab: '' }, { id: 2, name: 'Monthly', cron_tab: '0 0 1 * *' }],
    banks: [{ name: 'Nubank', nick_name: 'Daily Reserve', resolvedBankId: 2 }],
    cards: [{ user_bank_card_id: 2, user_bank_card_nickname: 'Virtual Subscriptions Card' }],
  };

  const tx = {
    id: 'tx-100',
    name: 'City Power',
    description: 'Monthly bill',
    amount: -195.75,
    cron_tab: '0 0 1 * *',
    status: 'Pending',
    situation: 'Saida',
    type: 'Expense',
    category: 'Utilities & Bills',
    pay_date: '2026-11-15T10:00:00Z',
    user_card_name: 'Virtual Subscriptions Card',
    user_bank_nickname: 'Daily Reserve',
    bank_name: 'Nubank',
  };

  const mapped = mapTransactionToEditForm(tx, catalogs);
  assert.equal(mapped.amount, '195.75');
  assert.equal(mapped.transaction_status, 2);
  assert.equal(mapped.transaction_situation, 2);
  assert.equal(mapped.transaction_type, 1);
  assert.equal(mapped.bank, 2);
  assert.equal(mapped.card, 2);
  assert.equal(mapped.scheduler, 2);

  // Unchanged form yields no-op payload
  const noop = buildPatchTransactionPayload(mapped, mapped, tx.id);
  assert.deepEqual(noop, { id: 'tx-100' });
  assert.match(validateEditTransactionForm(mapped, noop), /No changes/i);

  // Clearing card and scheduler explicitly sends card: 0 and scheduler: 0
  const clearedForm = { ...mapped, card: 0, scheduler: 0, amount: '210.50' };
  const clearedPayload = buildPatchTransactionPayload(mapped, clearedForm, tx.id);
  assert.deepEqual(clearedPayload, {
    id: 'tx-100',
    amount: 210.5,
    card: 0,
    scheduler: 0,
  });
  assert.equal(validateEditTransactionForm(clearedForm, clearedPayload), null);

  // Invalid 3-decimal amount is rejected
  const invalidAmountForm = { ...mapped, amount: '210.555' };
  const invalidAmountPayload = buildPatchTransactionPayload(mapped, invalidAmountForm, tx.id);
  assert.match(validateEditTransactionForm(invalidAmountForm, invalidAmountPayload), /2 decimal places/);
});

test('Transactions View integrates EntityEditModal (without onDelete), Edit trigger, and NotificationPopup', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');

  assert.match(controllerSource, /mapTransactionToEditForm/);
  assert.match(controllerSource, /buildPatchTransactionPayload/);
  assert.match(viewSource, /import EntityEditModal/);
  assert.match(viewSource, /import NotificationPopup/);
  assert.match(viewSource, /entityLabel="Transaction"/);
  assert.match(viewSource, /onOpenEditModal\(tx\)/);
  assert.doesNotMatch(viewSource, /\bonDelete\s*=/);
});

test('Mock interceptor supports PATCH /api/public/v1/Payment including Saida sign negation and card/scheduler clearing', async () => {
  const client = createMockClient();

  const patchRes = await client.request({
    method: 'patch',
    url: '/api/public/v1/Payment',
    data: {
      id: 'a1b2c3d4-0003-4000-8000-000000000003',
      amount: 310.25,
      card: 0,
      scheduler: 0,
    },
  });
  assert.equal(patchRes.status, 200);
  assert.equal(patchRes.data.success, true);
  assert.equal(patchRes.data.data.code, 200);

  const listRes = await client.request({ method: 'get', url: '/api/public/v1/Payment' });
  const updatedTx = listRes.data.data.items.find(
    (item) => item.id === 'a1b2c3d4-0003-4000-8000-000000000003'
  );
  assert.equal(updatedTx.amount, -310.25);
  assert.equal(updatedTx.user_card_name, '');
  assert.equal(updatedTx.cron_tab, '');

  // Switching situation to Entrada flips stored sign to positive
  const flipRes = await client.request({
    method: 'patch',
    url: '/api/public/v1/Payment',
    data: {
      id: 'a1b2c3d4-0003-4000-8000-000000000003',
      transaction_situation: 1,
    },
  });
  assert.equal(flipRes.status, 200);

  const afterFlip = await client.request({ method: 'get', url: '/api/public/v1/Payment' });
  const flippedTx = afterFlip.data.data.items.find(
    (item) => item.id === 'a1b2c3d4-0003-4000-8000-000000000003'
  );
  assert.equal(flippedTx.situation, 'Entrada');
  assert.equal(flippedTx.amount, 310.25);
});
