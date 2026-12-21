import { createTheme } from '@mui/material/styles';
import { getDesignTokens } from '../../theme/theme';

/**
 * Semantic analytics palette tokens derived from Stitch "Nocturnal Calm" (Dark) design system.
 */
export const darkAnalyticsTokens = Object.freeze({
  income: '#48bb78',
  incomeSoft: 'rgba(72, 187, 120, 0.15)',
  essential: '#4299e1',
  essentialSoft: 'rgba(66, 153, 225, 0.16)',
  discretionary: '#ed8936',
  discretionarySoft: 'rgba(237, 137, 54, 0.16)',
  overBudget: '#f56565',
  overBudgetSoft: 'rgba(245, 101, 101, 0.15)',
  ghostBorder: 'rgba(143, 160, 184, 0.14)',
  cardElevated: '#1c2027',
  surfaceSubtle: '#181c23',
  chartGrid: 'rgba(190, 198, 220, 0.10)',
  ambientShadow: 'none',
});

/**
 * Builds the Dark MUI theme instance ("Nocturnal Calm") including semantic analytics tokens.
 *
 * @returns {import('@mui/material/styles').Theme} Configured Dark MUI theme.
 */
export const createDarkTheme = () => {
  const base = getDesignTokens('dark');
  return createTheme({
    ...base,
    palette: {
      ...base.palette,
      analytics: darkAnalyticsTokens,
    },
  });
};

export const darkTheme = createDarkTheme();
