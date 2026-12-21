import React, { memo } from 'react';
import { Box, Typography } from '@mui/material';
import AnalyticsPanelTemplate from '../../../../core/templates/AnalyticsPanelTemplate';
import PaginationBarTemplate from '../../../../core/templates/PaginationBarTemplate';
import { DailyRowCard } from '../../styles';
import {
  BALANCE_PAGE_SIZE_OPTIONS,
  formatCurrencyBRL,
  formatDisplayDate,
  formatSignedCurrencyBRL,
} from '../../helpers';

/**
 * Divider-free daily balance breakdown list consuming paginated rows from
 * `GET /api/public/v1/payment/summary-balance` under The Silent Navigator tonal layering.
 *
 * @param {Object} props - Component properties.
 * @param {Object} props.copy - Localized copy slice from `content.DASHBOARD.DAILY_BREAKDOWN`.
 * @param {Object} props.commonCopy - Localized copy slice from `content.COMMON`.
 * @param {Array<Object>} props.dailyItems - Paginated daily items ordered descending.
 * @param {Object} props.pagination - Pagination state ({ page, pageSize, records }).
 * @param {string} props.locale - Active UI locale (`pt-br` or `en-us`).
 * @param {boolean} props.loading - Whether daily balance data is loading.
 * @param {string|null} props.error - Error message if request failed.
 * @param {() => void} props.onRetry - Retry callback on error.
 * @param {(nextPage: number) => void} props.onPageChange - Page change callback.
 * @param {(nextPageSize: number) => void} props.onPageSizeChange - Page size change callback.
 * @returns {JSX.Element} The rendered daily balance breakdown section.
 */
const DailyBalanceSection = memo(({
  copy = {},
  commonCopy = {},
  dailyItems = [],
  pagination = { page: 1, pageSize: 15, records: 0 },
  locale = 'pt-br',
  loading = false,
  error = null,
  onRetry,
  onPageChange,
  onPageSizeChange,
}) => {
  const columns = copy.columns || {};

  return (
    <AnalyticsPanelTemplate
      title={copy.title}
      subtitle={copy.subtitle}
      loading={loading}
      loadingLabel={commonCopy.states?.loading}
      error={error}
      onRetry={onRetry}
      retryLabel={commonCopy.actions?.retry}
      empty={dailyItems.length === 0}
      emptyMessage={copy.emptyMessage}
      ariaLabel={copy.ariaLabel}
      testId="dashboard-daily-section"
      footer={
        !error && (
          <PaginationBarTemplate
            page={pagination.page}
            pageSize={pagination.pageSize}
            totalRecords={pagination.records}
            pageSizeOptions={BALANCE_PAGE_SIZE_OPTIONS}
            onPageChange={onPageChange}
            onPageSizeChange={onPageSizeChange}
            labels={commonCopy.pagination}
            disabled={loading}
            testId="balance-pagination"
          />
        )
      }
    >
      <Box
        sx={{
          display: { xs: 'none', sm: 'grid' },
          gridTemplateColumns: 'minmax(110px, 1.3fr) repeat(3, minmax(95px, 1fr))',
          gap: 1.5,
          px: 2,
        }}
      >
        <Typography variant="caption" color="text.secondary" fontWeight={700} sx={{ textTransform: 'uppercase', letterSpacing: '0.04em' }}>
          {columns.date}
        </Typography>
        <Typography variant="caption" color="text.secondary" fontWeight={700} textAlign="right" sx={{ textTransform: 'uppercase', letterSpacing: '0.04em' }}>
          {columns.income}
        </Typography>
        <Typography variant="caption" color="text.secondary" fontWeight={700} textAlign="right" sx={{ textTransform: 'uppercase', letterSpacing: '0.04em' }}>
          {columns.outcome}
        </Typography>
        <Typography variant="caption" color="text.secondary" fontWeight={700} textAlign="right" sx={{ textTransform: 'uppercase', letterSpacing: '0.04em' }}>
          {columns.net}
        </Typography>
      </Box>

      <Box display="flex" flexDirection="column" gap={1.25}>
        {dailyItems.map((row) => (
          <DailyRowCard key={row.date} data-testid={`daily-row-${row.date}`}>
            <Box>
              <Typography variant="body2" fontWeight={700} color="text.primary">
                {formatDisplayDate(row.date, locale)}
              </Typography>
              <Typography variant="caption" color="text.secondary" sx={{ fontVariantNumeric: 'tabular-nums' }}>
                {row.date}
              </Typography>
            </Box>

            <Typography
              variant="body2"
              fontWeight={600}
              textAlign={{ xs: 'left', sm: 'right' }}
              sx={(theme) => ({
                color: theme.palette.analytics?.income || theme.palette.success.main,
                fontVariantNumeric: 'tabular-nums',
              })}
            >
              {`+${formatCurrencyBRL(row.income)}`}
            </Typography>

            <Typography
              variant="body2"
              fontWeight={600}
              textAlign={{ xs: 'left', sm: 'right' }}
              sx={(theme) => ({
                color: theme.palette.analytics?.overBudget || theme.palette.error.main,
                fontVariantNumeric: 'tabular-nums',
              })}
            >
              {`-${formatCurrencyBRL(row.outcome)}`}
            </Typography>

            <Typography
              variant="body2"
              fontWeight={700}
              textAlign={{ xs: 'left', sm: 'right' }}
              sx={(theme) => ({
                color:
                  row.total > 0
                    ? theme.palette.analytics?.income || theme.palette.success.main
                    : row.total < 0
                      ? theme.palette.analytics?.overBudget || theme.palette.error.main
                      : theme.palette.text.primary,
                fontVariantNumeric: 'tabular-nums',
              })}
            >
              {formatSignedCurrencyBRL(row.total)}
            </Typography>
          </DailyRowCard>
        ))}
      </Box>
    </AnalyticsPanelTemplate>
  );
});

DailyBalanceSection.displayName = 'DailyBalanceSection';

export default DailyBalanceSection;
