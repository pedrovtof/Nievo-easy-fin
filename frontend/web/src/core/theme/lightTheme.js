import { createTheme } from '@mui/material/styles';
import { getDesignTokens } from '../../theme/theme';

/**
 * Semantic analytics palette tokens derived from Stitch "Ethos Clarity" (Light) design system.
 */
export const lightAnalyticsTokens = Object.freeze({
  income: '#146c2e',
  incomeSoft: 'rgba(20, 108, 46, 0.12)',
  essential: '#00639e',
  essentialSoft: 'rgba(0, 99, 158, 0.12)',
  discretionary: '#c96414',
  discretionarySoft: 'rgba(201, 100, 20, 0.12)',
  overBudget: '#ba1a1a',
  overBudgetSoft: 'rgba(186, 26, 26, 0.10)',
  ghostBorder: 'rgba(172, 179, 180, 0.22)',
  cardElevated: '#ffffff',
  surfaceSubtle: '#f2f4f4',
  chartGrid: 'rgba(85, 95, 113, 0.10)',
  ambientShadow: '0px 24px 48px rgba(45, 52, 53, 0.06)',
});

/**
 * Builds the Light MUI theme instance ("Ethos Clarity") including semantic analytics tokens.
 *
 * @returns {import('@mui/material/styles').Theme} Configured Light MUI theme.
 */
export const createLightTheme = () => {
  const base = getDesignTokens('light');
  return createTheme({
    ...base,
    palette: {
      ...base.palette,
      analytics: lightAnalyticsTokens,
    },
  });
};

export const lightTheme = createLightTheme();
