import React from 'react';
import DashboardHeaderBar from './components/DashboardHeaderBar';
import BalanceFiltersBar from './components/BalanceFiltersBar';
import BalanceKpiSection from './components/BalanceKpiSection';
import BalanceEvolutionChart from './components/BalanceEvolutionChart';
import CategoryAllocationChart from './components/CategoryAllocationChart';
import DailyBalanceSection from './components/DailyBalanceSection';
import GoalsSummarySection from './components/GoalsSummarySection';
import { AnalyticsAsymmetricRow, DashboardContainer } from './styles';

/**
 * Analytics Dashboard View Template
 * Pure presentation layer assembling the Stitch Financial Control Dashboard and
 * Goals & Budget Planning sections consuming normalized `summary-balance` and
 * `summary-goals` payloads, bilingual `content/index.json` copy, and dual Light/Dark themes.
 *
 * @param {Object} props - Properties provided by the Dashboard page controller.
 * @returns {JSX.Element} The rendered visual tree of the Analytics Dashboard.
 */
const DashboardView = ({
  copy = {},
  commonCopy = {},
  locale = 'pt-br',
  supportedLocales = ['pt-br', 'en-us'],
  onChangeLocale,
  themeMode = 'light',
  onToggleTheme,
  onRefreshAll,
  balanceFilters,
  balanceDraft,
  activePreset,
  balanceValidationError,
  balanceData,
  balanceLoading,
  balanceError,
  onSelectBalancePreset,
  onBalanceDraftChange,
  onBalanceApply,
  onBalanceReset,
  onBalancePageChange,
  onBalancePageSizeChange,
  onRetryBalance,
  goalsDraft,
  goalsValidationError,
  goalsData,
  goalsLoading,
  goalsError,
  onGoalsDraftChange,
  onGoalsApply,
  onGoalsReset,
  onGoalsPageChange,
  onGoalsPageSizeChange,
  onRetryGoals,
}) => {
  return (
    <DashboardContainer
      component="main"
      data-testid="dashboard-page-root"
      data-theme-mode={themeMode}
    >
      <DashboardHeaderBar
        copy={copy.HEADER}
        commonCopy={commonCopy}
        locale={locale}
        supportedLocales={supportedLocales}
        onChangeLocale={onChangeLocale}
        themeMode={themeMode}
        onToggleTheme={onToggleTheme}
        fromDate={balanceFilters?.from_date}
        toDate={balanceFilters?.to_date}
        refreshing={balanceLoading || goalsLoading}
        onRefresh={onRefreshAll}
      />

      <BalanceFiltersBar
        copy={copy.FILTERS}
        commonCopy={commonCopy}
        draftFilters={balanceDraft}
        activePreset={activePreset}
        validationError={balanceValidationError}
        loading={balanceLoading}
        onSelectPreset={onSelectBalancePreset}
        onFieldChange={onBalanceDraftChange}
        onApply={onBalanceApply}
        onReset={onBalanceReset}
      />

      <BalanceKpiSection
        copy={copy.SUMMARY_KPI}
        balanceData={balanceData}
        loading={balanceLoading}
      />

      <AnalyticsAsymmetricRow>
        <BalanceEvolutionChart
          copy={copy.EVOLUTION}
          commonCopy={commonCopy}
          chartSeries={balanceData?.chartSeries || []}
          locale={locale}
          loading={balanceLoading}
          error={balanceError}
          onRetry={onRetryBalance}
        />

        <CategoryAllocationChart
          copy={copy.ALLOCATION}
          commonCopy={commonCopy}
          categoryAllocations={goalsData?.categoryAllocations || []}
          totalVolume={goalsData?.totalCategoryVolume || 0}
          loading={goalsLoading}
          error={goalsError}
          onRetry={onRetryGoals}
        />
      </AnalyticsAsymmetricRow>

      <DailyBalanceSection
        copy={copy.DAILY_BREAKDOWN}
        commonCopy={commonCopy}
        dailyItems={balanceData?.dailyItems || []}
        pagination={balanceData?.pagination}
        locale={locale}
        loading={balanceLoading}
        error={balanceError}
        onRetry={onRetryBalance}
        onPageChange={onBalancePageChange}
        onPageSizeChange={onBalancePageSizeChange}
      />

      <GoalsSummarySection
        copy={copy.GOALS_PROGRESS}
        filtersCopy={copy.FILTERS}
        commonCopy={commonCopy}
        draftFilters={goalsDraft}
        validationError={goalsValidationError}
        goals={goalsData?.goals || []}
        pagination={goalsData?.pagination}
        locale={locale}
        loading={goalsLoading}
        error={goalsError}
        onFilterChange={onGoalsDraftChange}
        onApplyFilters={onGoalsApply}
        onResetFilters={onGoalsReset}
        onRetry={onRetryGoals}
        onPageChange={onGoalsPageChange}
        onPageSizeChange={onGoalsPageSizeChange}
      />
    </DashboardContainer>
  );
};

export default DashboardView;
