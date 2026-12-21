import React, { memo, useMemo } from 'react';
import { Box, Typography, useTheme } from '@mui/material';
import AnalyticsPanelTemplate from '../../../../core/templates/AnalyticsPanelTemplate';
import { formatCurrencyBRL } from '../../helpers';

const RING_RADIUS = 40;
const RING_CIRCUMFERENCE = 2 * Math.PI * RING_RADIUS;

/**
 * Budget Allocation Donut Ring Chart inspired by Stitch Financial Control Dashboard.
 * Visualizes category share derived from `GET /api/public/v1/payment/summary-goals`.
 *
 * @param {Object} props - Component properties.
 * @param {Object} props.copy - Localized copy slice from `content.DASHBOARD.ALLOCATION`.
 * @param {Object} props.commonCopy - Localized copy slice from `content.COMMON`.
 * @param {Array<Object>} props.categoryAllocations - Normalized category share slices.
 * @param {number} props.totalVolume - Combined absolute category volume in BRL.
 * @param {boolean} props.loading - Whether goals summary is loading.
 * @param {string|null} props.error - Error message if goals fetch failed.
 * @param {() => void} props.onRetry - Retry callback on error.
 * @returns {JSX.Element} The rendered category allocation ring chart panel.
 */
const CategoryAllocationChart = memo(({
  copy = {},
  commonCopy = {},
  categoryAllocations = [],
  totalVolume = 0,
  loading = false,
  error = null,
  onRetry,
}) => {
  const theme = useTheme();

  const paletteSwatches = useMemo(() => {
    const analytics = theme.palette.analytics || {};
    return [
      analytics.essential || theme.palette.tertiary?.main || '#00639e',
      analytics.discretionary || '#ed8936',
      analytics.income || theme.palette.success.main,
      analytics.overBudget || theme.palette.error.main,
      theme.palette.primary.main,
      theme.palette.secondary.main,
    ];
  }, [theme]);

  const ringSegments = useMemo(() => {
    const visible = categoryAllocations.slice(0, 6);
    return visible.reduce(
      (acc, item, idx) => {
        const ratio = totalVolume > 0 ? item.volume / totalVolume : 0;
        const strokeLength = ratio * RING_CIRCUMFERENCE;
        const rotationDeg = acc.offsetRatio * 360;
        return {
          offsetRatio: acc.offsetRatio + ratio,
          segments: [
            ...acc.segments,
            {
              ...item,
              color: paletteSwatches[idx % paletteSwatches.length],
              strokeDasharray: `${strokeLength.toFixed(2)} ${RING_CIRCUMFERENCE.toFixed(2)}`,
              rotationDeg,
            },
          ],
        };
      },
      { offsetRatio: 0, segments: [] }
    ).segments;
  }, [categoryAllocations, totalVolume, paletteSwatches]);

  const trackColor =
    theme.palette.mode === 'dark'
      ? 'rgba(255, 255, 255, 0.08)'
      : theme.palette.surface?.high || '#eef0f4';

  return (
    <AnalyticsPanelTemplate
      title={copy.title}
      subtitle={copy.subtitle}
      loading={loading}
      loadingLabel={commonCopy.states?.loading}
      error={error}
      onRetry={onRetry}
      retryLabel={commonCopy.actions?.retry}
      empty={ringSegments.length === 0}
      emptyMessage={copy.emptyMessage}
      ariaLabel={copy.ariaLabel}
      testId="dashboard-allocation-section"
    >
      <Box
        display="flex"
        flexDirection="column"
        alignItems="center"
        justifyContent="center"
        gap={3}
        flex={1}
      >
        <Box sx={{ position: 'relative', width: 184, height: 184 }}>
          <svg
            role="img"
            aria-label={copy.ariaLabel}
            viewBox="0 0 100 100"
            style={{ width: '100%', height: '100%', transform: 'rotate(-90deg)' }}
          >
            <circle
              cx="50"
              cy="50"
              r={RING_RADIUS}
              fill="none"
              stroke={trackColor}
              strokeWidth="12"
            />
            {ringSegments.map((segment) => (
              <circle
                key={segment.id}
                cx="50"
                cy="50"
                r={RING_RADIUS}
                fill="none"
                stroke={segment.color}
                strokeWidth="12"
                strokeDasharray={segment.strokeDasharray}
                style={{
                  transform: `rotate(${segment.rotationDeg}deg)`,
                  transformOrigin: '50% 50%',
                }}
              />
            ))}
          </svg>

          <Box
            sx={{
              position: 'absolute',
              inset: 0,
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              justifyContent: 'center',
              textAlign: 'center',
              px: 2,
            }}
          >
            <Typography variant="caption" color="text.secondary">
              {copy.centerLabel}
            </Typography>
            <Typography
              variant="subtitle1"
              data-testid="allocation-total-volume"
              sx={{
                fontFamily: '"Manrope", sans-serif',
                fontWeight: 700,
                color: 'text.primary',
                fontVariantNumeric: 'tabular-nums',
              }}
            >
              {formatCurrencyBRL(totalVolume)}
            </Typography>
          </Box>
        </Box>

        <Box width="100%" display="flex" flexDirection="column" gap={1.5}>
          {ringSegments.map((segment) => (
            <Box
              key={segment.id}
              data-testid={`allocation-legend-${segment.id}`}
              display="flex"
              alignItems="center"
              justifyContent="space-between"
              gap={1.5}
            >
              <Box display="flex" alignItems="center" gap={1} minWidth={0}>
                <Box
                  sx={{
                    width: 10,
                    height: 10,
                    borderRadius: '50%',
                    bgcolor: segment.color,
                    flexShrink: 0,
                  }}
                />
                <Typography
                  variant="body2"
                  color="text.primary"
                  fontWeight={500}
                  noWrap
                  title={segment.categoryName}
                >
                  {segment.categoryName}
                </Typography>
              </Box>
              <Box display="flex" alignItems="center" gap={1.25} flexShrink={0}>
                <Typography
                  variant="caption"
                  color="text.secondary"
                  sx={{ fontVariantNumeric: 'tabular-nums' }}
                >
                  {formatCurrencyBRL(segment.volume)}
                </Typography>
                <Typography
                  variant="body2"
                  fontWeight={700}
                  color="text.primary"
                  sx={{ fontVariantNumeric: 'tabular-nums', minWidth: 42, textAlign: 'right' }}
                >
                  {`${segment.percentage}%`}
                </Typography>
              </Box>
            </Box>
          ))}
        </Box>
      </Box>
    </AnalyticsPanelTemplate>
  );
});

CategoryAllocationChart.displayName = 'CategoryAllocationChart';

export default CategoryAllocationChart;
