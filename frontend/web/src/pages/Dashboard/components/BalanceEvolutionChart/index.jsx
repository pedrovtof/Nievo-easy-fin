import React, { memo, useMemo, useState } from 'react';
import { Box, Chip, Typography, useTheme } from '@mui/material';
import AnalyticsPanelTemplate from '../../../../core/templates/AnalyticsPanelTemplate';
import {
  formatCurrencyBRL,
  formatDisplayDate,
  formatShortAxisDate,
  formatSignedCurrencyBRL,
} from '../../helpers';

const SVG_WIDTH = 760;
const SVG_HEIGHT = 240;
const PAD_X = 28;
const PAD_TOP = 20;
const PAD_BOTTOM = 24;

/**
 * Computes SVG polyline coordinate pairs for a series of positive financial values.
 *
 * @param {Array<Object>} series - Chronologically ordered daily summary items.
 * @param {'income'|'outcome'} field - Metric property to plot.
 * @param {number} maxVal - Maximum chart scale value (> 0).
 * @returns {Array<{ x: number, y: number, point: Object }>} Computed SVG plot points.
 */
const buildSeriesPoints = (series, field, maxVal) => {
  const usableWidth = SVG_WIDTH - PAD_X * 2;
  const usableHeight = SVG_HEIGHT - PAD_TOP - PAD_BOTTOM;
  const stepX = series.length > 1 ? usableWidth / (series.length - 1) : 0;

  return series.map((point, index) => {
    const x = series.length === 1 ? SVG_WIDTH / 2 : PAD_X + index * stepX;
    const ratio = maxVal > 0 ? Math.max(0, Number(point[field]) || 0) / maxVal : 0;
    const y = PAD_TOP + usableHeight * (1 - ratio);
    return { x, y, point };
  });
};

/**
 * Converts plot points into a smooth SVG polyline `d` path.
 *
 * @param {Array<{ x: number, y: number }>} points - Plot coordinates.
 * @returns {string} SVG path `d` attribute string.
 */
const buildLinePath = (points) => {
  if (points.length === 0) return '';
  return points
    .map((pt, idx) => `${idx === 0 ? 'M' : 'L'} ${pt.x.toFixed(1)} ${pt.y.toFixed(1)}`)
    .join(' ');
};

/**
 * Converts plot points into a closed area fill path anchored at the chart baseline.
 *
 * @param {Array<{ x: number, y: number }>} points - Plot coordinates.
 * @returns {string} Closed SVG area path string.
 */
const buildAreaPath = (points) => {
  if (points.length === 0) return '';
  const baselineY = SVG_HEIGHT - PAD_BOTTOM;
  const line = buildLinePath(points);
  const first = points[0];
  const last = points[points.length - 1];
  return `${line} L ${last.x.toFixed(1)} ${baselineY} L ${first.x.toFixed(1)} ${baselineY} Z`;
};

/**
 * Cash Flow Evolution SVG chart inspired by Stitch Financial Control Dashboard.
 * Plots daily inflows and outflows from `summary-balance` with interactive point inspection.
 *
 * @param {Object} props - Component properties.
 * @param {Object} props.copy - Localized copy slice from `content.DASHBOARD.EVOLUTION`.
 * @param {Object} props.commonCopy - Localized copy slice from `content.COMMON`.
 * @param {Array<Object>} props.chartSeries - Chronological daily balance items.
 * @param {string} props.locale - Active UI locale (`pt-br` or `en-us`).
 * @param {boolean} props.loading - Whether balance data is loading.
 * @param {string|null} props.error - Error message if balance fetch failed.
 * @param {() => void} props.onRetry - Retry callback on error.
 * @returns {JSX.Element} The rendered evolution chart panel.
 */
const BalanceEvolutionChart = memo(({
  copy = {},
  commonCopy = {},
  chartSeries = [],
  locale = 'pt-br',
  loading = false,
  error = null,
  onRetry,
}) => {
  const theme = useTheme();
  const [selectedIndex, setSelectedIndex] = useState(null);

  const analytics = theme.palette.analytics || {};
  const incomeColor = analytics.income || theme.palette.success.main;
  const outcomeColor = analytics.overBudget || theme.palette.error.main;
  const gridColor = analytics.chartGrid || 'rgba(85, 95, 113, 0.12)';

  const chartGeometry = useMemo(() => {
    if (!Array.isArray(chartSeries) || chartSeries.length === 0) {
      return { maxVal: 0, incomePts: [], outcomePts: [], axisIndices: [] };
    }

    const maxVal = Math.max(
      1,
      ...chartSeries.map((pt) => Math.max(Number(pt.income) || 0, Number(pt.outcome) || 0))
    );

    const incomePts = buildSeriesPoints(chartSeries, 'income', maxVal);
    const outcomePts = buildSeriesPoints(chartSeries, 'outcome', maxVal);

    const total = chartSeries.length;
    const axisIndices =
      total <= 5
        ? chartSeries.map((_, i) => i)
        : [0, Math.floor((total - 1) * 0.25), Math.floor((total - 1) * 0.5), Math.floor((total - 1) * 0.75), total - 1];

    return { maxVal, incomePts, outcomePts, axisIndices };
  }, [chartSeries]);

  const activeIndex =
    selectedIndex !== null && selectedIndex < chartSeries.length
      ? selectedIndex
      : chartSeries.length > 0
        ? chartSeries.length - 1
        : null;

  const activePoint = activeIndex !== null ? chartSeries[activeIndex] : null;

  return (
    <AnalyticsPanelTemplate
      title={copy.title}
      subtitle={copy.subtitle}
      loading={loading}
      loadingLabel={commonCopy.states?.loading}
      error={error}
      onRetry={onRetry}
      retryLabel={commonCopy.actions?.retry}
      empty={chartSeries.length === 0}
      emptyMessage={copy.emptyMessage}
      ariaLabel={copy.ariaLabel}
      testId="dashboard-evolution-section"
      headerAction={
        <Box display="flex" alignItems="center" gap={1.5} flexWrap="wrap">
          <Box display="flex" alignItems="center" gap={0.75}>
            <Box sx={{ width: 10, height: 10, borderRadius: '50%', bgcolor: incomeColor }} />
            <Typography variant="caption" color="text.secondary" fontWeight={600}>
              {copy.incomeSeries}
            </Typography>
          </Box>
          <Box display="flex" alignItems="center" gap={0.75}>
            <Box sx={{ width: 10, height: 10, borderRadius: '50%', bgcolor: outcomeColor }} />
            <Typography variant="caption" color="text.secondary" fontWeight={600}>
              {copy.outcomeSeries}
            </Typography>
          </Box>
        </Box>
      }
    >
      {activePoint && (
        <Box
          data-testid="evolution-selected-summary"
          sx={(t) => ({
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'space-between',
            flexWrap: 'wrap',
            gap: 1.5,
            px: 2,
            py: 1.25,
            borderRadius: 2,
            bgcolor: t.palette.analytics?.surfaceSubtle || t.palette.surface?.main,
          })}
        >
          <Typography variant="caption" fontWeight={700} color="text.primary">
            {formatDisplayDate(activePoint.date, locale)}
          </Typography>
          <Box display="flex" alignItems="center" gap={1} flexWrap="wrap">
            <Chip
              size="small"
              label={`${copy.incomeSeries}: +${formatCurrencyBRL(activePoint.income)}`}
              sx={{
                bgcolor: analytics.incomeSoft || 'rgba(20, 108, 46, 0.12)',
                color: incomeColor,
                fontWeight: 600,
                fontVariantNumeric: 'tabular-nums',
              }}
            />
            <Chip
              size="small"
              label={`${copy.outcomeSeries}: -${formatCurrencyBRL(activePoint.outcome)}`}
              sx={{
                bgcolor: analytics.overBudgetSoft || 'rgba(186, 26, 26, 0.10)',
                color: outcomeColor,
                fontWeight: 600,
                fontVariantNumeric: 'tabular-nums',
              }}
            />
            <Chip
              size="small"
              label={`${copy.netSeries}: ${formatSignedCurrencyBRL(activePoint.total)}`}
              sx={{
                bgcolor: theme.palette.surface?.high,
                color: theme.palette.text.primary,
                fontWeight: 700,
                fontVariantNumeric: 'tabular-nums',
              }}
            />
          </Box>
        </Box>
      )}

      <Box sx={{ width: '100%', minHeight: 220, position: 'relative' }}>
        <svg
          role="img"
          aria-label={copy.ariaLabel}
          viewBox={`0 0 ${SVG_WIDTH} ${SVG_HEIGHT}`}
          style={{ width: '100%', height: 220, overflow: 'visible', display: 'block' }}
          preserveAspectRatio="none"
        >
          <defs>
            <linearGradient id="nievoIncomeGradient" x1="0" x2="0" y1="0" y2="1">
              <stop offset="0%" stopColor={incomeColor} stopOpacity="0.20" />
              <stop offset="100%" stopColor={incomeColor} stopOpacity="0" />
            </linearGradient>
            <linearGradient id="nievoOutcomeGradient" x1="0" x2="0" y1="0" y2="1">
              <stop offset="0%" stopColor={outcomeColor} stopOpacity="0.16" />
              <stop offset="100%" stopColor={outcomeColor} stopOpacity="0" />
            </linearGradient>
          </defs>

          {[0.25, 0.5, 0.75, 1].map((tick) => {
            const y = PAD_TOP + (SVG_HEIGHT - PAD_TOP - PAD_BOTTOM) * tick;
            return (
              <line
                key={tick}
                x1={PAD_X}
                x2={SVG_WIDTH - PAD_X}
                y1={y}
                y2={y}
                stroke={gridColor}
                strokeWidth="1"
              />
            );
          })}

          {chartGeometry.incomePts.length > 1 && (
            <>
              <path
                d={buildAreaPath(chartGeometry.incomePts)}
                fill="url(#nievoIncomeGradient)"
              />
              <path
                d={buildLinePath(chartGeometry.incomePts)}
                fill="none"
                stroke={incomeColor}
                strokeWidth="3"
                strokeLinecap="round"
                strokeLinejoin="round"
              />
            </>
          )}

          {chartGeometry.outcomePts.length > 1 && (
            <>
              <path
                d={buildAreaPath(chartGeometry.outcomePts)}
                fill="url(#nievoOutcomeGradient)"
              />
              <path
                d={buildLinePath(chartGeometry.outcomePts)}
                fill="none"
                stroke={outcomeColor}
                strokeWidth="3"
                strokeLinecap="round"
                strokeLinejoin="round"
              />
            </>
          )}

          {chartGeometry.incomePts.map((pt, idx) => (
            <circle
              key={`inc-${pt.point.date}`}
              cx={pt.x}
              cy={pt.y}
              r={activeIndex === idx ? 5.5 : 3.5}
              fill={theme.palette.background.paper}
              stroke={incomeColor}
              strokeWidth="2.5"
              style={{ cursor: 'pointer' }}
              onMouseEnter={() => setSelectedIndex(idx)}
              onClick={() => setSelectedIndex(idx)}
            />
          ))}

          {chartGeometry.outcomePts.map((pt, idx) => (
            <circle
              key={`out-${pt.point.date}`}
              cx={pt.x}
              cy={pt.y}
              r={activeIndex === idx ? 5.5 : 3.5}
              fill={theme.palette.background.paper}
              stroke={outcomeColor}
              strokeWidth="2.5"
              style={{ cursor: 'pointer' }}
              onMouseEnter={() => setSelectedIndex(idx)}
              onClick={() => setSelectedIndex(idx)}
            />
          ))}
        </svg>

        <Box
          display="flex"
          justifyContent="space-between"
          mt={1.25}
          px={1}
          data-testid="evolution-axis-labels"
        >
          {chartGeometry.axisIndices.map((idx) => (
            <Typography
              key={chartSeries[idx].date}
              variant="caption"
              color="text.secondary"
              sx={{ fontVariantNumeric: 'tabular-nums' }}
            >
              {formatShortAxisDate(chartSeries[idx].date, locale)}
            </Typography>
          ))}
        </Box>
      </Box>
    </AnalyticsPanelTemplate>
  );
});

BalanceEvolutionChart.displayName = 'BalanceEvolutionChart';

export default BalanceEvolutionChart;
