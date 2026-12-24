// This file intercepts the Axios requests when VITE_USE_MOCK is true.
import { isMockEnabled } from '../config/env.js';

let mockUsers = [
  { id: 1, name: 'Mock User', email: 'demo@nievo.com', phone: 11987654321, status: 'ACTIVE', budget_alert: false, password: 'password123' }
];

let mockCatalogBanks = [
  { bank_id: 1, name: 'Itaú Unibanco', bank_type: 1, bank_type_name: 'Checking / Retail', bank_description: 'Traditional retail and digital banking' },
  { bank_id: 2, name: 'Nubank', bank_type: 2, bank_type_name: 'Digital Bank', bank_description: 'Modern digital payment institution' },
  { bank_id: 3, name: 'Banco Bradesco', bank_type: 1, bank_type_name: 'Checking / Retail', bank_description: 'Full-service commercial bank' },
  { bank_id: 4, name: 'Inter', bank_type: 2, bank_type_name: 'Digital Bank', bank_description: 'Digital banking and investment platform' },
];

let mockCardTypes = [
  { id: 1, name: 'Credit', description: 'Credit card with monthly billing cycle', active: true },
  { id: 2, name: 'Debit', description: 'Direct debit from checking account', active: true },
  { id: 3, name: 'Multiple', description: 'Combined credit and debit functionality', active: true },
];

let mockCardFlags = [
  { name: 'Mastercard', description: 'Mastercard International Network' },
  { name: 'Visa', description: 'Visa Global Payment Network' },
  { name: 'Elo', description: 'Elo Domestic & International Network' },
  { name: 'Amex', description: 'American Express Network' },
];

let mockCatalogBankCards = [
  { id: 1, bank: 'Itaú Unibanco', bank_id: 1, card_type: 'Multiple', card_type_id: 3, card_name: 'Itaú Personnalité Black', card_flag: 'Mastercard' },
  { id: 2, bank: 'Nubank', bank_id: 2, card_type: 'Multiple', card_type_id: 3, card_name: 'Nubank Ultravioleta', card_flag: 'Mastercard' },
  { id: 3, bank: 'Banco Bradesco', bank_id: 3, card_type: 'Credit', card_type_id: 1, card_name: 'Bradesco Visa Infinite', card_flag: 'Visa' },
  { id: 4, bank: 'Inter', bank_id: 4, card_type: 'Multiple', card_type_id: 3, card_name: 'Inter Black', card_flag: 'Mastercard' },
];

const createInitialMockUserBanks = () => ([
  { id: 1, bank_id: 1, name: 'Itaú Unibanco', nick_name: 'Main Checking Account', bank_type: 'Checking / Retail', active: true },
  { id: 2, bank_id: 2, name: 'Nubank', nick_name: 'Daily Reserve', bank_type: 'Digital Bank', active: true },
]);

const createInitialMockUserBankCards = () => ([
  {
    user_bank_card_id: 1,
    user_bank_card_nickname: 'Personal Black Card',
    active: true,
    expired_at: '2029-12-31T00:00:00Z',
    bank_name: 'Itaú Unibanco',
    bank_id: 1,
    bank_card_name: 'Itaú Personnalité Black',
    bank_card_type: 'Multiple',
    bank_card_flag: 'Mastercard',
  },
  {
    user_bank_card_id: 2,
    user_bank_card_nickname: 'Virtual Subscriptions Card',
    active: true,
    expired_at: '2028-08-15T00:00:00Z',
    bank_name: 'Nubank',
    bank_id: 2,
    bank_card_name: 'Nubank Ultravioleta',
    bank_card_type: 'Multiple',
    bank_card_flag: 'Mastercard',
  },
]);

const createInitialMockUserGoals = () => ([
  {
    id: 1,
    name: 'Emergency Reserve',
    description: 'Build 6 months of essential family living expenses',
    amount: 15000,
    is_percent: false,
    active: true,
    expire_at: '2027-12-31T00:00:00Z',
    created_at: '2026-01-10T10:00:00Z',
    updated_at: '2026-01-10T10:00:00Z',
  },
  {
    id: 2,
    name: 'Monthly Essential Cap',
    description: 'Keep fixed household costs within target budget',
    amount: 2400,
    is_percent: false,
    active: true,
    expire_at: '2027-06-30T00:00:00Z',
    created_at: '2026-02-01T10:00:00Z',
    updated_at: '2026-02-01T10:00:00Z',
  },
  {
    id: 3,
    name: 'Savings Allocation Rate',
    description: 'Percentage of monthly income dedicated to investments',
    amount: 20,
    is_percent: true,
    active: true,
    expire_at: '2027-12-31T00:00:00Z',
    created_at: '2026-03-01T10:00:00Z',
    updated_at: '2026-03-01T10:00:00Z',
  },
]);

const createInitialMockUserCategories = () => ([
  {
    id: '1',
    name: 'Groceries & Market',
    description: 'Supermarket and household essentials',
    active: true,
    parent_category: null,
    goal_name: 'Monthly Essential Cap',
    goal_description: 'Keep fixed household costs within target budget',
    created_at: '2026-02-05T12:00:00Z',
    updated_at: '2026-02-05T12:00:00Z',
  },
  {
    id: '2',
    name: 'Utilities & Bills',
    description: 'Electricity, water, internet, and condo fees',
    active: true,
    parent_category: null,
    goal_name: 'Monthly Essential Cap',
    goal_description: 'Keep fixed household costs within target budget',
    created_at: '2026-02-06T12:00:00Z',
    updated_at: '2026-02-06T12:00:00Z',
  },
  {
    id: '3',
    name: 'Salary & Freelance',
    description: 'Primary and secondary household earnings',
    active: true,
    parent_category: null,
    goal_name: 'Emergency Reserve',
    goal_description: 'Build 6 months of essential family living expenses',
    created_at: '2026-02-07T12:00:00Z',
    updated_at: '2026-02-07T12:00:00Z',
  },
  {
    id: '4',
    name: 'Organic Produce',
    description: 'Weekly farmer market purchases',
    active: true,
    parent_category: 1,
    goal_name: '',
    goal_description: '',
    created_at: '2026-02-10T12:00:00Z',
    updated_at: '2026-02-10T12:00:00Z',
  },
]);

let mockUserBanks = createInitialMockUserBanks();
let mockUserBankCards = createInitialMockUserBankCards();
let mockUserGoals = createInitialMockUserGoals();
let mockUserCategories = createInitialMockUserCategories();

let mockTransactionStatuses = [
  { id: 1, name: 'Completed', description: 'Payment settled and confirmed', active: true },
  { id: 2, name: 'Pending', description: 'Scheduled or awaiting clearing', active: true },
  { id: 3, name: 'Cancelado', description: 'Transaction cancelled', active: true },
];

let mockTransactionSituations = [
  { id: 1, name: 'Entrada', description: 'Entrada de valor', active: true },
  { id: 2, name: 'Saida', description: 'Saida de valor', active: true },
];

let mockTransactionTypes = [
  { id: 1, name: 'Expense', description: 'Outflow payment or purchase', active: true },
  { id: 2, name: 'Income', description: 'Inflow deposit or earnings', active: true },
  { id: 3, name: 'Transfer', description: 'Internal movement between accounts', active: true },
];

let mockSchedulers = [
  { id: 1, name: 'One-Time', description: 'Single occurrence transaction', active: true, cron_tab: '' },
  { id: 2, name: 'Monthly', description: 'Repeats every month on the pay date', active: true, cron_tab: '0 0 1 * *' },
  { id: 3, name: 'Weekly', description: 'Repeats every week', active: true, cron_tab: '0 0 * * 1' },
];

const createInitialMockPaymentTransactions = () => ([
  {
    id: 'a1b2c3d4-0001-4000-8000-000000000001',
    name: 'Whole Foods Market',
    description: 'Weekly family grocery shopping',
    amount: -285.50,
    cron_tab: '',
    status: 'Completed',
    situation: 'Saida',
    type: 'Expense',
    category: 'Groceries & Market',
    pay_date: '2026-11-10T14:30:00Z',
    user_card_name: 'Personal Black Card',
    user_bank_nickname: 'Main Checking Account',
    bank_name: 'Itaú Unibanco',
    created_at: '2026-11-10T14:30:00Z',
  },
  {
    id: 'a1b2c3d4-0002-4000-8000-000000000002',
    name: 'Monthly Salary Deposit',
    description: 'Primary software engineering compensation',
    amount: 5400.00,
    cron_tab: '0 0 1 * *',
    status: 'Completed',
    situation: 'Entrada',
    type: 'Income',
    category: 'Salary & Freelance',
    pay_date: '2026-11-05T09:00:00Z',
    user_card_name: '',
    user_bank_nickname: 'Main Checking Account',
    bank_name: 'Itaú Unibanco',
    created_at: '2026-11-05T09:00:00Z',
  },
  {
    id: 'a1b2c3d4-0003-4000-8000-000000000003',
    name: 'City Power & Fiber Internet',
    description: 'Monthly electricity and gigabit internet bill',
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
    created_at: '2026-11-08T10:00:00Z',
  },
]);

let mockPaymentTransactions = createInitialMockPaymentTransactions();

export const mockResponses = {
  loginSuccess: (user) => ({
    token: `mock-jwt-token-${user.id}`,
    user: { id: user.id, name: user.name, email: user.email }
  }),
  dashboard: {
    data: {
      totalBalance: 15420.50,
      income: 5000.00,
      expenses: 3200.25,
      recentTransactions: [
        { id: 1, description: "Grocery Store", amount: -150.00, date: "2026-05-20", category: "Food" },
        { id: 2, description: "Salary", amount: 5000.00, date: "2026-05-15", category: "Income" }
      ]
    }
  }
};

/**
 * Helper to wrap paginated responses in the exact Core API format:
 * { success: true, data: { page, page_size, records, items } }
 */
const wrapPaginated = (items, page = 1, pageSize = 20) => ({
  success: true,
  data: {
    page: Number(page) || 1,
    page_size: Number(pageSize) || 20,
    records: items.length,
    items,
  }
});

/**
 * Helper to parse JSON body safely from Axios request config.
 */
const parseBody = (data) => {
  if (!data) return {};
  if (typeof data === 'string') {
    try {
      return JSON.parse(data);
    } catch {
      return {};
    }
  }
  return data;
};

/**
 * Collects a starting set of category IDs together with all active descendant subcategory IDs
 * recursively using breadth-first traversal so cycle-safe cascading inactivation can be applied.
 *
 * @param {Array<number|string>} seedIds - Initial category identifiers to traverse from.
 * @returns {Set<number>} Set containing all seed IDs and their recursive descendant IDs.
 */
const collectDescendantCategoryIds = (seedIds) => {
  const visited = new Set();
  const queue = [];

  for (const rawId of seedIds) {
    const numId = Number(rawId);
    if (Number.isInteger(numId) && numId > 0 && !visited.has(numId)) {
      visited.add(numId);
      queue.push(numId);
    }
  }

  while (queue.length > 0) {
    const parentId = queue.shift();
    for (const cat of mockUserCategories) {
      const catId = Number(cat.id);
      if (Number(cat.parent_category) === parentId && !visited.has(catId)) {
        visited.add(catId);
        queue.push(catId);
      }
    }
  }

  return visited;
};

/**
 * Resets all mutable in-memory mock collections back to their initial seed state.
 * Primarily used by automated tests to keep scenarios isolated and deterministic.
 */
export const resetMockState = () => {
  mockUserBanks = createInitialMockUserBanks();
  mockUserBankCards = createInitialMockUserBankCards();
  mockUserGoals = createInitialMockUserGoals();
  mockUserCategories = createInitialMockUserCategories();
  mockPaymentTransactions = createInitialMockPaymentTransactions();
};

export const getMockState = () => ({
  users: mockUsers.map(u => ({ email: u.email, password: u.password })),
  dashboard: {
    totalBalance: mockResponses.dashboard.data.totalBalance,
    income: mockResponses.dashboard.data.income,
    expenses: mockResponses.dashboard.data.expenses,
  },
  counts: {
    userBanks: mockUserBanks.filter(b => b.active !== false).length,
    userCards: mockUserBankCards.filter(c => c.active !== false).length,
    goals: mockUserGoals.filter(g => g.active !== false).length,
    categories: mockUserCategories.filter(c => c.active !== false).length,
    transactions: mockPaymentTransactions.length,
  }
});

export const setupMockAdapter = (apiClient, { forceMock = false } = {}) => {
  apiClient.interceptors.request.use((config) => {
    if (!forceMock && !isMockEnabled()) return config;

    const method = (config.method || 'get').toLowerCase();
    const url = config.url || '';
    const params = config.params || {};

    console.log(`[Mock Intercept] ${method.toUpperCase()} ${url}`);

    const error = new Error('mock-intercepted');

    // --- AUTH ENDPOINTS ---
    if (url.includes('/auth/login') || (url.includes('/Authenticator/singin') && !url.includes('/Authenticator/singin-sso'))) {
      const body = parseBody(config.data);
      const user = mockUsers.find(u => u.email === body.email && u.password === body.password);
      if (user) {
        error.mockData = { status: 200, data: mockResponses.loginSuccess(user) };
      } else {
        error.mockData = {
          status: 401,
          data: { success: false, messages: ["Invalid email or password. Check the Mock Guide."] }
        };
      }
    } else if (url.includes('/auth/register') || url.includes('/Users/singup') || url.includes('/User/singup')) {
      const body = parseBody(config.data);
      const exists = mockUsers.find(u => u.email === body.email);
      if (exists) {
        error.mockData = { status: 400, data: { success: false, messages: ["Email already in use."] } };
      } else {
        const newUser = {
          id: mockUsers.length + 1,
          name: body.name || body.fullName || 'New User',
          email: body.email,
          phone: body.phone ? Number(body.phone) : null,
          status: 'ACTIVE',
          password: body.password
        };
        mockUsers.push(newUser);
        error.mockData = { status: 201, data: mockResponses.loginSuccess(newUser) };
      }
    } else if (url.includes('/Authenticator/accept-terms:singup')) {
      error.mockData = {
        status: 200,
        data: {
          success: true,
          data: {
            version: '1.0',
            content: 'Welcome to Nievo EasyFin. By creating an account, you agree to manage your financial data responsibly.',
          }
        }
      };
    } else if (url.includes('/Authenticator/validate:email') || url.includes('/Authenticator/send-validate:email')) {
      error.mockData = { status: 200, data: { success: true, data: 'Email verification processed.' } };
    } else if (url.includes('/auth/change-password') || (url.includes('/password-reset') && method === 'patch')) {
      const body = parseBody(config.data);
      if ((body.pin_token || body.oldPassword) && (body.password || body.newPassword)) {
        const user = mockUsers.find(u => u.email === body.email) || mockUsers[0];
        if (user) {
          user.password = body.password || body.newPassword;
          error.mockData = { status: 200, data: { success: true, message: "Password updated." } };
        } else {
          error.mockData = { status: 404, data: { success: false, messages: ["User not found"] } };
        }
      } else {
        error.mockData = { status: 400, data: { success: false, messages: ["Invalid or missing credentials"] } };
      }
    } else if (url.includes('/auth/forgot-password') || (url.includes('/password-reset') && method === 'post')) {
      error.mockData = { status: 200, data: { success: true, message: "Reset link sent." } };

    // --- ANALYTICS: SUMMARY BALANCE (/api/public/v1/payment/summary-balance) ---
    } else if (url.toLowerCase().includes('/payment/summary-balance') && method === 'get') {
      const allowedKeys = new Set(['page', 'page_size', 'from_date', 'to_date']);
      const unexpectedKeys = Object.keys(params).filter((k) => !allowedKeys.has(k.toLowerCase()));
      const page = Number(params.page);
      const pageSize = Number(params.page_size);
      const fromDateRaw = String(params.from_date ?? '').trim();
      const toDateRaw = String(params.to_date ?? '').trim();
      const isoDateRe = /^\d{4}-(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$/;

      if (unexpectedKeys.length > 0) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Unexpected query filter parameter provided.'],
            errors: 1,
            code: [368],
          },
        };
      } else if (!Number.isInteger(page) || page <= 0) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Page must be greater than zero.'],
            errors: 1,
            code: [364],
          },
        };
      } else if (!Number.isInteger(pageSize) || pageSize <= 0 || pageSize > 50) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Page size must be between 1 and 50.'],
            errors: 1,
            code: [365],
          },
        };
      } else if (!isoDateRe.test(fromDateRaw) || !isoDateRe.test(toDateRaw)) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Both from_date and to_date are required in YYYY-MM-DD format.'],
            errors: 1,
            code: [366],
          },
        };
      } else {
        const [fy, fm, fd] = fromDateRaw.split('-').map(Number);
        const [ty, tm, td] = toDateRaw.split('-').map(Number);
        const fromDt = new Date(Date.UTC(fy, fm - 1, fd));
        const toDt = new Date(Date.UTC(ty, tm - 1, td));
        const maxDay = new Date(Date.UTC(fy + 1, fm, 0)).getUTCDate();
        const maxToDt = new Date(Date.UTC(fy + 1, fm - 1, Math.min(fd, maxDay)));

        if (fromDt.getTime() > toDt.getTime()) {
          error.mockData = {
            status: 400,
            data: {
              error: true,
              messages: ['from_date cannot be greater than to_date.'],
              errors: 1,
              code: [369],
            },
          };
        } else if (toDt.getTime() > maxToDt.getTime()) {
          error.mockData = {
            status: 400,
            data: {
              error: true,
              messages: ['Date range cannot exceed 1 year.'],
              errors: 1,
              code: [370],
            },
          };
        } else {
          const toExclusiveMs = toDt.getTime() + 86400000;
          const byDate = new Map();

          for (const tx of mockPaymentTransactions) {
            const st = String(tx.status ?? '').trim().toLowerCase();
            if (st === 'cancelado' || st === 'cancelled' || st === 'estornado' || st === 'refunded') {
              continue;
            }
            const payDt = new Date(tx.pay_date);
            if (Number.isNaN(payDt.getTime())) continue;
            const payUtcDay = Date.UTC(payDt.getUTCFullYear(), payDt.getUTCMonth(), payDt.getUTCDate());
            if (payUtcDay < fromDt.getTime() || payUtcDay >= toExclusiveMs) continue;

            const dayKey = new Date(payUtcDay).toISOString().slice(0, 10);
            const bucket = byDate.get(dayKey) || { income: 0, outcome: 0 };
            const situationLower = String(tx.situation ?? '').trim().toLowerCase();
            const absAmt = Math.abs(Number(tx.amount) || 0);
            if (situationLower === 'entrada' || (!situationLower && Number(tx.amount) >= 0)) {
              bucket.income = Number((bucket.income + absAmt).toFixed(2));
            } else {
              bucket.outcome = Number((bucket.outcome + absAmt).toFixed(2));
            }
            byDate.set(dayKey, bucket);
          }

          const allDays = Array.from(byDate.entries()).sort((a, b) => b[0].localeCompare(a[0]));
          const totalRecords = allDays.length;
          const startIdx = (page - 1) * pageSize;
          const pagedDays = allDays.slice(startIdx, startIdx + pageSize);

          if (pagedDays.length === 0) {
            error.mockData = {
              status: 200,
              data: {
                success: true,
                code: [372],
                data: {
                  page,
                  page_size: pageSize,
                  records: totalRecords,
                  items: [],
                },
              },
            };
          } else {
            const totalIncome = Number(
              pagedDays.reduce((acc, [, v]) => acc + v.income, 0).toFixed(2)
            );
            const totalOutcome = Number(
              pagedDays.reduce((acc, [, v]) => acc + v.outcome, 0).toFixed(2)
            );
            const details = pagedDays.map(([dateKey, v]) => ({
              [dateKey]: {
                income: v.income,
                outcome: v.outcome,
                total: Number((v.income - v.outcome).toFixed(2)),
              },
            }));

            error.mockData = {
              status: 200,
              data: {
                success: true,
                code: [372],
                data: {
                  page,
                  page_size: pageSize,
                  records: totalRecords,
                  items: [
                    {
                      from_period: fromDateRaw,
                      to_period: toDateRaw,
                      total_income: totalIncome,
                      total_outcome: totalOutcome,
                      total: Number((totalIncome - totalOutcome).toFixed(2)),
                      details,
                    },
                  ],
                },
              },
            };
          }
        }
      }

    // --- ANALYTICS: SUMMARY GOALS (/api/public/v1/payment/summary-goals) ---
    } else if (url.toLowerCase().includes('/payment/summary-goals') && method === 'get') {
      const allowedKeys = new Set([
        'page',
        'page_size',
        'transaction_status_id',
        'transaction_situation_id',
        'start_period',
        'end_period',
      ]);
      const unexpectedKeys = Object.keys(params).filter((k) => !allowedKeys.has(k.toLowerCase()));
      const page = Number(params.page);
      const pageSize = Number(params.page_size);
      const startPeriodRaw = String(params.start_period ?? '').trim();
      const endPeriodRaw = String(params.end_period ?? '').trim();
      const ymRe = /^\d{4}-(0[1-9]|1[0-2])$/;
      const statusFilter =
        params.transaction_status_id !== undefined && params.transaction_status_id !== ''
          ? Number(params.transaction_status_id)
          : null;
      const situationFilter =
        params.transaction_situation_id !== undefined && params.transaction_situation_id !== ''
          ? Number(params.transaction_situation_id)
          : null;

      const statusNameToId = (statusName) => {
        const lower = String(statusName ?? '').trim().toLowerCase();
        if (lower === 'completed' || lower === 'efetivado') return 1;
        if (lower === 'pending' || lower === 'pendente') return 2;
        if (lower === 'scheduled' || lower === 'agendado') return 3;
        if (lower === 'overdue' || lower === 'atrasado') return 4;
        if (lower === 'cancelled' || lower === 'cancelado') return 5;
        if (lower === 'refunded' || lower === 'estornado') return 6;
        return 1;
      };

      const situationNameToId = (situationName, amount) => {
        const lower = String(situationName ?? '').trim().toLowerCase();
        if (lower === 'entrada') return 1;
        if (lower === 'saida' || lower === 'saída') return 2;
        return Number(amount) >= 0 ? 1 : 2;
      };

      if (unexpectedKeys.length > 0) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Unexpected query filter parameter provided.'],
            errors: 1,
            code: [383],
          },
        };
      } else if (!Number.isInteger(page) || page <= 0) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Page must be greater than zero.'],
            errors: 1,
            code: [375],
          },
        };
      } else if (!Number.isInteger(pageSize) || pageSize <= 0 || pageSize > 50) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Page size must be between 1 and 50.'],
            errors: 1,
            code: [376],
          },
        };
      } else if (statusFilter !== null && (!Number.isInteger(statusFilter) || statusFilter < 1 || statusFilter > 6)) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Invalid transaction_status_id value.'],
            errors: 1,
            code: [377],
          },
        };
      } else if (situationFilter !== null && (!Number.isInteger(situationFilter) || situationFilter < 1 || situationFilter > 2)) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['Invalid transaction_situation_id value.'],
            errors: 1,
            code: [378],
          },
        };
      } else if (!ymRe.test(startPeriodRaw) || !ymRe.test(endPeriodRaw)) {
        error.mockData = {
          status: 400,
          data: {
            error: true,
            messages: ['start_period and end_period must follow YYYY-MM format.'],
            errors: 1,
            code: [380],
          },
        };
      } else {
        const [sy, sm] = startPeriodRaw.split('-').map(Number);
        const [ey, em] = endPeriodRaw.split('-').map(Number);
        const startIdxMonth = sy * 12 + (sm - 1);
        const endIdxMonth = ey * 12 + (em - 1);
        const nowUtc = new Date();
        const earliestIdxMonth = (nowUtc.getUTCFullYear() - 2) * 12 + nowUtc.getUTCMonth();

        if (startIdxMonth > endIdxMonth) {
          error.mockData = {
            status: 400,
            data: {
              error: true,
              messages: ['start_period cannot be greater than end_period.'],
              errors: 1,
              code: [384],
            },
          };
        } else if (endIdxMonth - startIdxMonth + 1 > 12) {
          error.mockData = {
            status: 400,
            data: {
              error: true,
              messages: ['Grouped months cannot exceed 12.'],
              errors: 1,
              code: [385],
            },
          };
        } else if (startIdxMonth < earliestIdxMonth) {
          error.mockData = {
            status: 400,
            data: {
              error: true,
              messages: ['start_period exceeds maximum 2-year lookback.'],
              errors: 1,
              code: [386],
            },
          };
        } else {
          const activeGoalsByName = new Map(
            mockUserGoals
              .filter((g) => g.active !== false)
              .map((g) => [String(g.name).toLowerCase(), g])
          );
          const categoriesById = new Map(
            mockUserCategories.map((c) => [Number(c.id), c])
          );
          const categoriesByName = new Map(
            mockUserCategories.map((c) => [String(c.name).toLowerCase(), c])
          );

          const resolveCategoryGoal = (categoryName) => {
            let current = categoriesByName.get(String(categoryName ?? '').toLowerCase());
            const visited = new Set();
            while (current && !visited.has(Number(current.id))) {
              visited.add(Number(current.id));
              if (current.goal_name) {
                const matchedGoal = activeGoalsByName.get(String(current.goal_name).toLowerCase());
                if (matchedGoal) return matchedGoal;
              }
              if (current.parent_category) {
                current = categoriesById.get(Number(current.parent_category));
              } else {
                break;
              }
            }
            return null;
          };

          const goalGroups = new Map();

          for (const tx of mockPaymentTransactions) {
            const txStatusId = statusNameToId(tx.status);
            if (statusFilter !== null) {
              if (txStatusId !== statusFilter) continue;
            } else if (txStatusId === 5 || txStatusId === 6) {
              continue;
            }

            const txSituationId = situationNameToId(tx.situation, tx.amount);
            if (situationFilter !== null && txSituationId !== situationFilter) {
              continue;
            }

            const payDt = new Date(tx.pay_date);
            if (Number.isNaN(payDt.getTime())) continue;
            const periodKey = `${payDt.getUTCFullYear()}-${String(payDt.getUTCMonth() + 1).padStart(2, '0')}`;
            const txMonthIdx = payDt.getUTCFullYear() * 12 + payDt.getUTCMonth();
            if (txMonthIdx < startIdxMonth || txMonthIdx > endIdxMonth) continue;

            const resolvedGoal = resolveCategoryGoal(tx.category);
            if (!resolvedGoal) continue;

            if (!goalGroups.has(resolvedGoal.id)) {
              goalGroups.set(resolvedGoal.id, {
                goal: resolvedGoal,
                periods: new Map(),
              });
            }
            const group = goalGroups.get(resolvedGoal.id);
            if (!group.periods.has(periodKey)) {
              group.periods.set(periodKey, new Map());
            }
            const periodCats = group.periods.get(periodKey);
            const catName = String(tx.category);
            const prevSum = periodCats.get(catName) || 0;
            periodCats.set(catName, Number((prevSum + (Number(tx.amount) || 0)).toFixed(2)));
          }

          const sortedGoals = Array.from(goalGroups.values()).sort((a, b) =>
            a.goal.name.localeCompare(b.goal.name, undefined, { sensitivity: 'base' }) ||
            a.goal.id - b.goal.id
          );
          const totalGoals = sortedGoals.length;
          const startIdx = (page - 1) * pageSize;
          const pagedGoals = sortedGoals.slice(startIdx, startIdx + pageSize);

          if (pagedGoals.length === 0) {
            error.mockData = {
              status: 200,
              data: {
                success: true,
                code: [388],
                data: {
                  page,
                  page_size: pageSize,
                  records: totalGoals,
                  items: [],
                },
              },
            };
          } else {
            const details = pagedGoals.map((entry) => {
              const detailObj = {
                goal_name: entry.goal.name,
                is_percent: Boolean(entry.goal.is_percent),
                goal_amount: Number(entry.goal.amount),
              };
              const sortedPeriodKeys = Array.from(entry.periods.keys()).sort((a, b) =>
                b.localeCompare(a)
              );
              for (const periodKey of sortedPeriodKeys) {
                const catsMap = entry.periods.get(periodKey);
                detailObj[periodKey] = Array.from(catsMap.entries())
                  .sort((a, b) => a[0].localeCompare(b[0], undefined, { sensitivity: 'base' }))
                  .map(([categoryName, amountSum]) => ({
                    transaction_amount_sum: amountSum,
                    category_name: categoryName,
                  }));
              }
              return detailObj;
            });

            error.mockData = {
              status: 200,
              data: {
                success: true,
                code: [388],
                data: {
                  page,
                  page_size: pageSize,
                  records: totalGoals,
                  items: [
                    {
                      from_period: startPeriodRaw,
                      to_period: endPeriodRaw,
                      details,
                    },
                  ],
                },
              },
            };
          }
        }
      }

    // --- DASHBOARD (kept intact for legacy mock reference) ---
    } else if (url.includes('/dashboard')) {
      error.mockData = { status: 200, data: mockResponses.dashboard };

    // --- CORE: USER DETAILS (/api/public/v1/User/details) ---
    } else if (url.includes('/User/details')) {
      const currentUser = mockUsers[mockUsers.length - 1] || mockUsers[0];
      if (!currentUser) {
        error.mockData = {
          status: 404,
          data: {
            success: false,
            messages: ['Please validate the user.'],
          },
        };
      } else {
        error.mockData = {
          status: 200,
          data: {
            success: true,
            data: {
              email: currentUser.email,
              name: currentUser.name,
              phone: currentUser.phone ?? null,
              status: currentUser.status || 'ACTIVE',
              budget_alert: Boolean(currentUser.budget_alert),
            },
          },
        };
      }

    // --- CORE: PATCH USER (/api/public/v1/User) ---
    } else if (/\/User\/?$/i.test(url) && method === 'patch') {
      const body = parseBody(config.data);
      const currentUser = mockUsers[mockUsers.length - 1] || mockUsers[0];
      const fullName = String(body.full_name ?? '').trim();
      const phone = body.phone === null || body.phone === undefined || body.phone === '' ? null : Number(body.phone);

      if (!currentUser) {
        error.mockData = {
          status: 404,
          data: {
            success: false,
            messages: ['Please validate the user.'],
          },
        };
      } else if (!fullName) {
        error.mockData = {
          status: 400,
          data: {
            success: false,
            messages: ["'Full Name' must not be empty."],
          },
        };
      } else if (phone !== null && (Number.isNaN(phone) || String(phone).length !== 11)) {
        error.mockData = {
          status: 400,
          data: {
            success: false,
            messages: ['Invalid phone, must be null or with size equals to 11.'],
          },
        };
      } else {
        currentUser.name = fullName;
        currentUser.phone = phone;
        currentUser.budget_alert = Boolean(body.budget_alert);
        error.mockData = {
          status: 200,
          data: {
            success: true,
            data: 'Updated with sucess.',
          },
        };
      }

    // --- CORE: USER BANKS (/api/public/v1/User/banks) ---
    } else if (url.includes('/User/banks')) {
      if (method === 'get') {
        error.mockData = {
          status: 200,
          data: {
            success: true,
            data: mockUserBanks.filter((ub) => ub.active !== false),
          },
        };
      } else if (method === 'post') {
        const body = parseBody(config.data);
        const catalogBank = mockCatalogBanks.find(
          b => b.name.toLowerCase() === (body.bank_name || '').toLowerCase() && Number(b.bank_type) === Number(body.bank_type)
        ) || mockCatalogBanks.find(b => b.name.toLowerCase() === (body.bank_name || '').toLowerCase());

        if (!catalogBank) {
          error.mockData = { status: 404, data: { success: false, messages: ['Selected bank institution was not found in the catalog.'] } };
        } else {
          const exists = mockUserBanks.find(
            ub => ub.active !== false && ub.name.toLowerCase() === catalogBank.name.toLowerCase()
          );
          if (exists) {
            error.mockData = { status: 400, data: { success: false, messages: ['This bank account is already linked to your profile.'] } };
          } else {
            const newEntry = {
              id: mockUserBanks.length + 1,
              bank_id: catalogBank.bank_id,
              name: catalogBank.name,
              nick_name: body.nickname || `${catalogBank.name} Account`,
              bank_type: catalogBank.bank_type_name,
              active: true,
            };
            mockUserBanks = [...mockUserBanks, newEntry];
            error.mockData = { status: 200, data: { success: true, data: 'User bank account linked successfully.' } };
          }
        }
      } else if (method === 'put') {
        const body = parseBody(config.data);
        const trimmedNickname = String(body.nickname ?? '').trim();
        const bankIndex = mockUserBanks.findIndex(
          (ub) =>
            ub.active !== false &&
            (Number(ub.bank_id) === Number(body.bank_id) || Number(ub.id) === Number(body.bank_id))
        );
        if (bankIndex === -1) {
          error.mockData = {
            status: 404,
            data: { error: true, messages: ['Linked bank account not found.'], errors: 1 },
          };
        } else if (trimmedNickname.length < 1 || trimmedNickname.length > 150) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Account nickname must be between 1 and 150 characters.'], errors: 1 },
          };
        } else {
          mockUserBanks = mockUserBanks.map((ub, idx) =>
            idx === bankIndex ? { ...ub, nick_name: trimmedNickname } : ub
          );
          error.mockData = {
            status: 200,
            data: {
              success: true,
              data: { code: 200, message: 'User bank updated successfully.' },
            },
          };
        }
      } else if (method === 'delete') {
        const bankName = String(params.bank_name ?? '').trim();
        if (!bankName) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Bank account nickname is required.'], errors: 1 },
          };
        } else {
          const bankIndex = mockUserBanks.findIndex(
            (ub) =>
              ub.active !== false &&
              String(ub.nick_name ?? '').trim().toLowerCase() === bankName.toLowerCase()
          );
          if (bankIndex === -1) {
            error.mockData = {
              status: 404,
              data: { error: true, messages: ['Linked bank account not found.'], errors: 1 },
            };
          } else {
            const targetBank = mockUserBanks[bankIndex];
            const targetBankNickLower = String(targetBank.nick_name ?? '').trim().toLowerCase();
            const targetBankNameLower = String(targetBank.name ?? '').trim().toLowerCase();

            mockUserBanks = mockUserBanks.map((ub, idx) =>
              idx === bankIndex ? { ...ub, active: false } : ub
            );

            const affectedCardNicknames = new Set();
            mockUserBankCards = mockUserBankCards.map((card) => {
              const belongsToBank =
                Number(card.bank_id) === Number(targetBank.bank_id) ||
                String(card.bank_name ?? '').trim().toLowerCase() === targetBankNameLower;
              if (belongsToBank) {
                affectedCardNicknames.add(
                  String(card.user_bank_card_nickname ?? '').trim().toLowerCase()
                );
                return { ...card, active: false };
              }
              return card;
            });

            mockPaymentTransactions = mockPaymentTransactions.map((tx) => {
              const txBankNick = String(tx.user_bank_nickname ?? '').trim().toLowerCase();
              const txBankName = String(tx.bank_name ?? '').trim().toLowerCase();
              const txCardName = String(tx.user_card_name ?? '').trim().toLowerCase();
              const linkedToBank =
                (targetBankNickLower && txBankNick === targetBankNickLower) ||
                (targetBankNameLower && txBankName === targetBankNameLower) ||
                (txCardName && affectedCardNicknames.has(txCardName));
              return linkedToBank ? { ...tx, status: 'Cancelado' } : tx;
            });

            error.mockData = {
              status: 200,
              data: {
                success: true,
                data: { code: 293, message: 'User bank account removed successfully.' },
              },
            };
          }
        }
      }

    // --- CORE: USER BANK CARDS (/api/public/v1/User/bank-card) ---
    } else if (url.includes('/User/bank-card')) {
      if (method === 'get') {
        let filtered = [...mockUserBankCards];
        if (params.bank_id) {
          filtered = filtered.filter(c => Number(c.bank_id) === Number(params.bank_id));
        }
        if (params.flag) {
          filtered = filtered.filter(c => c.bank_card_flag.toLowerCase() === String(params.flag).toLowerCase());
        }
        if (params.active !== undefined) {
          const isActive = String(params.active) === 'true';
          filtered = filtered.filter(c => c.active === isActive);
        }
        error.mockData = { status: 200, data: wrapPaginated(filtered, params.page, params.page_size) };
      } else if (method === 'post') {
        const body = parseBody(config.data);
        const bank = mockCatalogBanks.find(b => Number(b.bank_id) === Number(body.bank_id));
        const catalogCard = mockCatalogBankCards.find(c => Number(c.id) === Number(body.card_id));
        if (!bank || !catalogCard) {
          error.mockData = { status: 404, data: { success: false, messages: ['Bank or card catalog product not found.'] } };
        } else {
          const newCard = {
            user_bank_card_id: mockUserBankCards.length + 1,
            user_bank_card_nickname: body.nickname || catalogCard.card_name,
            active: true,
            expired_at: body.expire_at || '2029-12-31T00:00:00Z',
            bank_name: bank.name,
            bank_id: bank.bank_id,
            bank_card_name: catalogCard.card_name,
            bank_card_type: catalogCard.card_type,
            bank_card_flag: catalogCard.card_flag,
          };
          mockUserBankCards = [...mockUserBankCards, newCard];
          error.mockData = { status: 200, data: { success: true, data: 'User card registered successfully.' } };
        }
      } else if (method === 'put') {
        const body = parseBody(config.data);
        const trimmedNickname = String(body.nickname ?? '').trim();
        const parsedExpire = body.expire_at ? new Date(body.expire_at) : null;
        const todayEnd = new Date();
        todayEnd.setUTCHours(23, 59, 59, 999);
        const cardIndex = mockUserBankCards.findIndex(
          (c) => Number(c.user_bank_card_id) === Number(body.id)
        );

        if (cardIndex === -1) {
          error.mockData = {
            status: 404,
            data: { error: true, messages: ['User bank card not found.'], errors: 1 },
          };
        } else if (trimmedNickname.length < 1 || trimmedNickname.length > 150) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Card nickname must be between 1 and 150 characters.'], errors: 1 },
          };
        } else if (!parsedExpire || Number.isNaN(parsedExpire.getTime()) || parsedExpire <= todayEnd) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Expiration date must be in the future.'], errors: 1 },
          };
        } else {
          mockUserBankCards = mockUserBankCards.map((c, idx) =>
            idx === cardIndex
              ? {
                  ...c,
                  user_bank_card_nickname: trimmedNickname,
                  expired_at: parsedExpire.toISOString(),
                }
              : c
          );
          error.mockData = {
            status: 200,
            data: {
              success: true,
              data: { code: 200, message: 'User bank card updated successfully.' },
            },
          };
        }
      } else if (method === 'delete') {
        const cardId = Number(params.user_bank_card_id);
        if (!Number.isInteger(cardId) || cardId <= 0) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Invalid user bank card identifier.'], errors: 1 },
          };
        } else {
          const cardIndex = mockUserBankCards.findIndex(
            (c) => Number(c.user_bank_card_id) === cardId && c.active !== false
          );
          if (cardIndex === -1) {
            error.mockData = {
              status: 404,
              data: { error: true, messages: ['User bank card not found.'], errors: 1 },
            };
          } else {
            const targetCard = mockUserBankCards[cardIndex];
            const targetCardNickLower = String(targetCard.user_bank_card_nickname ?? '')
              .trim()
              .toLowerCase();

            mockUserBankCards = mockUserBankCards.map((c, idx) =>
              idx === cardIndex ? { ...c, active: false } : c
            );

            mockPaymentTransactions = mockPaymentTransactions.map((tx) => {
              const txCardName = String(tx.user_card_name ?? '').trim().toLowerCase();
              return targetCardNickLower && txCardName === targetCardNickLower
                ? { ...tx, status: 'Cancelado' }
                : tx;
            });

            error.mockData = {
              status: 200,
              data: {
                success: true,
                data: { code: 300, message: 'User bank card removed successfully.' },
              },
            };
          }
        }
      }

    // --- CORE: USER GOALS (/api/public/v1/User/goal) ---
    } else if (url.includes('/User/goal')) {
      if (method === 'get') {
        let filtered = [...mockUserGoals];
        if (params.active !== undefined) {
          const isActive = String(params.active) === 'true';
          filtered = filtered.filter(g => g.active === isActive);
        }
        error.mockData = { status: 200, data: wrapPaginated(filtered, params.page, params.page_size) };
      } else if (method === 'post') {
        const body = parseBody(config.data);
        if (!body.name || Number(body.amount) <= 0) {
          error.mockData = { status: 400, data: { success: false, messages: ['Please provide a valid goal name and positive amount.'] } };
        } else if (mockUserGoals.some(g => g.name.toLowerCase() === body.name.toLowerCase() && g.active)) {
          error.mockData = { status: 400, data: { success: false, messages: ['An active goal with this name already exists.'] } };
        } else {
          const newGoal = {
            id: mockUserGoals.length + 1,
            name: body.name,
            description: body.description || '',
            amount: Number(body.amount),
            is_percent: Boolean(body.is_percent),
            active: true,
            expire_at: body.expire_at || '2027-12-31T00:00:00Z',
            created_at: new Date().toISOString(),
            updated_at: new Date().toISOString(),
          };
          mockUserGoals = [newGoal, ...mockUserGoals];
          error.mockData = { status: 200, data: { success: true, data: 'Goal created successfully.' } };
        }
      } else if (method === 'patch') {
        const body = parseBody(config.data);
        const goalIndex = mockUserGoals.findIndex((g) => Number(g.id) === Number(body.id));
        if (goalIndex === -1) {
          error.mockData = {
            status: 404,
            data: { error: true, messages: ['Goal not found.'], errors: 1 },
          };
        } else {
          const current = mockUserGoals[goalIndex];
          const nextName = body.name !== undefined ? String(body.name).trim() : current.name;
          const nextDesc = body.description !== undefined ? String(body.description).trim() : current.description;
          const nextIsPercent = body.is_percent !== undefined ? Boolean(body.is_percent) : current.is_percent;
          const nextAmount = body.amount !== undefined ? Number(body.amount) : current.amount;
          const nextExpire = body.expire_at !== undefined ? new Date(body.expire_at) : null;
          const todayEnd = new Date();
          todayEnd.setUTCHours(23, 59, 59, 999);

          if (body.name !== undefined && (nextName.length < 2 || nextName.length > 99)) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Goal name must be between 2 and 99 characters.'], errors: 1 },
            };
          } else if (
            body.name !== undefined &&
            mockUserGoals.some(
              (g, idx) => idx !== goalIndex && g.active && g.name.toLowerCase() === nextName.toLowerCase()
            )
          ) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['An active goal with this name already exists.'], errors: 1 },
            };
          } else if (body.description !== undefined && nextDesc.length > 255) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Description must be at most 255 characters.'], errors: 1 },
            };
          } else if (!Number.isInteger(nextAmount) || nextAmount <= 0 || (nextIsPercent && nextAmount > 100)) {
            error.mockData = {
              status: 400,
              data: {
                error: true,
                messages: [
                  nextIsPercent
                    ? 'Percentage target must be an integer between 1 and 100.'
                    : 'Target amount must be a positive integer.',
                ],
                errors: 1,
              },
            };
          } else if (body.expire_at !== undefined && (!nextExpire || Number.isNaN(nextExpire.getTime()) || nextExpire <= todayEnd)) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Target completion date must be in the future.'], errors: 1 },
            };
          } else {
            mockUserGoals = mockUserGoals.map((g, idx) =>
              idx === goalIndex
                ? {
                    ...g,
                    name: nextName,
                    description: nextDesc,
                    amount: nextAmount,
                    is_percent: nextIsPercent,
                    expire_at: nextExpire ? nextExpire.toISOString() : g.expire_at,
                    updated_at: new Date().toISOString(),
                  }
                : g
            );
            error.mockData = {
              status: 200,
              data: {
                success: true,
                data: { code: 200, message: 'User goal updated successfully.' },
              },
            };
          }
        }
      } else if (method === 'delete') {
        const goalId = Number(params.id);
        if (!Number.isInteger(goalId) || goalId <= 0) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Invalid goal identifier.'], errors: 1 },
          };
        } else {
          const goalIndex = mockUserGoals.findIndex(
            (g) => Number(g.id) === goalId && g.active !== false
          );
          if (goalIndex === -1) {
            error.mockData = {
              status: 404,
              data: { error: true, messages: ['Goal not found.'], errors: 1 },
            };
          } else {
            const targetGoal = mockUserGoals[goalIndex];
            const targetGoalNameLower = String(targetGoal.name ?? '').trim().toLowerCase();
            const now = new Date().toISOString();

            mockUserGoals = mockUserGoals.map((g, idx) =>
              idx === goalIndex ? { ...g, active: false, updated_at: now } : g
            );

            const directCategoryIds = mockUserCategories
              .filter(
                (c) =>
                  c.active !== false &&
                  String(c.goal_name ?? '').trim().toLowerCase() === targetGoalNameLower
              )
              .map((c) => Number(c.id));

            const affectedCategoryIds = collectDescendantCategoryIds(directCategoryIds);
            mockUserCategories = mockUserCategories.map((c) =>
              affectedCategoryIds.has(Number(c.id))
                ? { ...c, active: false, updated_at: now }
                : c
            );

            error.mockData = {
              status: 200,
              data: {
                success: true,
                data: { code: 307, message: 'User goal removed successfully.' },
              },
            };
          }
        }
      }

    // --- CORE: USER CATEGORIES (/api/public/v1/User/category) ---
    } else if (url.includes('/User/category')) {
      if (method === 'get') {
        let filtered = [...mockUserCategories];
        if (params.active !== undefined) {
          const isActive = String(params.active) === 'true';
          filtered = filtered.filter(c => c.active === isActive);
        }
        error.mockData = { status: 200, data: wrapPaginated(filtered, params.page, params.page_size) };
      } else if (method === 'post') {
        const body = parseBody(config.data);
        const hasGoal = body.goal !== null && body.goal !== undefined && Number(body.goal) > 0;
        const hasParent = body.parent_category !== null && body.parent_category !== undefined && Number(body.parent_category) > 0;

        if ((hasGoal && hasParent) || (!hasGoal && !hasParent)) {
          error.mockData = {
            status: 400,
            data: {
              success: false,
              messages: ['A category must be linked exclusively to either a Goal OR a Parent Category.']
            }
          };
        } else if (mockUserCategories.some(c => c.name.toLowerCase() === (body.name || '').toLowerCase() && c.active)) {
          error.mockData = { status: 400, data: { success: false, messages: ['Category with this name already exists.'] } };
        } else {
          const linkedGoal = hasGoal ? mockUserGoals.find(g => Number(g.id) === Number(body.goal)) : null;
          const newCat = {
            id: String(mockUserCategories.length + 1),
            name: body.name,
            description: body.description || '',
            active: true,
            parent_category: hasParent ? Number(body.parent_category) : null,
            goal_name: linkedGoal ? linkedGoal.name : '',
            goal_description: linkedGoal ? linkedGoal.description : '',
            created_at: new Date().toISOString(),
            updated_at: new Date().toISOString(),
          };
          mockUserCategories = [newCat, ...mockUserCategories];
          error.mockData = { status: 200, data: { success: true, data: 'Category created successfully.' } };
        }
      } else if (method === 'patch') {
        const body = parseBody(config.data);
        const catIndex = mockUserCategories.findIndex((c) => String(c.id) === String(body.id));
        if (catIndex === -1) {
          error.mockData = {
            status: 404,
            data: { error: true, messages: ['Category not found.'], errors: 1 },
          };
        } else {
          const current = mockUserCategories[catIndex];
          const hasGoal = body.goal !== null && body.goal !== undefined && Number(body.goal) > 0;
          const hasParent =
            body.parent_category !== null &&
            body.parent_category !== undefined &&
            Number(body.parent_category) > 0;
          const nextName = body.name !== undefined ? String(body.name).trim() : current.name;
          const nextDesc = body.description !== undefined ? String(body.description).trim() : current.description;

          if (hasGoal && hasParent) {
            error.mockData = {
              status: 400,
              data: {
                error: true,
                messages: ['A category must be linked exclusively to either a Goal OR a Parent Category.'],
                errors: 1,
              },
            };
          } else if (hasParent && Number(body.parent_category) === Number(current.id)) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['A category cannot be its own parent.'], errors: 1 },
            };
          } else if (body.name !== undefined && (nextName.length < 2 || nextName.length > 99)) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Category name must be between 2 and 99 characters.'], errors: 1 },
            };
          } else if (
            body.name !== undefined &&
            mockUserCategories.some(
              (c, idx) => idx !== catIndex && c.active && c.name.toLowerCase() === nextName.toLowerCase()
            )
          ) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Category with this name already exists.'], errors: 1 },
            };
          } else if (body.description !== undefined && nextDesc.length > 255) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Description must be at most 255 characters.'], errors: 1 },
            };
          } else {
            let nextParent = current.parent_category;
            let nextGoalName = current.goal_name;
            let nextGoalDesc = current.goal_description;

            if (hasGoal) {
              const linkedGoal = mockUserGoals.find((g) => Number(g.id) === Number(body.goal));
              if (!linkedGoal) {
                error.mockData = {
                  status: 404,
                  data: { error: true, messages: ['Target financial goal not found.'], errors: 1 },
                };
              } else {
                nextParent = null;
                nextGoalName = linkedGoal.name;
                nextGoalDesc = linkedGoal.description;
              }
            } else if (hasParent) {
              const linkedParent = mockUserCategories.find(
                (c) => Number(c.id) === Number(body.parent_category)
              );
              if (!linkedParent) {
                error.mockData = {
                  status: 404,
                  data: { error: true, messages: ['Parent category not found.'], errors: 1 },
                };
              } else {
                nextParent = Number(body.parent_category);
                nextGoalName = '';
                nextGoalDesc = '';
              }
            }

            if (!error.mockData) {
              mockUserCategories = mockUserCategories.map((c, idx) =>
                idx === catIndex
                  ? {
                      ...c,
                      name: nextName,
                      description: nextDesc,
                      parent_category: nextParent,
                      goal_name: nextGoalName,
                      goal_description: nextGoalDesc,
                      updated_at: new Date().toISOString(),
                    }
                  : c
              );
              error.mockData = {
                status: 200,
                data: {
                  success: true,
                  data: { code: 200, message: 'User category updated successfully.' },
                },
              };
            }
          }
        }
      } else if (method === 'delete') {
        const catId = Number(params.id);
        if (!Number.isInteger(catId) || catId <= 0) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Invalid category identifier.'], errors: 1 },
          };
        } else {
          const catIndex = mockUserCategories.findIndex(
            (c) => Number(c.id) === catId && c.active !== false
          );
          if (catIndex === -1) {
            error.mockData = {
              status: 404,
              data: { error: true, messages: ['Category not found.'], errors: 1 },
            };
          } else {
            const now = new Date().toISOString();
            const affectedCategoryIds = collectDescendantCategoryIds([catId]);

            mockUserCategories = mockUserCategories.map((c) =>
              affectedCategoryIds.has(Number(c.id))
                ? { ...c, active: false, updated_at: now }
                : c
            );

            error.mockData = {
              status: 200,
              data: {
                success: true,
                data: { code: 314, message: 'User category removed successfully.' },
              },
            };
          }
        }
      }

    // --- CORE: BANK CATALOG (/api/public/v1/Bank/card & /api/public/v1/Bank) ---
    } else if (url.includes('/Bank/card')) {
      let filtered = [...mockCatalogBankCards];
      if (params.bank) {
        filtered = filtered.filter(c => Number(c.bank_id) === Number(params.bank));
      }
      if (params.card_type) {
        filtered = filtered.filter(c => Number(c.card_type_id) === Number(params.card_type));
      }
      if (params.flag) {
        filtered = filtered.filter(c => c.card_flag.toLowerCase() === String(params.flag).toLowerCase());
      }
      error.mockData = { status: 200, data: wrapPaginated(filtered, params.page, params.page_size) };
    } else if (url.includes('/Bank')) {
      error.mockData = { status: 200, data: wrapPaginated(mockCatalogBanks, params.page, params.page_size) };

    // --- CORE: CARD METADATA (/api/public/v1/Card/type & /api/public/v1/Card/flag) ---
    } else if (url.includes('/Card/type')) {
      error.mockData = { status: 200, data: wrapPaginated(mockCardTypes, params.page, params.page_size) };
    } else if (url.includes('/Card/flag')) {
      error.mockData = { status: 200, data: wrapPaginated(mockCardFlags, params.page, params.page_size) };

    // --- CORE: PAYMENT & TRANSACTIONS (/api/public/v1/Payment...) ---
    } else if (url.includes('/Payment/status')) {
      error.mockData = { status: 200, data: wrapPaginated(mockTransactionStatuses, params.page, params.page_size) };
    } else if (url.includes('/Payment/situation')) {
      error.mockData = { status: 200, data: wrapPaginated(mockTransactionSituations, params.page, params.page_size) };
    } else if (url.includes('/Payment/type')) {
      error.mockData = { status: 200, data: wrapPaginated(mockTransactionTypes, params.page, params.page_size) };
    } else if (url.includes('/Payment/scheduler')) {
      error.mockData = { status: 200, data: wrapPaginated(mockSchedulers, params.page, params.page_size) };
    } else if (url.includes('/Payment')) {
      if (method === 'get') {
        let filtered = [...mockPaymentTransactions];
        if (params.transaction_status_id) {
          const st = mockTransactionStatuses.find(s => Number(s.id) === Number(params.transaction_status_id));
          if (st) filtered = filtered.filter(t => t.status === st.name);
        }
        if (params.transaction_situation_id) {
          const sit = mockTransactionSituations.find(s => Number(s.id) === Number(params.transaction_situation_id));
          if (sit) filtered = filtered.filter(t => t.situation === sit.name);
        }
        if (params.transaction_type_id) {
          const tp = mockTransactionTypes.find(t => Number(t.id) === Number(params.transaction_type_id));
          if (tp) filtered = filtered.filter(t => t.type === tp.name);
        }
        if (params.category) {
          const cat = mockUserCategories.find(c => String(c.id) === String(params.category));
          if (cat) filtered = filtered.filter(t => t.category === cat.name);
        }
        if (params.user_bank_card) {
          const uCard = mockUserBankCards.find(c => Number(c.user_bank_card_id) === Number(params.user_bank_card));
          if (uCard) filtered = filtered.filter(t => t.user_card_name === uCard.user_bank_card_nickname);
        }
        if (params.scheduler_exists !== undefined && params.scheduler_exists !== '') {
          const hasSched = String(params.scheduler_exists) === 'true';
          filtered = filtered.filter(t => hasSched ? Boolean(t.cron_tab) : !t.cron_tab);
        }
        error.mockData = { status: 200, data: wrapPaginated(filtered, params.page, params.page_size) };
      } else if (method === 'post') {
        const body = parseBody(config.data);
        const normalizedAmountStr = String(body.amount ?? '').trim().replace(',', '.');
        const parsedAmount = Number.parseFloat(normalizedAmountStr);

        if (
          Number.isNaN(parsedAmount) ||
          parsedAmount <= 0 ||
          !/^\d+(\.\d{1,2})?$/.test(normalizedAmountStr)
        ) {
          error.mockData = {
            status: 400,
            data: {
              success: false,
              messages: ["'Amount' must be greater than '0.00' and contain at most 2 decimal places."],
            },
          };
        } else {
          const st = mockTransactionStatuses.find(s => Number(s.id) === Number(body.transaction_status)) || mockTransactionStatuses[0];
          const sit = mockTransactionSituations.find(s => Number(s.id) === Number(body.transaction_situation)) || mockTransactionSituations[0];
          const tp = mockTransactionTypes.find(t => Number(t.id) === Number(body.transaction_type)) || mockTransactionTypes[0];
          const sched = Number(body.scheduler) > 0 ? mockSchedulers.find(s => Number(s.id) === Number(body.scheduler)) : null;
          const userBank = mockUserBanks.find(b => Number(b.bank_id) === Number(body.bank) || Number(b.id) === Number(body.bank)) || mockUserBanks[0];
          const userCard = Number(body.card) > 0
            ? mockUserBankCards.find(c => Number(c.user_bank_card_id) === Number(body.card))
            : null;

          const financialAmount = Number(parsedAmount.toFixed(2));
          const signedAmount = sit.name === 'Saida' ? -Math.abs(financialAmount) : Math.abs(financialAmount);

          const newTx = {
            id: `mock-tx-${Date.now()}`,
            name: body.name,
            description: body.description,
            amount: signedAmount,
            cron_tab: sched?.cron_tab || '',
            status: st.name,
            situation: sit.name,
            type: tp.name,
            category: body.category_name,
            pay_date: body.pay_date || new Date().toISOString(),
            user_card_name: userCard ? userCard.user_bank_card_nickname : '',
            user_bank_nickname: userBank ? userBank.nick_name : 'Main Account',
            bank_name: userBank ? userBank.name : 'Itaú Unibanco',
            created_at: new Date().toISOString(),
          };
          mockPaymentTransactions = [newTx, ...mockPaymentTransactions];
          error.mockData = { status: 201, data: { success: true, data: 'Payment transaction created successfully.' } };
        }
      } else if (method === 'patch') {
        const body = parseBody(config.data);
        const txIndex = mockPaymentTransactions.findIndex((t) => String(t.id) === String(body.id));
        if (txIndex === -1) {
          error.mockData = {
            status: 404,
            data: { error: true, messages: ['Payment transaction not found.'], errors: 1 },
          };
        } else {
          const current = mockPaymentTransactions[txIndex];
          const nextName = body.name !== undefined ? String(body.name).trim() : current.name;
          const nextDesc = body.description !== undefined ? String(body.description).trim() : current.description;
          let amountValid = true;
          let nextAbsAmount = Math.abs(Number(current.amount) || 0);

          if (body.amount !== undefined) {
            const normalizedAmountStr = String(body.amount ?? '').trim().replace(',', '.');
            const parsedAmount = Number.parseFloat(normalizedAmountStr);
            if (
              Number.isNaN(parsedAmount) ||
              parsedAmount <= 0 ||
              !/^\d+(\.\d{1,2})?$/.test(normalizedAmountStr)
            ) {
              amountValid = false;
            } else {
              nextAbsAmount = Number(parsedAmount.toFixed(2));
            }
          }

          if (body.name !== undefined && (nextName.length < 1 || nextName.length > 150)) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Transaction title must be between 1 and 150 characters.'], errors: 1 },
            };
          } else if (body.description !== undefined && nextDesc.length > 255) {
            error.mockData = {
              status: 400,
              data: { error: true, messages: ['Description must be at most 255 characters.'], errors: 1 },
            };
          } else if (!amountValid) {
            error.mockData = {
              status: 400,
              data: {
                error: true,
                messages: ["'Amount' must be greater than '0.00' and contain at most 2 decimal places."],
                errors: 1,
              },
            };
          } else {
            const nextStatusObj =
              body.transaction_status !== undefined
                ? mockTransactionStatuses.find((s) => Number(s.id) === Number(body.transaction_status))
                : null;
            const nextSituationObj =
              body.transaction_situation !== undefined
                ? mockTransactionSituations.find((s) => Number(s.id) === Number(body.transaction_situation))
                : null;
            const nextTypeObj =
              body.transaction_type !== undefined
                ? mockTransactionTypes.find((t) => Number(t.id) === Number(body.transaction_type))
                : null;
            const nextBankObj =
              body.bank !== undefined
                ? mockUserBanks.find(
                    (b) => Number(b.bank_id) === Number(body.bank) || Number(b.id) === Number(body.bank)
                  )
                : null;

            let nextCardName = current.user_card_name;
            if (body.card !== undefined) {
              if (Number(body.card) === 0 || body.card === null) {
                nextCardName = '';
              } else {
                const matchedCard = mockUserBankCards.find(
                  (c) => Number(c.user_bank_card_id) === Number(body.card)
                );
                if (matchedCard) nextCardName = matchedCard.user_bank_card_nickname;
              }
            }

            let nextCronTab = current.cron_tab;
            if (body.scheduler !== undefined) {
              if (Number(body.scheduler) === 0 || body.scheduler === null) {
                nextCronTab = '';
              } else {
                const matchedSched = mockSchedulers.find((s) => Number(s.id) === Number(body.scheduler));
                nextCronTab = matchedSched?.cron_tab || '';
              }
            }

            const effectiveSituation = nextSituationObj ? nextSituationObj.name : current.situation;
            const signedAmount =
              String(effectiveSituation || '').toLowerCase() === 'saida'
                ? -Math.abs(nextAbsAmount)
                : Math.abs(nextAbsAmount);

            mockPaymentTransactions = mockPaymentTransactions.map((t, idx) =>
              idx === txIndex
                ? {
                    ...t,
                    name: nextName,
                    description: nextDesc,
                    amount: signedAmount,
                    status: nextStatusObj ? nextStatusObj.name : t.status,
                    situation: effectiveSituation,
                    type: nextTypeObj ? nextTypeObj.name : t.type,
                    category: body.category_name !== undefined ? body.category_name : t.category,
                    pay_date: body.pay_date !== undefined ? body.pay_date : t.pay_date,
                    user_card_name: nextCardName,
                    user_bank_nickname: nextBankObj ? nextBankObj.nick_name : t.user_bank_nickname,
                    bank_name: nextBankObj ? nextBankObj.name : t.bank_name,
                    cron_tab: nextCronTab,
                  }
                : t
            );

            error.mockData = {
              status: 200,
              data: {
                success: true,
                data: { code: 200, message: 'Payment transaction updated successfully.' },
              },
            };
          }
        }
      } else if (method === 'delete') {
        const txId = String(params.id ?? '').trim();
        if (!txId) {
          error.mockData = {
            status: 400,
            data: { error: true, messages: ['Transaction identifier is required.'], errors: 1 },
          };
        } else {
          const txIndex = mockPaymentTransactions.findIndex((t) => String(t.id) === txId);
          if (txIndex === -1) {
            error.mockData = {
              status: 404,
              data: { error: true, messages: ['Payment transaction not found.'], errors: 1 },
            };
          } else {
            const currentTx = mockPaymentTransactions[txIndex];
            const currentStatus = String(currentTx.status ?? '').trim().toLowerCase();
            if (currentStatus === 'cancelado' || currentStatus === 'cancelled') {
              error.mockData = {
                status: 400,
                data: {
                  error: true,
                  messages: ['Payment transaction is already cancelled.'],
                  errors: 1,
                },
              };
            } else {
              mockPaymentTransactions = mockPaymentTransactions.map((t, idx) =>
                idx === txIndex ? { ...t, status: 'Cancelado' } : t
              );
              error.mockData = {
                status: 200,
                data: {
                  success: true,
                  data: { code: 322, message: 'Payment transaction cancelled successfully.' },
                },
              };
            }
          }
        }
      }
    } else {
      error.mockData = { status: 200, data: { success: true } };
    }

    return Promise.reject(error);
  });

  apiClient.interceptors.response.use(
    (response) => response,
    (error) => {
      if (error.message === 'mock-intercepted') {
        return Promise.resolve(error.mockData);
      }
      return Promise.reject(error);
    }
  );
};
