import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  buildPatchUserGoalPayload,
  validateEditGoalForm,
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

test('Budget API service exposes updateUserGoal calling PATCH /api/public/v1/User/goal', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const updateUserGoal\s*=/);
  assert.match(apiSource, /coreApi\.patch\(['"]\/api\/public\/v1\/User\/goal['"],\s*data\)/);
});

test('Budget partial PATCH helper sends only changed fields and validates integer, percentage, and future date rules', () => {
  const refDate = new Date('2026-06-15T12:00:00Z');
  const originalGoal = {
    id: 1,
    name: 'Emergency Reserve',
    description: 'Build 6 months of savings',
    amount: 15000,
    is_percent: false,
    expire_at: '2027-12-31T00:00:00Z',
  };

  // Unchanged form produces no-op diff
  const unchangedForm = {
    name: 'Emergency Reserve',
    description: 'Build 6 months of savings',
    amount: '15000',
    is_percent: false,
    expire_at: '2027-12-31',
  };
  const noopPayload = buildPatchUserGoalPayload(originalGoal, unchangedForm);
  assert.deepEqual(noopPayload, { id: 1 });
  assert.match(validateEditGoalForm(originalGoal, unchangedForm, noopPayload, refDate), /No changes/i);

  // Only changed field included
  const nameOnlyForm = { ...unchangedForm, name: 'Family Reserve' };
  const nameOnlyPayload = buildPatchUserGoalPayload(originalGoal, nameOnlyForm);
  assert.deepEqual(nameOnlyPayload, { id: 1, name: 'Family Reserve' });
  assert.equal(validateEditGoalForm(originalGoal, nameOnlyForm, nameOnlyPayload, refDate), null);

  // Toggling is_percent to true while amount remains 15000 triggers <= 100 check
  const invalidPercentForm = { ...unchangedForm, is_percent: true };
  const invalidPercentPayload = buildPatchUserGoalPayload(originalGoal, invalidPercentForm);
  assert.deepEqual(invalidPercentPayload, { id: 1, is_percent: true });
  assert.match(validateEditGoalForm(originalGoal, invalidPercentForm, invalidPercentPayload, refDate), /1 and 100/);

  // Decimal amount rejected (backend requires integer)
  const decimalForm = { ...unchangedForm, amount: '250.5' };
  const decimalPayload = buildPatchUserGoalPayload(originalGoal, decimalForm);
  assert.match(validateEditGoalForm(originalGoal, decimalForm, decimalPayload, refDate), /positive integer/);

  // Past expiration rejected when changed
  const pastDateForm = { ...unchangedForm, expire_at: '2026-06-15' };
  const pastDatePayload = buildPatchUserGoalPayload(originalGoal, pastDateForm);
  assert.match(validateEditGoalForm(originalGoal, pastDateForm, pastDatePayload, refDate), /future/);
});

test('Budget View integrates EntityEditModal with EntityEditToggleCard, NotificationPopup, R$ currency, and no onDelete', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');

  assert.match(controllerSource, /buildPatchUserGoalPayload/);
  assert.match(viewSource, /import EntityEditModal/);
  assert.match(viewSource, /EntityEditToggleCard/);
  assert.match(viewSource, /import NotificationPopup/);
  assert.match(viewSource, /entityLabel="Goal"/);
  assert.match(viewSource, /onOpenEditModal\(goal\)/);
  assert.match(viewSource, /Target Amount \(R\$\)/);
  assert.doesNotMatch(viewSource, /Target Amount \(\$\)/);
  assert.doesNotMatch(viewSource, /\bonDelete\s*=/);
});

test('Mock interceptor supports PATCH /api/public/v1/User/goal with partial updates and percentage validation', async () => {
  const client = createMockClient();

  const patchRes = await client.request({
    method: 'patch',
    url: '/api/public/v1/User/goal',
    data: { id: 2, amount: 2800 },
  });
  assert.equal(patchRes.status, 200);
  assert.equal(patchRes.data.success, true);
  assert.equal(patchRes.data.data.code, 200);

  const invalidPercentRes = await client.request({
    method: 'patch',
    url: '/api/public/v1/User/goal',
    data: { id: 3, amount: 150 },
  });
  assert.equal(invalidPercentRes.status, 400);
  assert.equal(invalidPercentRes.data.error, true);
});
