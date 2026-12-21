import React, { useCallback, useEffect, useState } from 'react';
import { useLanguage } from '../../core/global/i18n/LanguageContext';
import { useThemeMode } from '../../core/theme';
import DashboardView from './View';
import { getPaymentSummaryBalance, getPaymentSummaryGoals } from './api';
import {
  DEFAULT_BALANCE_PAGE_SIZE,
  DEFAULT_GOALS_PAGE_SIZE,
  buildBalancePresetRange,
  buildSummaryBalanceQuery,
  buildSummaryGoalsQuery,
  extractApiErrorMessage,
  getDefaultBalanceRange,
  getDefaultGoalsPeriodRange,
  normalizeSummaryBalanceResponse,
  normalizeSummaryGoalsResponse,
  validateSummaryBalanceParams,
  validateSummaryGoalsParams,
} from './helpers';

const EMPTY_BALANCE_DATA = {
  fromPeriod: '',
  toPeriod: '',
  totalIncome: 0,
  totalOutcome: 0,
  total: 0,
  dailyItems: [],
  chartSeries: [],
  pagination: { page: 1, pageSize: DEFAULT_BALANCE_PAGE_SIZE, records: 0, totalPages: 1 },
};

const EMPTY_GOALS_DATA = {
  fromPeriod: '',
  toPeriod: '',
  goals: [],
  categoryAllocations: [],
  totalCategoryVolume: 0,
  pagination: { page: 1, pageSize: DEFAULT_GOALS_PAGE_SIZE, records: 0, totalPages: 1 },
};

/**
 * Creates the initial default state for daily balance filters (last 30 days).
 *
 * @returns {Object} Default `summary-balance` filter state.
 */
const createInitialBalanceFilters = () => ({
  page: 1,
  page_size: DEFAULT_BALANCE_PAGE_SIZE,
  ...getDefaultBalanceRange(),
});

/**
 * Creates the initial default state for monthly goals filters (last 3 months).
 *
 * @returns {Object} Default `summary-goals` filter state.
 */
const createInitialGoalsFilters = () => ({
  page: 1,
  page_size: DEFAULT_GOALS_PAGE_SIZE,
  ...getDefaultGoalsPeriodRange(),
  transaction_status_id: '',
  transaction_situation_id: '',
});

/**
 * Analytics Dashboard Page Controller
 * Orchestrates independent read-only requests to `GET /api/public/v1/payment/summary-balance`
 * and `GET /api/public/v1/payment/summary-goals`, client-side validation matching backend rules,
 * pagination, bilingual `pt-br`/`en-us` content lookup, and dual `light`/`dark` theme state.
 *
 * @returns {JSX.Element} The rendered Analytics Dashboard page.
 */
const Dashboard = () => {
  const { locale, supportedLocales, setLocale, content } = useLanguage();
  const { mode: themeMode, toggleMode } = useThemeMode();

  const [balanceFilters, setBalanceFilters] = useState(createInitialBalanceFilters);
  const [balanceDraft, setBalanceDraft] = useState(createInitialBalanceFilters);
  const [activePreset, setActivePreset] = useState('30d');
  const [balanceValidationKey, setBalanceValidationKey] = useState(null);
  const [balanceData, setBalanceData] = useState(EMPTY_BALANCE_DATA);
  const [balanceLoading, setBalanceLoading] = useState(true);
  const [balanceErrorState, setBalanceErrorState] = useState(null);
  const [balanceReloadTick, setBalanceReloadTick] = useState(0);

  const [goalsFilters, setGoalsFilters] = useState(createInitialGoalsFilters);
  const [goalsDraft, setGoalsDraft] = useState(createInitialGoalsFilters);
  const [goalsValidationKey, setGoalsValidationKey] = useState(null);
  const [goalsData, setGoalsData] = useState(EMPTY_GOALS_DATA);
  const [goalsLoading, setGoalsLoading] = useState(true);
  const [goalsErrorState, setGoalsErrorState] = useState(null);
  const [goalsReloadTick, setGoalsReloadTick] = useState(0);

  useEffect(() => {
    let isActive = true;

    const fetchBalance = async () => {
      try {
        setBalanceLoading(true);
        setBalanceErrorState(null);
        const query = buildSummaryBalanceQuery(balanceFilters);
        const response = await getPaymentSummaryBalance(query);
        if (!isActive) return;

        if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
          const msg = response?.data?.messages?.[0] || null;
          setBalanceErrorState({ message: msg });
          setBalanceData(EMPTY_BALANCE_DATA);
          return;
        }

        setBalanceData(normalizeSummaryBalanceResponse(response));
      } catch (err) {
        if (!isActive) return;
        const msg = extractApiErrorMessage(err, '');
        setBalanceErrorState({ message: msg || null });
        setBalanceData(EMPTY_BALANCE_DATA);
      } finally {
        if (isActive) {
          setBalanceLoading(false);
        }
      }
    };

    fetchBalance();
    return () => {
      isActive = false;
    };
  }, [balanceFilters, balanceReloadTick]);

  useEffect(() => {
    let isActive = true;

    const fetchGoals = async () => {
      try {
        setGoalsLoading(true);
        setGoalsErrorState(null);
        const query = buildSummaryGoalsQuery(goalsFilters);
        const response = await getPaymentSummaryGoals(query);
        if (!isActive) return;

        if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
          const msg = response?.data?.messages?.[0] || null;
          setGoalsErrorState({ message: msg });
          setGoalsData(EMPTY_GOALS_DATA);
          return;
        }

        setGoalsData(normalizeSummaryGoalsResponse(response));
      } catch (err) {
        if (!isActive) return;
        const msg = extractApiErrorMessage(err, '');
        setGoalsErrorState({ message: msg || null });
        setGoalsData(EMPTY_GOALS_DATA);
      } finally {
        if (isActive) {
          setGoalsLoading(false);
        }
      }
    };

    fetchGoals();
    return () => {
      isActive = false;
    };
  }, [goalsFilters, goalsReloadTick]);

  const handleBalancePresetSelect = useCallback((presetKey) => {
    const range = buildBalancePresetRange(presetKey);
    setActivePreset(presetKey);
    setBalanceValidationKey(null);
    setBalanceDraft((prev) => ({
      ...prev,
      page: 1,
      ...range,
    }));
    setBalanceFilters((prev) => ({
      ...prev,
      page: 1,
      ...range,
    }));
  }, []);

  const handleBalanceDraftChange = useCallback((field, value) => {
    setBalanceValidationKey(null);
    if (field === 'from_date' || field === 'to_date') {
      setActivePreset('custom');
    }
    setBalanceDraft((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleBalanceApply = useCallback(
    (event) => {
      event.preventDefault();
      const candidate = { ...balanceDraft, page: 1 };
      const validationKey = validateSummaryBalanceParams(candidate);
      if (validationKey) {
        setBalanceValidationKey(validationKey);
        return;
      }
      setBalanceValidationKey(null);
      setBalanceFilters(candidate);
    },
    [balanceDraft]
  );

  const handleBalanceReset = useCallback(() => {
    const defaults = createInitialBalanceFilters();
    setActivePreset('30d');
    setBalanceValidationKey(null);
    setBalanceDraft(defaults);
    setBalanceFilters(defaults);
  }, []);

  const handleBalancePageChange = useCallback((nextPage) => {
    setBalanceFilters((prev) => ({ ...prev, page: nextPage }));
  }, []);

  const handleBalancePageSizeChange = useCallback((nextPageSize) => {
    setBalanceDraft((prev) => ({ ...prev, page: 1, page_size: nextPageSize }));
    setBalanceFilters((prev) => ({ ...prev, page: 1, page_size: nextPageSize }));
  }, []);

  const handleRetryBalance = useCallback(() => {
    setBalanceReloadTick((prev) => prev + 1);
  }, []);

  const handleGoalsDraftChange = useCallback((field, value) => {
    setGoalsValidationKey(null);
    setGoalsDraft((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleGoalsApply = useCallback(
    (event) => {
      event.preventDefault();
      const candidate = { ...goalsDraft, page: 1 };
      const validationKey = validateSummaryGoalsParams(candidate);
      if (validationKey) {
        setGoalsValidationKey(validationKey);
        return;
      }
      setGoalsValidationKey(null);
      setGoalsFilters(candidate);
    },
    [goalsDraft]
  );

  const handleGoalsReset = useCallback(() => {
    const defaults = createInitialGoalsFilters();
    setGoalsValidationKey(null);
    setGoalsDraft(defaults);
    setGoalsFilters(defaults);
  }, []);

  const handleGoalsPageChange = useCallback((nextPage) => {
    setGoalsFilters((prev) => ({ ...prev, page: nextPage }));
  }, []);

  const handleGoalsPageSizeChange = useCallback((nextPageSize) => {
    setGoalsDraft((prev) => ({ ...prev, page: 1, page_size: nextPageSize }));
    setGoalsFilters((prev) => ({ ...prev, page: 1, page_size: nextPageSize }));
  }, []);

  const handleRetryGoals = useCallback(() => {
    setGoalsReloadTick((prev) => prev + 1);
  }, []);

  const handleRefreshAll = useCallback(() => {
    setBalanceReloadTick((prev) => prev + 1);
    setGoalsReloadTick((prev) => prev + 1);
  }, []);

  const dashboardCopy = content?.DASHBOARD || {};
  const commonCopy = content?.COMMON || {};
  const validationCopy = dashboardCopy.FILTERS?.validation || {};

  const balanceValidationError = balanceValidationKey
    ? validationCopy[balanceValidationKey] || ''
    : null;
  const goalsValidationError = goalsValidationKey
    ? validationCopy[goalsValidationKey] || ''
    : null;

  const balanceError = balanceErrorState
    ? balanceErrorState.message || dashboardCopy.DAILY_BREAKDOWN?.errorFallback || ''
    : null;
  const goalsError = goalsErrorState
    ? goalsErrorState.message || dashboardCopy.GOALS_PROGRESS?.errorFallback || ''
    : null;

  return (
    <DashboardView
      copy={dashboardCopy}
      commonCopy={commonCopy}
      locale={locale}
      supportedLocales={supportedLocales}
      onChangeLocale={setLocale}
      themeMode={themeMode}
      onToggleTheme={toggleMode}
      onRefreshAll={handleRefreshAll}
      balanceFilters={balanceFilters}
      balanceDraft={balanceDraft}
      activePreset={activePreset}
      balanceValidationError={balanceValidationError}
      balanceData={balanceData}
      balanceLoading={balanceLoading}
      balanceError={balanceError}
      onSelectBalancePreset={handleBalancePresetSelect}
      onBalanceDraftChange={handleBalanceDraftChange}
      onBalanceApply={handleBalanceApply}
      onBalanceReset={handleBalanceReset}
      onBalancePageChange={handleBalancePageChange}
      onBalancePageSizeChange={handleBalancePageSizeChange}
      onRetryBalance={handleRetryBalance}
      goalsDraft={goalsDraft}
      goalsValidationError={goalsValidationError}
      goalsData={goalsData}
      goalsLoading={goalsLoading}
      goalsError={goalsError}
      onGoalsDraftChange={handleGoalsDraftChange}
      onGoalsApply={handleGoalsApply}
      onGoalsReset={handleGoalsReset}
      onGoalsPageChange={handleGoalsPageChange}
      onGoalsPageSizeChange={handleGoalsPageSizeChange}
      onRetryGoals={handleRetryGoals}
    />
  );
};

export default Dashboard;
