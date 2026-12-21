/* eslint-disable react-refresh/only-export-components */
import { useContext } from 'react';
import { ThemeContext, ThemeContextProvider } from '../../context/ThemeContext';
import { lightTheme, createLightTheme, lightAnalyticsTokens } from './lightTheme';
import { darkTheme, createDarkTheme, darkAnalyticsTokens } from './darkTheme';

/**
 * Alias for the canonical application theme provider supporting both Ethos Clarity (light)
 * and Nocturnal Calm (dark) modes.
 */
export const ThemeModeProvider = ThemeContextProvider;

/**
 * Hook returning the active theme mode state, theme object, and mode toggle controls.
 *
 * @returns {{ mode: 'light'|'dark', setMode: Function, toggleMode: Function, toggleColorMode: Function, theme: Object }} Active theme controller.
 */
export const useThemeMode = () => useContext(ThemeContext);

export {
  lightTheme,
  darkTheme,
  createLightTheme,
  createDarkTheme,
  lightAnalyticsTokens,
  darkAnalyticsTokens,
};
