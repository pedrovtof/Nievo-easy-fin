import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  mapCategoryToEditForm,
  buildPatchUserCategoryPayload,
  validateEditCategoryForm,
  buildDeleteUserCategoryParams,
} from './helpers.js';
import { setupMockAdapter, resetMockState } from '../../services/mockData.js';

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
  resetMockState();
});

test('Categories API service exposes deleteUserCategory calling DELETE /api/public/v1/User/category with id query param', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /export const deleteUserCategory\s*=/);
  assert.match(apiSource, /coreApi\.delete\(['"]\/api\/public\/v1\/User\/category['"],\s*\{\s*params:\s*\{\s*id:\s*Number\(id\)\s*\},?\s*\}\)/);
});

test('Categories delete helper normalizes category id and View wires trash icon with EntityDeleteModal', () => {
  assert.deepEqual(buildDeleteUserCategoryParams({ id: '4' }), { id: 4 });

  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  assert.match(viewSource, /DeleteOutlineIcon/);
  assert.match(viewSource, /onOpenDeleteModal\(cat\)/);
  assert.match(viewSource, /<EntityDeleteModal[\s\S]*?description=\{t\('Categories\.deleteDescription'\)\}/);
});

test('Mock interceptor supports DELETE /api/public/v1/User/category recursively inactivating descendants without altering transactions', async () => {
  resetMockState();
  const client = createMockClient();

  // Add a grandchild category (parent_category: 4 -> parent_category: 1) to test recursive cascade
  const createGrandchild = await client.request({
    method: 'post',
    url: '/api/public/v1/User/category',
    data: {
      name: 'Seasonal Fruits',
      description: 'Child of Organic Produce',
      goal: null,
      parent_category: 4,
    },
  });
  assert.equal(createGrandchild.status, 200);

  const badReq = await client.request({
    method: 'delete',
    url: '/api/public/v1/User/category',
    params: { id: 0 },
  });
  assert.equal(badReq.status, 400);

  const deleteRes = await client.request({
    method: 'delete',
    url: '/api/public/v1/User/category',
    params: { id: 1 },
  });
  assert.equal(deleteRes.status, 200);
  assert.equal(deleteRes.data.success, true);
  assert.equal(deleteRes.data.data.code, 314);
  assert.equal(deleteRes.data.data.message, 'User category removed successfully.');

  // Category 1, child 4, and grandchild 5 are all inactivated; unrelated 2 and 3 remain active
  const activeCats = await client.request({
    method: 'get',
    url: '/api/public/v1/User/category',
    params: { active: true },
  });
  const activeIds = activeCats.data.data.items.map((c) => Number(c.id)).sort((a, b) => a - b);
  assert.deepEqual(activeIds, [2, 3]);

  // Transaction in Groceries & Market is NOT cancelled
  const txRes = await client.request({ method: 'get', url: '/api/public/v1/Payment' });
  const groceriesTx = txRes.data.data.items.find(
    (t) => t.id === 'a1b2c3d4-0001-4000-8000-000000000001'
  );
  assert.equal(groceriesTx.status, 'Completed');

  // Re-deleting inactivated category returns 404
  const notFound = await client.request({
    method: 'delete',
    url: '/api/public/v1/User/category',
    params: { id: 1 },
  });
  assert.equal(notFound.status, 404);
  resetMockState();
});
