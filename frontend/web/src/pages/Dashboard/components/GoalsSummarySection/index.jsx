import React, { memo } from 'react';
import { Alert, Box, Button, Chip, MenuItem, TextField, Typography } from '@mui/material';
import FlagOutlinedIcon from '@mui/icons-material/FlagOutlined';
import WarningAmberRoundedIcon from '@mui/icons-material/WarningAmberRounded';
import RestartAltIcon from '@mui/icons-material/RestartAlt';
import AnalyticsPanelTemplate from '../../../../core/templates/AnalyticsPanelTemplate';
import PaginationBarTemplate from '../../../../core/templates/PaginationBarTemplate';
import { GoalAnalyticsCard, GoalProgressBar, GoalsGrid } from '../../styles';
import {
  GOALS_PAGE_SIZE_OPTIONS,
  TRANSACTION_SITUATION_IDS,
  TRANSACTION_STATUS_IDS,
  formatCurrencyBRL,
  formatDisplayMonth,
  formatSignedCurrencyBRL,
} from '../../helpers';

/**
 * Active Financial Goals & Monthly Category Breakdown section combining Stitch
 * Financial Control Dashboard and Goals & Budget Planning patterns.
 * Owns filter inputs (`start_period`, `end_period`, `transaction_status_id`, `transaction_situation_id`)
 * and renders paginated goal cards with OVER LIMIT / warning / on-track progress states.
 *
 * @param {Object} props - Component properties.
 * @param {Object} props.copy - Localized copy slice from `content.DASHBOARD.GOALS_PROGRESS`.
 * @param {Object} props.filtersCopy - Localized copy slice from `content.DASHBOARD.FILTERS`.
 * @param {Object} props.commonCopy - Localized copy slice from `content.COMMON`.
 * @param {Object} props.draftFilters - Editable goals filter values.
 * @param {string|null} props.validationError - Localized validation error message if invalid.
 * @param {Array<Object>} props.goals - Normalized active goal cards from `summary-goals`.
 * @param {Object} props.pagination - Pagination state ({ page, pageSize, records }).
 * @param {string} props.locale - Active UI locale (`pt-br` or `en-us`).
 * @param {boolean} props.loading - Whether goals endpoint is loading.
 * @param {string|null} props.error - Error message if request failed.
 * @param {(field: string, value: string|number) => void} props.onFilterChange - Filter field update handler.
 * @param {(event: React.FormEvent) => void} props.onApplyFilters - Filter submit handler.
 * @param {() => void} props.onResetFilters - Resets goals filters to defaults.
 * @param {() => void} props.onRetry - Retry callback on error.
 * @param {(nextPage: number) => void} props.onPageChange - Page change handler.
 * @param {(nextPageSize: number) => void} props.onPageSizeChange - Page size change handler.
 * @returns {JSX.Element} The rendered active goals summary section.
 */
const GoalsSummarySection = memo(({
  copy = {},
  filtersCopy = {},
  commonCopy = {},
  draftFilters,
  validationError,
  goals = [],
  pagination = { page: 1, pageSize: 6, records: 0 },
  locale = 'pt-br',
  loading = false,
  error = null,
  onFilterChange,
  onApplyFilters,
  onResetFilters,
  onRetry,
  onPageChange,
  onPageSizeChange,
}) => {
  const statusesCopy = filtersCopy.statuses || {};
  const situationsCopy = filtersCopy.situations || {};
  const actionsCopy = commonCopy.actions || {};

  const toolbar = (
    <Box display="flex" flexDirection="column" gap={2}>
      <Box
        component="form"
        onSubmit={onApplyFilters}
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: '1fr',
            sm: 'repeat(2, minmax(0, 1fr))',
            lg: 'repeat(4, minmax(0, 1fr)) auto',
          },
          gap: 2,
          alignItems: 'center',
        }}
      >
        <TextField
          label={filtersCopy.startPeriodLabel}
          type="month"
          size="small"
          value={draftFilters.start_period}
          onChange={(event) => onFilterChange('start_period', event.target.value)}
          InputLabelProps={{ shrink: true }}
          inputProps={{ 'data-testid': 'goals-start-period-input' }}
          fullWidth
        />

        <TextField
          label={filtersCopy.endPeriodLabel}
          type="month"
          size="small"
          value={draftFilters.end_period}
          onChange={(event) => onFilterChange('end_period', event.target.value)}
          InputLabelProps={{ shrink: true }}
          inputProps={{ 'data-testid': 'goals-end-period-input' }}
          fullWidth
        />

        <TextField
          select
          label={filtersCopy.statusLabel}
          size="small"
          value={draftFilters.transaction_status_id}
          onChange={(event) => onFilterChange('transaction_status_id', event.target.value)}
          SelectProps={{
            displayEmpty: true,
            inputProps: { 'data-testid': 'goals-status-select' },
          }}
          InputLabelProps={{ shrink: true }}
          fullWidth
        >
          <MenuItem value="">{filtersCopy.allStatuses}</MenuItem>
          {TRANSACTION_STATUS_IDS.map((statusId) => (
            <MenuItem key={statusId} value={String(statusId)}>
              {statusesCopy[String(statusId)] || String(statusId)}
            </MenuItem>
          ))}
        </TextField>

        <TextField
          select
          label={filtersCopy.situationLabel}
          size="small"
          value={draftFilters.transaction_situation_id}
          onChange={(event) => onFilterChange('transaction_situation_id', event.target.value)}
          SelectProps={{
            displayEmpty: true,
            inputProps: { 'data-testid': 'goals-situation-select' },
          }}
          InputLabelProps={{ shrink: true }}
          fullWidth
        >
          <MenuItem value="">{filtersCopy.allSituations}</MenuItem>
          {TRANSACTION_SITUATION_IDS.map((situationId) => (
            <MenuItem key={situationId} value={String(situationId)}>
              {situationsCopy[String(situationId)] || String(situationId)}
            </MenuItem>
          ))}
        </TextField>

        <Box display="flex" alignItems="center" gap={1} justifyContent={{ xs: 'flex-end', lg: 'flex-start' }}>
          <Button
            type="submit"
            variant="contained"
            color="primary"
            disabled={loading}
            data-testid="goals-apply-filters-button"
            sx={{ px: 2.5, py: 1, fontWeight: 600 }}
          >
            {actionsCopy.apply}
          </Button>
          <Button
            type="button"
            variant="contained"
            color="secondary"
            startIcon={<RestartAltIcon fontSize="small" />}
            onClick={onResetFilters}
            disabled={loading}
            data-testid="goals-reset-filters-button"
            sx={{ px: 2, py: 1, fontWeight: 600 }}
          >
            {actionsCopy.reset}
          </Button>
        </Box>
      </Box>

      {validationError && (
        <Alert severity="warning" data-testid="goals-validation-error">
          {validationError}
        </Alert>
      )}
    </Box>
  );

  return (
    <AnalyticsPanelTemplate
      title={copy.title}
      subtitle={copy.subtitle}
      toolbar={toolbar}
      loading={loading}
      loadingLabel={commonCopy.states?.loading}
      error={error}
      onRetry={onRetry}
      retryLabel={commonCopy.actions?.retry}
      empty={goals.length === 0}
      emptyMessage={copy.emptyMessage}
      ariaLabel={copy.ariaLabel}
      testId="dashboard-goals-section"
      footer={
        !error && (
          <PaginationBarTemplate
            page={pagination.page}
            pageSize={pagination.pageSize}
            totalRecords={pagination.records}
            pageSizeOptions={GOALS_PAGE_SIZE_OPTIONS}
            onPageChange={onPageChange}
            onPageSizeChange={onPageSizeChange}
            labels={commonCopy.pagination}
            disabled={loading}
            testId="goals-pagination"
          />
        )
      }
    >
      <GoalsGrid>
        {goals.map((goal) => {
          const statusTone = goal.isOverLimit
            ? 'over'
            : goal.isWarning
              ? 'warning'
              : goal.isPercent
                ? 'percent'
                : 'healthy';

          return (
            <GoalAnalyticsCard
              key={goal.id}
              statusTone={statusTone}
              data-testid={`goal-card-${goal.id}`}
            >
              {goal.isOverLimit && (
                <Box
                  data-testid={`goal-over-limit-badge-${goal.id}`}
                  sx={(theme) => ({
                    position: 'absolute',
                    top: 0,
                    right: 0,
                    px: 1.5,
                    py: 0.45,
                    borderBottomLeftRadius: 12,
                    display: 'flex',
                    alignItems: 'center',
                    gap: 0.5,
                    bgcolor: theme.palette.analytics?.overBudget || theme.palette.error.main,
                    color: '#ffffff',
                    fontSize: '0.65rem',
                    fontWeight: 700,
                    letterSpacing: '0.05em',
                  })}
                >
                  <WarningAmberRoundedIcon sx={{ fontSize: 13 }} />
                  {copy.overLimitBadge}
                </Box>
              )}

              <Box display="flex" alignItems="flex-start" justifyContent="space-between" gap={1.5} pr={goal.isOverLimit ? 9 : 0}>
                <Box display="flex" alignItems="center" gap={1.5} minWidth={0}>
                  <Box
                    sx={(theme) => {
                      const analytics = theme.palette.analytics || {};
                      return {
                        width: 40,
                        height: 40,
                        borderRadius: 2.5,
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                        flexShrink: 0,
                        bgcolor: theme.palette.background.paper,
                        color: goal.isOverLimit
                          ? analytics.overBudget || theme.palette.error.main
                          : goal.isPercent
                            ? analytics.essential || theme.palette.tertiary?.main
                            : theme.palette.primary.main,
                      };
                    }}
                  >
                    <FlagOutlinedIcon fontSize="small" />
                  </Box>
                  <Box minWidth={0}>
                    <Typography
                      variant="subtitle1"
                      fontWeight={700}
                      color="text.primary"
                      noWrap
                      title={goal.goalName}
                    >
                      {goal.goalName}
                    </Typography>
                    <Chip
                      size="small"
                      label={goal.isPercent ? copy.percentBadge : copy.fixedBadge}
                      sx={(theme) => ({
                        mt: 0.4,
                        height: 22,
                        fontSize: '0.7rem',
                        fontWeight: 600,
                        bgcolor: theme.palette.background.paper,
                        color: goal.isPercent
                          ? theme.palette.analytics?.essential || theme.palette.tertiary?.main
                          : theme.palette.text.secondary,
                      })}
                    />
                  </Box>
                </Box>
              </Box>

              <Box>
                <Box display="flex" justifyContent="space-between" alignItems="baseline" gap={1} mb={0.75}>
                  <Box>
                    <Typography
                      variant="h5"
                      sx={(theme) => ({
                        fontFamily: '"Manrope", sans-serif',
                        fontWeight: 700,
                        fontVariantNumeric: 'tabular-nums',
                        color: goal.isOverLimit
                          ? theme.palette.analytics?.overBudget || theme.palette.error.main
                          : theme.palette.text.primary,
                      })}
                    >
                      {formatCurrencyBRL(goal.absoluteVolume)}
                    </Typography>
                    <Typography variant="caption" color="text.secondary" sx={{ fontVariantNumeric: 'tabular-nums' }}>
                      {`${copy.targetLabel}: ${goal.isPercent ? `${goal.goalAmount}%` : formatCurrencyBRL(goal.goalAmount)}`}
                    </Typography>
                  </Box>

                  <Typography
                    variant="subtitle1"
                    fontWeight={700}
                    sx={(theme) => ({
                      fontVariantNumeric: 'tabular-nums',
                      color: goal.isOverLimit
                        ? theme.palette.analytics?.overBudget || theme.palette.error.main
                        : goal.isWarning
                          ? theme.palette.analytics?.discretionary || '#ed8936'
                          : theme.palette.text.primary,
                    })}
                  >
                    {goal.isPercent ? `${goal.goalAmount}%` : `${goal.utilizationPercent ?? 0}%`}
                  </Typography>
                </Box>

                <GoalProgressBar
                  variant="determinate"
                  value={goal.progressValue}
                  statusTone={statusTone}
                />

                <Box display="flex" justifyContent="space-between" alignItems="center" mt={0.75} gap={1}>
                  <Typography
                    variant="caption"
                    fontWeight={600}
                    sx={(theme) => ({
                      fontVariantNumeric: 'tabular-nums',
                      color: goal.isOverLimit
                        ? theme.palette.analytics?.overBudget || theme.palette.error.main
                        : goal.isWarning
                          ? theme.palette.analytics?.discretionary || '#ed8936'
                          : theme.palette.text.secondary,
                    })}
                  >
                    {goal.isPercent
                      ? copy.percentTargetNote
                      : goal.isOverLimit
                        ? `${copy.exceededLabel} ${formatCurrencyBRL(goal.exceededAmount)}`
                        : `${copy.remainingLabel}: ${formatCurrencyBRL(goal.remainingAmount)}`}
                  </Typography>

                  {!goal.isPercent && (
                    <Typography
                      variant="caption"
                      fontWeight={700}
                      sx={(theme) => ({
                        color: goal.isOverLimit
                          ? theme.palette.analytics?.overBudget || theme.palette.error.main
                          : goal.isWarning
                            ? theme.palette.analytics?.discretionary || '#ed8936'
                            : theme.palette.analytics?.income || theme.palette.success.main,
                      })}
                    >
                      {goal.isOverLimit
                        ? copy.overLimitBadge
                        : goal.isWarning
                          ? copy.warningBadge
                          : copy.healthyBadge}
                    </Typography>
                  )}
                </Box>
              </Box>

              <Box display="flex" flexDirection="column" gap={1.25} mt="auto">
                <Typography variant="caption" color="text.secondary" fontWeight={700} sx={{ textTransform: 'uppercase', letterSpacing: '0.04em' }}>
                  {copy.monthCategoriesHeading}
                </Typography>

                {goal.periods.map((periodBucket) => (
                  <Box
                    key={`${goal.id}-${periodBucket.period}`}
                    data-testid={`goal-period-${goal.id}-${periodBucket.period}`}
                    sx={(theme) => ({
                      p: 1.5,
                      borderRadius: 2,
                      bgcolor: theme.palette.background.paper,
                      display: 'flex',
                      flexDirection: 'column',
                      gap: 0.75,
                    })}
                  >
                    <Box display="flex" justifyContent="space-between" alignItems="center">
                      <Typography variant="caption" fontWeight={700} color="primary">
                        {formatDisplayMonth(periodBucket.period, locale)}
                      </Typography>
                      <Typography
                        variant="caption"
                        fontWeight={700}
                        color="text.secondary"
                        sx={{ fontVariantNumeric: 'tabular-nums' }}
                      >
                        {formatSignedCurrencyBRL(periodBucket.periodSignedTotal)}
                      </Typography>
                    </Box>

                    {periodBucket.categories.map((cat) => (
                      <Box
                        key={`${periodBucket.period}-${cat.categoryName}`}
                        display="flex"
                        justifyContent="space-between"
                        alignItems="center"
                        gap={1}
                      >
                        <Typography variant="body2" color="text.primary" noWrap title={cat.categoryName}>
                          {cat.categoryName}
                        </Typography>
                        <Typography
                          variant="body2"
                          fontWeight={600}
                          sx={(theme) => ({
                            fontVariantNumeric: 'tabular-nums',
                            flexShrink: 0,
                            color:
                              cat.transactionAmountSum > 0
                                ? theme.palette.analytics?.income || theme.palette.success.main
                                : cat.transactionAmountSum < 0
                                  ? theme.palette.analytics?.overBudget || theme.palette.error.main
                                  : theme.palette.text.primary,
                          })}
                        >
                          {formatSignedCurrencyBRL(cat.transactionAmountSum)}
                        </Typography>
                      </Box>
                    ))}
                  </Box>
                ))}
              </Box>
            </GoalAnalyticsCard>
          );
        })}
      </GoalsGrid>
    </AnalyticsPanelTemplate>
  );
});

GoalsSummarySection.displayName = 'GoalsSummarySection';

export default GoalsSummarySection;
