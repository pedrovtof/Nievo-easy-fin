import React, { memo, useMemo } from 'react';
import { Box, Chip, Skeleton, Typography } from '@mui/material';
import AccountBalanceIcon from '@mui/icons-material/AccountBalance';
import PaymentsOutlinedIcon from '@mui/icons-material/PaymentsOutlined';
import CreditCardOutlinedIcon from '@mui/icons-material/CreditCardOutlined';
import TrendingUpIcon from '@mui/icons-material/TrendingUp';
import TrendingDownIcon from '@mui/icons-material/TrendingDown';
import TrendingFlatIcon from '@mui/icons-material/TrendingFlat';
import MetricSummaryGridTemplate from '../../../../core/templates/MetricSummaryGridTemplate';
import { KpiCard } from '../../styles';
import { formatCurrencyBRL } from '../../helpers';

/**
 * Top KPI summary section inspired by Stitch Financial Control Dashboard displaying
 * Net Balance, Total Income, and Total Expenses in Brazilian Real (R$) with tabular numerals.
 *
 * @param {Object} props - Component properties.
 * @param {Object} props.copy - Localized copy slice from `content.DASHBOARD.SUMMARY_KPI`.
 * @param {Object} props.balanceData - Normalized `summary-balance` data object.
 * @param {boolean} [props.loading=false] - Displays skeletons while fetching.
 * @returns {JSX.Element} The rendered KPI grid section.
 */
const BalanceKpiSection = memo(({ copy = {}, balanceData, loading = false }) => {
  const total = Number(balanceData?.total) || 0;
  const totalIncome = Number(balanceData?.totalIncome) || 0;
  const totalOutcome = Number(balanceData?.totalOutcome) || 0;
  const activeDaysCount = Array.isArray(balanceData?.dailyItems)
    ? balanceData.dailyItems.length
    : 0;

  const cards = useMemo(() => {
    const netCopy = copy.netBalance || {};
    const incomeCopy = copy.totalIncome || {};
    const outcomeCopy = copy.totalOutcome || {};

    let netBadgeLabel = netCopy.neutralBadge || '';
    let netTone = 'neutral';
    if (total > 0) {
      netBadgeLabel = netCopy.positiveBadge || '';
      netTone = 'income';
    } else if (total < 0) {
      netBadgeLabel = netCopy.negativeBadge || '';
      netTone = 'outcome';
    }

    return [
      {
        id: 'net-balance',
        accentTone: 'primary',
        label: netCopy.label,
        formattedValue: formatCurrencyBRL(total),
        badgeLabel: netBadgeLabel,
        badgeTone: netTone,
        caption: `${activeDaysCount} ${netCopy.captionSuffix || ''}`.trim(),
        icon: AccountBalanceIcon,
      },
      {
        id: 'total-income',
        accentTone: 'income',
        label: incomeCopy.label,
        formattedValue: `+${formatCurrencyBRL(totalIncome)}`,
        badgeLabel: incomeCopy.badge,
        badgeTone: 'income',
        caption: incomeCopy.caption,
        icon: PaymentsOutlinedIcon,
      },
      {
        id: 'total-outcome',
        accentTone: 'outcome',
        label: outcomeCopy.label,
        formattedValue: `-${formatCurrencyBRL(totalOutcome)}`,
        badgeLabel: outcomeCopy.badge,
        badgeTone: 'outcome',
        caption: outcomeCopy.caption,
        icon: CreditCardOutlinedIcon,
      },
    ];
  }, [copy, total, totalIncome, totalOutcome, activeDaysCount]);

  return (
    <MetricSummaryGridTemplate
      items={cards}
      columns={{ xs: 1, sm: 2, md: 3 }}
      gap={3}
      ariaLabel={copy.ariaLabel}
      testId="dashboard-kpi-section"
      renderItem={(item) => {
        const IconComponent = item.icon;
        return (
          <KpiCard accentTone={item.accentTone} data-testid={`kpi-card-${item.id}`}>
            <Box display="flex" justifyContent="space-between" alignItems="flex-start" zIndex={1}>
              <Box minWidth={0}>
                <Typography variant="body2" color="text.secondary" fontWeight={500} mb={0.75}>
                  {item.label}
                </Typography>
                {loading ? (
                  <Skeleton width={160} height={42} data-testid={`kpi-skeleton-${item.id}`} />
                ) : (
                  <Typography
                    variant="h3"
                    data-testid={`kpi-value-${item.id}`}
                    sx={(theme) => {
                      const analytics = theme.palette.analytics || {};
                      let valueColor = theme.palette.text.primary;
                      if (item.id === 'total-income') {
                        valueColor = analytics.income || theme.palette.success.main;
                      } else if (item.id === 'total-outcome') {
                        valueColor = analytics.overBudget || theme.palette.error.main;
                      }
                      return {
                        fontFamily: '"Manrope", sans-serif',
                        fontWeight: 700,
                        fontSize: { xs: '1.65rem', md: '1.9rem' },
                        letterSpacing: '-0.02em',
                        fontVariantNumeric: 'tabular-nums',
                        color: valueColor,
                      };
                    }}
                  >
                    {item.formattedValue}
                  </Typography>
                )}
              </Box>

              <Box
                sx={(theme) => {
                  const analytics = theme.palette.analytics || {};
                  const bgMap = {
                    income: analytics.incomeSoft || 'rgba(20, 108, 46, 0.12)',
                    outcome: analytics.overBudgetSoft || 'rgba(186, 26, 26, 0.10)',
                    primary: theme.palette.surface?.high,
                  };
                  const colorMap = {
                    income: analytics.income || theme.palette.success.main,
                    outcome: analytics.overBudget || theme.palette.error.main,
                    primary: theme.palette.primary.main,
                  };
                  return {
                    width: 44,
                    height: 44,
                    borderRadius: 2.5,
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    flexShrink: 0,
                    bgcolor: bgMap[item.accentTone] || theme.palette.surface?.high,
                    color: colorMap[item.accentTone] || theme.palette.primary.main,
                  };
                }}
              >
                <IconComponent fontSize="small" />
              </Box>
            </Box>

            <Box display="flex" alignItems="center" gap={1.25} mt={2.5} flexWrap="wrap" zIndex={1}>
              <Chip
                size="small"
                icon={
                  item.badgeTone === 'income' ? (
                    <TrendingUpIcon sx={{ fontSize: 14 }} />
                  ) : item.badgeTone === 'outcome' ? (
                    <TrendingDownIcon sx={{ fontSize: 14 }} />
                  ) : (
                    <TrendingFlatIcon sx={{ fontSize: 14 }} />
                  )
                }
                label={item.badgeLabel}
                sx={(theme) => {
                  const analytics = theme.palette.analytics || {};
                  if (item.badgeTone === 'income') {
                    return {
                      bgcolor: analytics.incomeSoft || 'rgba(20, 108, 46, 0.12)',
                      color: analytics.income || theme.palette.success.main,
                      fontWeight: 700,
                      fontSize: '0.72rem',
                      '& .MuiChip-icon': { color: 'inherit' },
                    };
                  }
                  if (item.badgeTone === 'outcome') {
                    return {
                      bgcolor: analytics.overBudgetSoft || 'rgba(186, 26, 26, 0.10)',
                      color: analytics.overBudget || theme.palette.error.main,
                      fontWeight: 700,
                      fontSize: '0.72rem',
                      '& .MuiChip-icon': { color: 'inherit' },
                    };
                  }
                  return {
                    bgcolor: theme.palette.surface?.high,
                    color: theme.palette.text.secondary,
                    fontWeight: 700,
                    fontSize: '0.72rem',
                    '& .MuiChip-icon': { color: 'inherit' },
                  };
                }}
              />
              <Typography variant="caption" color="text.secondary">
                {item.caption}
              </Typography>
            </Box>
          </KpiCard>
        );
      }}
    />
  );
});

BalanceKpiSection.displayName = 'BalanceKpiSection';

export default BalanceKpiSection;
