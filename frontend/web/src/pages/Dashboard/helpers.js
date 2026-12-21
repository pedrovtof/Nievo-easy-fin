/**
 * Pure domain helpers, strict query builders, validators, response normalizers,
 * and Brazilian Real (BRL) formatters for the Analytics Dashboard (`summary-balance` & `summary-goals`).
 */

export const DEFAULT_BALANCE_PAGE_SIZE = 15;
export const DEFAULT_GOALS_PAGE_SIZE = 6;
export const MAX_ANALYTICS_PAGE_SIZE = 50;
export const MAX_GOALS_MONTHS = 12;
export const MAX_GOALS_LOOKBACK_YEARS = 2;

export const BALANCE_PAGE_SIZE_OPTIONS = Object.freeze([7, 15, 30, 50]);
export const GOALS_PAGE_SIZE_OPTIONS = Object.freeze([3, 6, 12, 25]);
export const BALANCE_PRESET_KEYS = Object.freeze(['7d', '30d', '90d', '365d']);

/**
 * Supported `EnumTransactionStatus` numeric identifiers matching the backend contract.
 */
export const TRANSACTION_STATUS_IDS = Object.freeze([1, 2, 3, 4, 5, 6]);

/**
 * Supported `EnumTransactionSituation` numeric identifiers matching the backend contract.
 */
export const TRANSACTION_SITUATION_IDS = Object.freeze([1, 2]);

const ISO_DATE_PATTERN = /^\d{4}-(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$/;
const YEAR_MONTH_PATTERN = /^\d{4}-(0[1-9]|1[0-2])$/;

/**
 * Formats a UTC Date instance as `YYYY-MM-DD`.
 *
 * @param {Date} date - Date object to format.
 * @returns {string} ISO date string (`YYYY-MM-DD`).
 */
export const formatIsoDateUTC = (date) => {
  const year = date.getUTCFullYear();
  const month = String(date.getUTCMonth() + 1).padStart(2, '0');
  const day = String(date.getUTCDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};

/**
 * Formats a UTC Date instance as `YYYY-MM`.
 *
 * @param {Date} date - Date object to format.
 * @returns {string} Year-month string (`YYYY-MM`).
 */
export const formatYearMonthUTC = (date) => {
  const year = date.getUTCFullYear();
  const month = String(date.getUTCMonth() + 1).padStart(2, '0');
  return `${year}-${month}`;
};

/**
 * Strictly parses a `YYYY-MM-DD` string into a UTC Date without rollover acceptance
 * (e.g., rejects `2026-02-31`).
 *
 * @param {string} value - Candidate ISO date string.
 * @returns {Date|null} Parsed UTC Date at midnight or null when invalid.
 */
export const parseStrictIsoDate = (value) => {
  if (typeof value !== 'string' || !ISO_DATE_PATTERN.test(value.trim())) {
    return null;
  }
  const [year, month, day] = value.trim().split('-').map(Number);
  const parsed = new Date(Date.UTC(year, month - 1, day));
  if (
    parsed.getUTCFullYear() !== year ||
    parsed.getUTCMonth() !== month - 1 ||
    parsed.getUTCDate() !== day
  ) {
    return null;
  }
  return parsed;
};

/**
 * Strictly parses a `YYYY-MM` string into year and month integers.
 *
 * @param {string} value - Candidate year-month string.
 * @returns {{ year: number, month: number }|null} Parsed components or null when invalid.
 */
export const parseStrictYearMonth = (value) => {
  if (typeof value !== 'string' || !YEAR_MONTH_PATTERN.test(value.trim())) {
    return null;
  }
  const [year, month] = value.trim().split('-').map(Number);
  return { year, month };
};

/**
 * Adds one calendar year to a UTC date using the same Feb 29 clamping semantics
 * as .NET `DateTime.AddYears(1)`.
 *
 * @param {Date} date - Base UTC date.
 * @returns {Date} Date exactly 1 calendar year ahead.
 */
export const addOneCalendarYearUTC = (date) => {
  const targetYear = date.getUTCFullYear() + 1;
  const month = date.getUTCMonth();
  const day = date.getUTCDate();
  const lastDayOfMonth = new Date(Date.UTC(targetYear, month + 1, 0)).getUTCDate();
  return new Date(Date.UTC(targetYear, month, Math.min(day, lastDayOfMonth)));
};

/**
 * Computes default `summary-balance` query dates (last 30 days ending today UTC).
 *
 * @param {Date} [referenceDate=new Date()] - Reference clock for deterministic testing.
 * @returns {{ from_date: string, to_date: string }} Default inclusive date bounds.
 */
export const getDefaultBalanceRange = (referenceDate = new Date()) => {
  return buildBalancePresetRange('30d', referenceDate);
};

/**
 * Computes inclusive `from_date` and `to_date` values for quick dashboard window presets.
 *
 * @param {'7d'|'30d'|'90d'|'365d'} presetKey - Selected range preset.
 * @param {Date} [referenceDate=new Date()] - Reference clock for deterministic testing.
 * @returns {{ from_date: string, to_date: string }} Computed inclusive date bounds.
 */
export const buildBalancePresetRange = (presetKey, referenceDate = new Date()) => {
  const end = new Date(
    Date.UTC(
      referenceDate.getUTCFullYear(),
      referenceDate.getUTCMonth(),
      referenceDate.getUTCDate()
    )
  );
  const start = new Date(end.getTime());

  if (presetKey === '7d') {
    start.setUTCDate(start.getUTCDate() - 6);
  } else if (presetKey === '90d') {
    start.setUTCDate(start.getUTCDate() - 89);
  } else if (presetKey === '365d') {
    const prevYear = end.getUTCFullYear() - 1;
    const month = end.getUTCMonth();
    const day = end.getUTCDate();
    const lastDay = new Date(Date.UTC(prevYear, month + 1, 0)).getUTCDate();
    start.setTime(Date.UTC(prevYear, month, Math.min(day, lastDay)));
  } else {
    start.setUTCDate(start.getUTCDate() - 29);
  }

  return {
    from_date: formatIsoDateUTC(start),
    to_date: formatIsoDateUTC(end),
  };
};

/**
 * Computes default `summary-goals` monthly bounds (last 3 calendar months including current month).
 *
 * @param {Date} [referenceDate=new Date()] - Reference clock for deterministic testing.
 * @returns {{ start_period: string, end_period: string }} Default `YYYY-MM` period bounds.
 */
export const getDefaultGoalsPeriodRange = (referenceDate = new Date()) => {
  const endDate = new Date(
    Date.UTC(referenceDate.getUTCFullYear(), referenceDate.getUTCMonth(), 1)
  );
  const startDate = new Date(
    Date.UTC(referenceDate.getUTCFullYear(), referenceDate.getUTCMonth() - 2, 1)
  );

  return {
    start_period: formatYearMonthUTC(startDate),
    end_period: formatYearMonthUTC(endDate),
  };
};

/**
 * Validates `summary-balance` filters against all Analytics backend constraints prior to HTTP request.
 *
 * @param {Object} params - Candidate balance filter values.
 * @returns {string|null} Validation message key under `DASHBOARD.FILTERS.validation`, or null when valid.
 */
export const validateSummaryBalanceParams = (params) => {
  const pageSize = Number(params?.page_size);
  if (!Number.isInteger(pageSize) || pageSize < 1 || pageSize > MAX_ANALYTICS_PAGE_SIZE) {
    return 'invalidPageSize';
  }

  if (!params?.from_date || !params?.to_date) {
    return 'missingBalanceDates';
  }

  const fromDate = parseStrictIsoDate(params.from_date);
  const toDate = parseStrictIsoDate(params.to_date);
  if (!fromDate || !toDate) {
    return 'missingBalanceDates';
  }

  if (fromDate.getTime() > toDate.getTime()) {
    return 'invalidBalanceRange';
  }

  const maxToDate = addOneCalendarYearUTC(fromDate);
  if (toDate.getTime() > maxToDate.getTime()) {
    return 'balanceExceedsOneYear';
  }

  return null;
};

/**
 * Validates `summary-goals` filters against all Analytics backend constraints:
 * `YYYY-MM` format, chronological order, 12-month grouping cap, 2-year lookback limit, and page bounds.
 *
 * @param {Object} params - Candidate goals filter values.
 * @param {Date} [referenceDate=new Date()] - Reference UTC clock for lookback calculation.
 * @returns {string|null} Validation message key under `DASHBOARD.FILTERS.validation`, or null when valid.
 */
export const validateSummaryGoalsParams = (params, referenceDate = new Date()) => {
  const pageSize = Number(params?.page_size);
  if (!Number.isInteger(pageSize) || pageSize < 1 || pageSize > MAX_ANALYTICS_PAGE_SIZE) {
    return 'invalidPageSize';
  }

  if (!params?.start_period || !params?.end_period) {
    return 'missingGoalsPeriod';
  }

  const start = parseStrictYearMonth(params.start_period);
  const end = parseStrictYearMonth(params.end_period);
  if (!start || !end) {
    return 'invalidGoalsPeriodFormat';
  }

  const startIndex = start.year * 12 + (start.month - 1);
  const endIndex = end.year * 12 + (end.month - 1);

  if (startIndex > endIndex) {
    return 'invalidGoalsRange';
  }

  const groupedMonths = endIndex - startIndex + 1;
  if (groupedMonths > MAX_GOALS_MONTHS) {
    return 'goalsExceedsTwelveMonths';
  }

  const earliestYear = referenceDate.getUTCFullYear() - MAX_GOALS_LOOKBACK_YEARS;
  const earliestMonthIndex = earliestYear * 12 + referenceDate.getUTCMonth();
  if (startIndex < earliestMonthIndex) {
    return 'goalsExceedsLookback';
  }

  return null;
};

/**
 * Builds the strict query object accepted by `GET /api/public/v1/payment/summary-balance`.
 * Never includes unexpected query keys that the backend rejects with 400.
 *
 * @param {Object} filters - Balance filter state.
 * @returns {{ page: number, page_size: number, from_date: string, to_date: string }} Sanitized query payload.
 */
export const buildSummaryBalanceQuery = (filters) => ({
  page: Math.max(1, Number(filters?.page) || 1),
  page_size: Math.min(
    MAX_ANALYTICS_PAGE_SIZE,
    Math.max(1, Number(filters?.page_size) || DEFAULT_BALANCE_PAGE_SIZE)
  ),
  from_date: String(filters?.from_date || '').trim(),
  to_date: String(filters?.to_date || '').trim(),
});

/**
 * Builds the strict query object accepted by `GET /api/public/v1/payment/summary-goals`.
 * Omits optional `transaction_status_id` and `transaction_situation_id` keys when unset.
 *
 * @param {Object} filters - Goals filter state.
 * @returns {Object} Sanitized query payload containing only backend-approved keys.
 */
export const buildSummaryGoalsQuery = (filters) => {
  const query = {
    page: Math.max(1, Number(filters?.page) || 1),
    page_size: Math.min(
      MAX_ANALYTICS_PAGE_SIZE,
      Math.max(1, Number(filters?.page_size) || DEFAULT_GOALS_PAGE_SIZE)
    ),
    start_period: String(filters?.start_period || '').trim(),
    end_period: String(filters?.end_period || '').trim(),
  };

  if (
    filters?.transaction_status_id !== '' &&
    filters?.transaction_status_id !== null &&
    filters?.transaction_status_id !== undefined
  ) {
    const parsedStatus = Number(filters.transaction_status_id);
    if (TRANSACTION_STATUS_IDS.includes(parsedStatus)) {
      query.transaction_status_id = parsedStatus;
    }
  }

  if (
    filters?.transaction_situation_id !== '' &&
    filters?.transaction_situation_id !== null &&
    filters?.transaction_situation_id !== undefined
  ) {
    const parsedSituation = Number(filters.transaction_situation_id);
    if (TRANSACTION_SITUATION_IDS.includes(parsedSituation)) {
      query.transaction_situation_id = parsedSituation;
    }
  }

  return query;
};

/**
 * Normalizes a `GET /api/public/v1/payment/summary-balance` Axios response into UI-ready totals,
 * descending daily entries, chronological chart points, and pagination metadata.
 *
 * @param {Object} response - Raw Axios response or unwrapped payload.
 * @returns {Object} Normalized balance summary model.
 */
export const normalizeSummaryBalanceResponse = (response) => {
  const envelope = response?.data?.data ?? response?.data ?? {};
  const page = Number(envelope.page) || 1;
  const pageSize = Number(envelope.page_size) || DEFAULT_BALANCE_PAGE_SIZE;
  const records = Number(envelope.records) || 0;
  const items = Array.isArray(envelope.items) ? envelope.items : [];
  const summary = items[0] || null;

  const dailyItems = [];
  if (summary && Array.isArray(summary.details)) {
    for (const detailEntry of summary.details) {
      if (!detailEntry || typeof detailEntry !== 'object') continue;
      const entries = Object.entries(detailEntry);
      for (const [dateKey, metrics] of entries) {
        if (!metrics || typeof metrics !== 'object') continue;
        const income = Number(metrics.income) || 0;
        const outcome = Number(metrics.outcome) || 0;
        const total =
          metrics.total !== undefined && metrics.total !== null
            ? Number(metrics.total)
            : income - outcome;
        dailyItems.push({
          date: dateKey,
          income,
          outcome,
          total,
        });
      }
    }
  }

  const totalIncome = summary ? Number(summary.total_income) || 0 : 0;
  const totalOutcome = summary ? Number(summary.total_outcome) || 0 : 0;
  const total =
    summary && summary.total !== undefined && summary.total !== null
      ? Number(summary.total)
      : totalIncome - totalOutcome;

  return {
    fromPeriod: summary?.from_period || '',
    toPeriod: summary?.to_period || '',
    totalIncome,
    totalOutcome,
    total,
    dailyItems,
    chartSeries: [...dailyItems].reverse(),
    pagination: {
      page,
      pageSize,
      records,
      totalPages: Math.max(1, Math.ceil(records / Math.max(1, pageSize))),
    },
  };
};

/**
 * Normalizes a `GET /api/public/v1/payment/summary-goals` Axios response into UI-ready goal cards
 * with monthly category buckets, progress metrics, over-limit flags, and aggregated category shares.
 *
 * @param {Object} response - Raw Axios response or unwrapped payload.
 * @returns {Object} Normalized goals summary and category allocation model.
 */
export const normalizeSummaryGoalsResponse = (response) => {
  const envelope = response?.data?.data ?? response?.data ?? {};
  const page = Number(envelope.page) || 1;
  const pageSize = Number(envelope.page_size) || DEFAULT_GOALS_PAGE_SIZE;
  const records = Number(envelope.records) || 0;
  const items = Array.isArray(envelope.items) ? envelope.items : [];
  const summary = items[0] || null;
  const rawDetails = summary && Array.isArray(summary.details) ? summary.details : [];

  const categoryAccumulator = new Map();

  const goals = rawDetails.map((detail, idx) => {
    const goalName = String(detail?.goal_name || '');
    const isPercent = Boolean(detail?.is_percent);
    const goalAmount = Number(detail?.goal_amount) || 0;

    const periodKeys = Object.keys(detail || {})
      .filter((key) => YEAR_MONTH_PATTERN.test(key))
      .sort((a, b) => b.localeCompare(a));

    let signedTotal = 0;
    let absoluteVolume = 0;

    const periods = periodKeys.map((periodKey) => {
      const rawCategories = Array.isArray(detail[periodKey]) ? detail[periodKey] : [];
      const categories = rawCategories.map((cat) => {
        const categoryName = String(cat?.category_name || '');
        const amountSum = Number(cat?.transaction_amount_sum) || 0;
        const absAmount = Math.abs(amountSum);

        signedTotal += amountSum;
        absoluteVolume += absAmount;

        if (categoryName) {
          const existing = categoryAccumulator.get(categoryName) || {
            categoryName,
            signedTotal: 0,
            volume: 0,
          };
          existing.signedTotal += amountSum;
          existing.volume += absAmount;
          categoryAccumulator.set(categoryName, existing);
        }

        return {
          categoryName,
          transactionAmountSum: amountSum,
        };
      });

      const periodSignedTotal = categories.reduce(
        (acc, item) => acc + item.transactionAmountSum,
        0
      );

      return {
        period: periodKey,
        categories,
        periodSignedTotal,
      };
    });

    let utilizationPercent = null;
    let progressValue = 0;
    let isOverLimit = false;
    let isWarning = false;
    let remainingAmount = 0;
    let exceededAmount = 0;

    if (!isPercent && goalAmount > 0) {
      utilizationPercent = Math.round((absoluteVolume / goalAmount) * 100);
      progressValue = Math.min(utilizationPercent, 100);
      isOverLimit = absoluteVolume > goalAmount;
      isWarning = !isOverLimit && utilizationPercent >= 85;
      remainingAmount = Math.max(0, goalAmount - absoluteVolume);
      exceededAmount = Math.max(0, absoluteVolume - goalAmount);
    } else if (isPercent) {
      progressValue = Math.min(Math.max(goalAmount, 0), 100);
    }

    return {
      id: `${goalName || 'goal'}-${idx}`,
      goalName,
      isPercent,
      goalAmount,
      signedTotal: Number(signedTotal.toFixed(2)),
      absoluteVolume: Number(absoluteVolume.toFixed(2)),
      utilizationPercent,
      progressValue,
      isOverLimit,
      isWarning,
      remainingAmount: Number(remainingAmount.toFixed(2)),
      exceededAmount: Number(exceededAmount.toFixed(2)),
      periods,
    };
  });

  const sortedCategories = Array.from(categoryAccumulator.values())
    .filter((entry) => entry.volume > 0)
    .sort((a, b) => b.volume - a.volume);

  const totalCategoryVolume = sortedCategories.reduce((acc, entry) => acc + entry.volume, 0);

  const categoryAllocations = sortedCategories.map((entry, idx) => ({
    id: `cat-${idx}`,
    categoryName: entry.categoryName,
    signedTotal: Number(entry.signedTotal.toFixed(2)),
    volume: Number(entry.volume.toFixed(2)),
    percentage:
      totalCategoryVolume > 0
        ? Number(((entry.volume / totalCategoryVolume) * 100).toFixed(1))
        : 0,
  }));

  return {
    fromPeriod: summary?.from_period || '',
    toPeriod: summary?.to_period || '',
    goals,
    categoryAllocations,
    totalCategoryVolume: Number(totalCategoryVolume.toFixed(2)),
    pagination: {
      page,
      pageSize,
      records,
      totalPages: Math.max(1, Math.ceil(records / Math.max(1, pageSize))),
    },
  };
};

/**
 * Extracts a human-readable error message from a standardized `ResponseApiError` payload.
 *
 * @param {Error|Object} error - Caught Axios or runtime error object.
 * @param {string} fallback - Localized fallback message.
 * @returns {string} Displayable error message.
 */
export const extractApiErrorMessage = (error, fallback) => {
  const apiMessages = error?.response?.data?.messages;
  if (Array.isArray(apiMessages) && apiMessages.length > 0) {
    const first = String(apiMessages[0] || '').trim();
    if (first) return first;
  }
  const singleMessage = error?.response?.data?.message;
  if (typeof singleMessage === 'string' && singleMessage.trim()) {
    return singleMessage.trim();
  }
  return fallback;
};

/**
 * Formats a numeric amount in Brazilian Real (`R$`) following application BRL currency standards.
 *
 * @param {number|string} value - Numeric financial value.
 * @returns {string} Formatted Brazilian Real string (e.g., "R$ 1.250,00" or "-R$ 120,50").
 */
export const formatCurrencyBRL = (value) => {
  const numeric = Number(value) || 0;
  const formattedAbs = Math.abs(numeric).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
  return numeric < 0 ? `-R$ ${formattedAbs}` : `R$ ${formattedAbs}`;
};

/**
 * Formats a numeric amount with an explicit `+` or `-` prefix in Brazilian Real (`R$`).
 *
 * @param {number|string} value - Signed financial value.
 * @returns {string} Explicitly signed BRL string (e.g., "+R$ 500,00", "-R$ 120,50", "R$ 0,00").
 */
export const formatSignedCurrencyBRL = (value) => {
  const numeric = Number(value) || 0;
  const formattedAbs = Math.abs(numeric).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
  if (numeric > 0) return `+R$ ${formattedAbs}`;
  if (numeric < 0) return `-R$ ${formattedAbs}`;
  return `R$ ${formattedAbs}`;
};

/**
 * Formats a `YYYY-MM-DD` string into a locale-aware display date without local timezone drift.
 *
 * @param {string} isoDate - Date formatted as `YYYY-MM-DD`.
 * @param {string} [locale='pt-br'] - Active UI locale (`pt-br` or `en-us`).
 * @returns {string} Localized human-readable date string.
 */
export const formatDisplayDate = (isoDate, locale = 'pt-br') => {
  const parsed = parseStrictIsoDate(isoDate);
  if (!parsed) return String(isoDate || '');
  const intlLocale = locale === 'en-us' ? 'en-US' : 'pt-BR';
  return new Intl.DateTimeFormat(intlLocale, {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    timeZone: 'UTC',
  }).format(parsed);
};

/**
 * Formats a `YYYY-MM-DD` string into a short axis label (`10 nov` / `Nov 10`).
 *
 * @param {string} isoDate - Date formatted as `YYYY-MM-DD`.
 * @param {string} [locale='pt-br'] - Active UI locale.
 * @returns {string} Short axis label.
 */
export const formatShortAxisDate = (isoDate, locale = 'pt-br') => {
  const parsed = parseStrictIsoDate(isoDate);
  if (!parsed) return String(isoDate || '');
  const intlLocale = locale === 'en-us' ? 'en-US' : 'pt-BR';
  return new Intl.DateTimeFormat(intlLocale, {
    day: '2-digit',
    month: 'short',
    timeZone: 'UTC',
  }).format(parsed);
};

/**
 * Formats a `YYYY-MM` period string into a locale-aware month/year label (`mai. de 2025` / `May 2025`).
 *
 * @param {string} yearMonth - Period formatted as `YYYY-MM`.
 * @param {string} [locale='pt-br'] - Active UI locale.
 * @returns {string} Localized month/year display label.
 */
export const formatDisplayMonth = (yearMonth, locale = 'pt-br') => {
  const parsed = parseStrictYearMonth(yearMonth);
  if (!parsed) return String(yearMonth || '');
  const intlLocale = locale === 'en-us' ? 'en-US' : 'pt-BR';
  return new Intl.DateTimeFormat(intlLocale, {
    month: 'short',
    year: 'numeric',
    timeZone: 'UTC',
  }).format(new Date(Date.UTC(parsed.year, parsed.month - 1, 1)));
};
