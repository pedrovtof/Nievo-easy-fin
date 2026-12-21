import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  DEFAULT_BALANCE_PAGE_SIZE,
  DEFAULT_GOALS_PAGE_SIZE,
  buildBalancePresetRange,
  buildSummaryBalanceQuery,
  buildSummaryGoalsQuery,
  extractApiErrorMessage,
  formatCurrencyBRL,
  formatDisplayDate,
  formatDisplayMonth,
  formatSignedCurrencyBRL,
  getDefaultBalanceRange,
  getDefaultGoalsPeriodRange,
  normalizeSummaryBalanceResponse,
  normalizeSummaryGoalsResponse,
  validateSummaryBalanceParams,
  validateSummaryGoalsParams,
} from './helpers.js';
import {
  DEFAULT_LOCALE,
  SUPPORTED_LOCALES,
  translations,
  getTranslationsByLocale,
} from '../../core/global/content/index.js';
import { setupMockAdapter, resetMockState } from '../../services/mockData.js';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Helper to create a minimal mock Axios-like client wired with setupMockAdapter.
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

/**
 * Recursively flattens nested JSON dictionary keys into sorted dot-delimited paths.
 */
const flattenKeys = (obj, prefix = '') =>
  Object.entries(obj)
    .flatMap(([key, val]) => {
      const next = prefix ? `${prefix}.${key}` : key;
      if (val && typeof val === 'object' && !Array.isArray(val)) {
        return flattenKeys(val, next);
      }
      return [next];
    })
    .sort();

test('Analytics API service, api.js client, and .env-example configure NievoEasyFin.Analytics endpoints on port 5204', () => {
  const apiClientSource = fs.readFileSync(path.join(__dirname, '../../services/api.js'), 'utf-8');
  const dashboardApiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  const envExampleSource = fs.readFileSync(path.join(__dirname, '../../../.env-example'), 'utf-8');

  assert.match(envExampleSource, /VITE_BASE_ANALYTICS_URL="http:\/\/localhost:5204"/);
  assert.match(apiClientSource, /export const analyticsApi\s*=\s*axios\.create\(/);
  assert.match(apiClientSource, /http:\/\/localhost:5204/);
  assert.match(apiClientSource, /configureInterceptors\(analyticsApi\)/);

  assert.match(dashboardApiSource, /import\s*\{\s*analyticsApi\s*\}\s*from\s*'\.\.\/\.\.\/services\/api'/);
  assert.match(dashboardApiSource, /export const getPaymentSummaryBalance\s*=/);
  assert.match(dashboardApiSource, /analyticsApi\.get\(['"]\/api\/public\/v1\/payment\/summary-balance['"],\s*\{\s*params\s*\}\)/);
  assert.match(dashboardApiSource, /export const getPaymentSummaryGoals\s*=/);
  assert.match(dashboardApiSource, /analyticsApi\.get\(['"]\/api\/public\/v1\/payment\/summary-goals['"],\s*\{\s*params\s*\}\)/);
});

test('Centralized bilingual content/index.json defaults to pt-br and maintains 100% cross-locale key parity with en-us', () => {
  assert.equal(DEFAULT_LOCALE, 'pt-br');
  assert.deepEqual(SUPPORTED_LOCALES, ['pt-br', 'en-us']);

  const ptKeys = flattenKeys(translations['pt-br']);
  const enKeys = flattenKeys(translations['en-us']);

  assert.ok(ptKeys.length > 50);
  assert.deepEqual(ptKeys, enKeys);
  assert.equal(getTranslationsByLocale('unknown-locale'), translations['pt-br']);
});

test('Dashboard balance helpers compute date presets, enforce 1-year range cap, and build strict query keys', () => {
  const ref = new Date('2026-06-15T12:00:00Z');

  assert.deepEqual(getDefaultBalanceRange(ref), { from_date: '2026-05-17', to_date: '2026-06-15' });
  assert.deepEqual(buildBalancePresetRange('7d', ref), { from_date: '2026-06-09', to_date: '2026-06-15' });
  assert.deepEqual(buildBalancePresetRange('90d', ref), { from_date: '2026-03-18', to_date: '2026-06-15' });
  assert.deepEqual(buildBalancePresetRange('365d', ref), { from_date: '2025-06-15', to_date: '2026-06-15' });

  assert.equal(
    validateSummaryBalanceParams({ page_size: 15, from_date: '2025-06-15', to_date: '2026-06-15' }),
    null
  );
  assert.equal(
    validateSummaryBalanceParams({ page_size: 15, from_date: '2026-06-20', to_date: '2026-06-15' }),
    'invalidBalanceRange'
  );
  assert.equal(
    validateSummaryBalanceParams({ page_size: 15, from_date: '2025-06-14', to_date: '2026-06-15' }),
    'balanceExceedsOneYear'
  );
  assert.equal(
    validateSummaryBalanceParams({ page_size: 51, from_date: '2026-05-01', to_date: '2026-06-01' }),
    'invalidPageSize'
  );

  const strictQuery = buildSummaryBalanceQuery({
    page: 2,
    page_size: 10,
    from_date: '2026-05-01',
    to_date: '2026-05-31',
    unexpected_extra: 'must-be-omitted',
  });
  assert.deepEqual(Object.keys(strictQuery).sort(), ['from_date', 'page', 'page_size', 'to_date']);
  assert.deepEqual(strictQuery, {
    page: 2,
    page_size: 10,
    from_date: '2026-05-01',
    to_date: '2026-05-31',
  });
});

test('Dashboard goals helpers enforce 12-month grouping cap, 2-year lookback limit, and optional enum query params', () => {
  const ref = new Date('2026-06-15T12:00:00Z');
  assert.deepEqual(getDefaultGoalsPeriodRange(ref), {
    start_period: '2026-04',
    end_period: '2026-06',
  });

  assert.equal(
    validateSummaryGoalsParams(
      { page_size: 6, start_period: '2025-07', end_period: '2026-06' },
      ref
    ),
    null
  );
  assert.equal(
    validateSummaryGoalsParams(
      { page_size: 6, start_period: '2026-07', end_period: '2026-06' },
      ref
    ),
    'invalidGoalsRange'
  );
  assert.equal(
    validateSummaryGoalsParams(
      { page_size: 6, start_period: '2025-06', end_period: '2026-06' },
      ref
    ),
    'goalsExceedsTwelveMonths'
  );
  assert.equal(
    validateSummaryGoalsParams(
      { page_size: 6, start_period: '2024-05', end_period: '2024-10' },
      ref
    ),
    'goalsExceedsLookback'
  );

  const withoutOptional = buildSummaryGoalsQuery({
    page: 1,
    page_size: DEFAULT_GOALS_PAGE_SIZE,
    start_period: '2026-04',
    end_period: '2026-06',
    transaction_status_id: '',
    transaction_situation_id: '',
    unexpected_extra: 'ignored',
  });
  assert.deepEqual(withoutOptional, {
    page: 1,
    page_size: DEFAULT_GOALS_PAGE_SIZE,
    start_period: '2026-04',
    end_period: '2026-06',
  });

  const withOptional = buildSummaryGoalsQuery({
    page: 2,
    page_size: 12,
    start_period: '2026-04',
    end_period: '2026-06',
    transaction_status_id: '1',
    transaction_situation_id: '2',
  });
  assert.deepEqual(withOptional, {
    page: 2,
    page_size: 12,
    start_period: '2026-04',
    end_period: '2026-06',
    transaction_status_id: 1,
    transaction_situation_id: 2,
  });
});

test('Response normalizers unwrap summary-balance and summary-goals contracts including dynamic YYYY-MM keys and BRL formatters', () => {
  const balanceNormalized = normalizeSummaryBalanceResponse({
    data: {
      success: true,
      code: [372],
      data: {
        page: 1,
        page_size: 10,
        records: 2,
        items: [
          {
            from_period: '2026-05-01',
            to_period: '2026-05-31',
            total_income: 5400,
            total_outcome: 481.25,
            total: 4918.75,
            details: [
              { '2026-05-15': { income: 0, outcome: 195.75, total: -195.75 } },
              { '2026-05-05': { income: 5400, outcome: 285.5, total: 5114.5 } },
            ],
          },
        ],
      },
    },
  });

  assert.equal(balanceNormalized.totalIncome, 5400);
  assert.equal(balanceNormalized.totalOutcome, 481.25);
  assert.equal(balanceNormalized.total, 4918.75);
  assert.equal(balanceNormalized.dailyItems.length, 2);
  assert.equal(balanceNormalized.dailyItems[0].date, '2026-05-15');
  assert.equal(balanceNormalized.chartSeries[0].date, '2026-05-05');
  assert.equal(balanceNormalized.pagination.records, 2);

  const goalsNormalized = normalizeSummaryGoalsResponse({
    data: {
      success: true,
      code: [388],
      data: {
        page: 1,
        page_size: 6,
        records: 2,
        items: [
          {
            from_period: '2026-05',
            to_period: '2026-06',
            details: [
              {
                goal_name: 'Leisure Limit',
                is_percent: false,
                goal_amount: 100,
                '2026-06': [{ category_name: 'Games', transaction_amount_sum: -120 }],
              },
              {
                goal_name: 'Savings Rate',
                is_percent: true,
                goal_amount: 20,
                '2026-05': [{ category_name: 'Salary', transaction_amount_sum: 5000 }],
              },
            ],
          },
        ],
      },
    },
  });

  assert.equal(goalsNormalized.goals.length, 2);
  assert.equal(goalsNormalized.goals[0].isOverLimit, true);
  assert.equal(goalsNormalized.goals[0].exceededAmount, 20);
  assert.equal(goalsNormalized.goals[0].utilizationPercent, 120);
  assert.equal(goalsNormalized.goals[1].isPercent, true);
  assert.equal(goalsNormalized.categoryAllocations.length, 2);
  assert.equal(goalsNormalized.totalCategoryVolume, 5120);

  assert.equal(formatCurrencyBRL(1250.5), 'R$ 1.250,50');
  assert.equal(formatCurrencyBRL(-99.9), '-R$ 99,90');
  assert.equal(formatSignedCurrencyBRL(45), '+R$ 45,00');
  assert.equal(formatSignedCurrencyBRL(-45), '-R$ 45,00');
  assert.ok(formatDisplayDate('2026-05-15', 'pt-br').includes('2026'));
  assert.ok(formatDisplayMonth('2026-05', 'en-us').includes('2026'));
  assert.equal(
    extractApiErrorMessage({ response: { data: { messages: ['Invalid range'] } } }, 'Fallback'),
    'Invalid range'
  );
  assert.equal(DEFAULT_BALANCE_PAGE_SIZE, 15);
});

test('Mock interceptor faithfully implements GET /api/public/v1/payment/summary-balance and summary-goals including validation and pagination', async () => {
  resetMockState();
  const client = createMockClient();

  const balanceRes = await client.request({
    method: 'get',
    url: '/api/public/v1/payment/summary-balance',
    params: {
      page: 1,
      page_size: 2,
      from_date: '2026-11-01',
      to_date: '2026-11-30',
    },
  });
  assert.equal(balanceRes.status, 200);
  assert.equal(balanceRes.data.success, true);
  assert.equal(balanceRes.data.data.records, 3);
  assert.equal(balanceRes.data.data.items.length, 1);
  assert.equal(balanceRes.data.data.items[0].details.length, 2);

  const unexpectedBalanceRes = await client.request({
    method: 'get',
    url: '/api/public/v1/payment/summary-balance',
    params: {
      page: 1,
      page_size: 10,
      from_date: '2026-11-01',
      to_date: '2026-11-30',
      category: 1,
    },
  });
  assert.equal(unexpectedBalanceRes.status, 400);
  assert.equal(unexpectedBalanceRes.data.error, true);

  const goalsRes = await client.request({
    method: 'get',
    url: '/api/public/v1/payment/summary-goals',
    params: {
      page: 1,
      page_size: 10,
      start_period: '2026-11',
      end_period: '2026-11',
    },
  });
  assert.equal(goalsRes.status, 200);
  assert.equal(goalsRes.data.success, true);
  assert.equal(goalsRes.data.data.records, 2);
  assert.equal(goalsRes.data.data.items[0].details.length, 2);

  const filteredGoalsRes = await client.request({
    method: 'get',
    url: '/api/public/v1/payment/summary-goals',
    params: {
      page: 1,
      page_size: 10,
      start_period: '2026-11',
      end_period: '2026-11',
      transaction_situation_id: 2,
      transaction_status_id: 1,
    },
  });
  assert.equal(filteredGoalsRes.status, 200);
  assert.equal(filteredGoalsRes.data.data.records, 1);
  assert.equal(filteredGoalsRes.data.data.items[0].details[0].goal_name, 'Monthly Essential Cap');
  assert.deepEqual(filteredGoalsRes.data.data.items[0].details[0]['2026-11'], [
    { category_name: 'Groceries & Market', transaction_amount_sum: -285.5 },
  ]);

  const invalidPeriodRes = await client.request({
    method: 'get',
    url: '/api/public/v1/payment/summary-goals',
    params: {
      page: 1,
      page_size: 10,
      start_period: '2026-12',
      end_period: '2026-11',
    },
  });
  assert.equal(invalidPeriodRes.status, 400);
  assert.equal(invalidPeriodRes.data.error, true);
  resetMockState();
});
