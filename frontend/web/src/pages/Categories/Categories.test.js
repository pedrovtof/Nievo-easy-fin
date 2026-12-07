import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  mapCategoryToEditForm,
  buildPatchUserCategoryPayload,
  validateEditCategoryForm,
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

test('Categories API service exposes updateUserCategory calling PATCH /api/public/v1/User/category', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const updateUserCategory\s*=/);
  assert.match(apiSource, /coreApi\.patch\(['"]\/api\/public\/v1\/User\/category['"],\s*data\)/);
});

test('Categories helpers pre-fill XOR linkage, compute partial PATCH diff, and block self-reference', () => {
  const goals = [
    { id: 1, name: 'Emergency Reserve' },
    { id: 2, name: 'Monthly Essential Cap' },
  ];
  const categories = [
    { id: '1', name: 'Groceries', description: 'Market', parent_category: null, goal_name: 'Monthly Essential Cap' },
    { id: '4', name: 'Organic Produce', description: 'Farmer market', parent_category: 1, goal_name: '' },
  ];

  // Pre-fills goal linkMode accurately
  const goalForm = mapCategoryToEditForm(categories[0], goals, categories);
  assert.equal(goalForm.linkMode, 'goal');
  assert.equal(goalForm.goalId, 2);

  // Pre-fills parent linkMode accurately
  const parentForm = mapCategoryToEditForm(categories[1], goals, categories);
  assert.equal(parentForm.linkMode, 'parent');
  assert.equal(parentForm.parentCategoryId, 1);

  // Switching from goal -> parent sends ONLY parent_category (strict XOR)
  const switchToParentForm = { ...goalForm, linkMode: 'parent', parentCategoryId: 4 };
  const switchToParentPayload = buildPatchUserCategoryPayload(categories[0], switchToParentForm, goals);
  assert.deepEqual(switchToParentPayload, { id: 1, parent_category: 4 });
  assert.equal('goal' in switchToParentPayload, false);
  assert.equal(validateEditCategoryForm(categories[0], switchToParentForm, switchToParentPayload), null);

  // Switching from parent -> goal sends ONLY goal (strict XOR)
  const switchToGoalForm = { ...parentForm, linkMode: 'goal', goalId: 1 };
  const switchToGoalPayload = buildPatchUserCategoryPayload(categories[1], switchToGoalForm, goals);
  assert.deepEqual(switchToGoalPayload, { id: 4, goal: 1 });
  assert.equal('parent_category' in switchToGoalPayload, false);
  assert.equal(validateEditCategoryForm(categories[1], switchToGoalForm, switchToGoalPayload), null);

  // Self-referencing parent is blocked
  const selfParentForm = { ...goalForm, linkMode: 'parent', parentCategoryId: 1 };
  const selfParentPayload = buildPatchUserCategoryPayload(categories[0], selfParentForm, goals);
  assert.match(validateEditCategoryForm(categories[0], selfParentForm, selfParentPayload), /own parent/i);
});

test('Categories View integrates EntityEditModal (without onDelete), self-reference dropdown filter, and NotificationPopup', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');

  assert.match(controllerSource, /buildPatchUserCategoryPayload/);
  assert.match(viewSource, /import EntityEditModal/);
  assert.match(viewSource, /import NotificationPopup/);
  assert.match(viewSource, /entityLabel="Category"/);
  assert.match(viewSource, /Number\(c\.id\) !== Number\(editingCategory\?\.id\)/);
  assert.match(viewSource, /onOpenEditModal\(cat\)/);
  assert.doesNotMatch(viewSource, /\bonDelete\s*=/);
});

test('Mock interceptor supports PATCH /api/public/v1/User/category and enforces XOR linkage', async () => {
  const client = createMockClient();

  const patchRes = await client.request({
    method: 'patch',
    url: '/api/public/v1/User/category',
    data: { id: 4, goal: 1 },
  });
  assert.equal(patchRes.status, 200);
  assert.equal(patchRes.data.success, true);
  assert.equal(patchRes.data.data.code, 200);

  const xorViolationRes = await client.request({
    method: 'patch',
    url: '/api/public/v1/User/category',
    data: { id: 1, goal: 1, parent_category: 2 },
  });
  assert.equal(xorViolationRes.status, 400);
  assert.equal(xorViolationRes.data.error, true);

  const selfRefRes = await client.request({
    method: 'patch',
    url: '/api/public/v1/User/category',
    data: { id: 2, parent_category: 2 },
  });
  assert.equal(selfRefRes.status, 400);
  assert.equal(selfRefRes.data.error, true);
});
