import { styled } from '@mui/material/styles';
import { Box, Card, LinearProgress } from '@mui/material';

/**
 * Root container for the Financial Analytics Dashboard following The Silent Navigator
 * editorial rhythm and generous breathing room.
 */
export const DashboardContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(3.5),
  width: '100%',
  maxWidth: 1320,
  margin: '0 auto',
  paddingBottom: theme.spacing(4),
}));

/**
 * Asymmetric 12-column analytical row mirroring Stitch Financial Control Dashboard
 * (8-column primary chart + 4-column ring chart on desktop, stacked on mobile/tablet).
 */
export const AnalyticsAsymmetricRow = styled(Box)(({ theme }) => ({
  display: 'grid',
  gridTemplateColumns: '1fr',
  gap: theme.spacing(3),
  [theme.breakpoints.up('lg')]: {
    gridTemplateColumns: 'minmax(0, 2fr) minmax(0, 1fr)',
  },
}));

/**
 * Tonal filter bar container using subtle surface contrast instead of rigid solid borders.
 */
export const FilterBarSurface = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';
  const analytics = theme.palette.analytics || {};
  return {
    display: 'flex',
    flexDirection: 'column',
    gap: theme.spacing(2),
    padding: theme.spacing(2.5),
    borderRadius: 20,
    backgroundColor: isDark
      ? analytics.cardElevated || theme.palette.background.paper
      : theme.palette.background.paper,
    border: isDark
      ? `1px solid ${analytics.ghostBorder || 'rgba(143, 160, 184, 0.14)'}`
      : 'none',
    boxShadow: isDark
      ? 'none'
      : analytics.ambientShadow || '0px 24px 48px rgba(45, 52, 53, 0.06)',
  };
});

/**
 * Stitch-inspired KPI metric card with subtle corner accent halo and tonal layering.
 */
export const KpiCard = styled(Card, {
  shouldForwardProp: (prop) => prop !== 'accentTone',
})(({ theme, accentTone }) => {
  const isDark = theme.palette.mode === 'dark';
  const analytics = theme.palette.analytics || {};
  const toneColors = {
    income: analytics.incomeSoft || 'rgba(20, 108, 46, 0.12)',
    outcome: analytics.overBudgetSoft || 'rgba(186, 26, 26, 0.10)',
    primary: isDark ? 'rgba(183, 200, 225, 0.10)' : 'rgba(85, 95, 113, 0.08)',
  };

  return {
    position: 'relative',
    overflow: 'hidden',
    padding: theme.spacing(3),
    display: 'flex',
    flexDirection: 'column',
    justifyContent: 'space-between',
    minHeight: 168,
    borderRadius: 20,
    backgroundColor: isDark
      ? analytics.cardElevated || theme.palette.background.paper
      : theme.palette.background.paper,
    border: isDark
      ? `1px solid ${analytics.ghostBorder || 'rgba(143, 160, 184, 0.14)'}`
      : 'none',
    boxShadow: isDark
      ? 'none'
      : analytics.ambientShadow || '0px 24px 48px rgba(45, 52, 53, 0.06)',
    '&::after': {
      content: '""',
      position: 'absolute',
      top: -28,
      right: -28,
      width: 120,
      height: 120,
      borderRadius: '50%',
      backgroundColor: toneColors[accentTone] || toneColors.primary,
      pointerEvents: 'none',
    },
  };
});

/**
 * Divider-free daily balance row using alternating tonal surfaces on hover.
 */
export const DailyRowCard = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';
  const analytics = theme.palette.analytics || {};
  return {
    display: 'grid',
    gridTemplateColumns: 'minmax(110px, 1.3fr) repeat(3, minmax(95px, 1fr))',
    alignItems: 'center',
    gap: theme.spacing(1.5),
    padding: theme.spacing(1.75, 2),
    borderRadius: 14,
    backgroundColor: isDark
      ? analytics.surfaceSubtle || theme.palette.surface?.main
      : analytics.surfaceSubtle || theme.palette.surface?.main,
    transition: 'background-color 150ms ease',
    '&:hover': {
      backgroundColor: theme.palette.surface?.high,
    },
    [theme.breakpoints.down('sm')]: {
      gridTemplateColumns: '1fr 1fr',
      rowGap: theme.spacing(1),
    },
  };
});

/**
 * Responsive grid for active financial goal progress cards inspired by Stitch Goals & Budget Planning.
 */
export const GoalsGrid = styled(Box)(({ theme }) => ({
  display: 'grid',
  gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))',
  gap: theme.spacing(2.5),
}));

/**
 * Individual financial goal card highlighting healthy, near-limit, or over-limit statuses.
 */
export const GoalAnalyticsCard = styled(Box, {
  shouldForwardProp: (prop) => prop !== 'statusTone',
})(({ theme, statusTone }) => {
  const isDark = theme.palette.mode === 'dark';
  const analytics = theme.palette.analytics || {};
  const isOver = statusTone === 'over';
  const isWarning = statusTone === 'warning';

  let borderColor = isDark
    ? analytics.ghostBorder || 'rgba(143, 160, 184, 0.14)'
    : 'transparent';
  if (isOver) {
    borderColor = isDark ? 'rgba(245, 101, 101, 0.35)' : 'rgba(186, 26, 26, 0.25)';
  } else if (isWarning) {
    borderColor = isDark ? 'rgba(237, 137, 54, 0.35)' : 'rgba(201, 100, 20, 0.24)';
  }

  return {
    position: 'relative',
    overflow: 'hidden',
    display: 'flex',
    flexDirection: 'column',
    gap: theme.spacing(2),
    padding: theme.spacing(2.5),
    borderRadius: 18,
    backgroundColor: isDark
      ? analytics.surfaceSubtle || theme.palette.surface?.main
      : analytics.surfaceSubtle || theme.palette.surface?.main,
    border: `1px solid ${borderColor}`,
  };
});

/**
 * Goal progress bar with semantic tone support (primary, discretionary warning, or over-budget striped danger).
 */
export const GoalProgressBar = styled(LinearProgress, {
  shouldForwardProp: (prop) => prop !== 'statusTone',
})(({ theme, statusTone }) => {
  const isDark = theme.palette.mode === 'dark';
  const analytics = theme.palette.analytics || {};
  let barColor = theme.palette.primary.main;
  let stripedBg = 'none';

  if (statusTone === 'over') {
    barColor = analytics.overBudget || theme.palette.error.main;
    stripedBg =
      'linear-gradient(45deg, rgba(255,255,255,0.22) 25%, transparent 25%, transparent 50%, rgba(255,255,255,0.22) 50%, rgba(255,255,255,0.22) 75%, transparent 75%, transparent)';
  } else if (statusTone === 'warning') {
    barColor = analytics.discretionary || '#ed8936';
  } else if (statusTone === 'percent') {
    barColor = analytics.essential || theme.palette.tertiary?.main || theme.palette.primary.main;
  }

  return {
    height: 10,
    borderRadius: 999,
    backgroundColor: isDark ? 'rgba(255, 255, 255, 0.08)' : 'rgba(85, 95, 113, 0.14)',
    '& .MuiLinearProgress-bar': {
      borderRadius: 999,
      backgroundColor: barColor,
      backgroundImage: stripedBg,
      backgroundSize: '1rem 1rem',
    },
  };
});
