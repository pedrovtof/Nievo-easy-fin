/* eslint-disable react-refresh/only-export-components */
import React, { createContext, useState, useMemo, useEffect, useCallback } from 'react';
import { ThemeProvider } from '@mui/material/styles';
import { lightTheme } from '../core/theme/lightTheme';
import { darkTheme } from '../core/theme/darkTheme';

/**
 * React context exposing the active theme mode ("light" or "dark"), explicit setter,
 * and toggle helpers shared across application screens.
 */
export const ThemeContext = createContext({
  mode: 'light',
  setMode: () => {},
  toggleColorMode: () => {},
  toggleMode: () => {},
  theme: lightTheme,
});

/**
 * Safely reads persisted theme preference from browser storage.
 *
 * @param {'light'|'dark'|undefined} initialMode - Optional explicit initial theme mode.
 * @returns {'light'|'dark'} Normalized initial theme mode.
 */
const resolveInitialThemeMode = (initialMode) => {
  if (initialMode === 'light' || initialMode === 'dark') {
    return initialMode;
  }
  if (typeof window !== 'undefined' && window.localStorage) {
    const stored = window.localStorage.getItem('themeMode');
    if (stored === 'light' || stored === 'dark') {
      return stored;
    }
  }
  return 'light';
};

/**
 * Application Theme Provider
 * Persists the user's selected color mode, synchronizes the root `data-theme` attribute
 * with global CSS variables, and supplies the corresponding Ethos Clarity / Nocturnal Calm MUI theme.
 *
 * @param {Object} props - Component properties.
 * @param {React.ReactNode} props.children - Nested application tree.
 * @param {'light'|'dark'} [props.initialMode] - Optional explicit initial theme mode (primarily for testing).
 * @returns {JSX.Element} The theme-wrapped application tree.
 */
export const ThemeContextProvider = ({ children, initialMode }) => {
  const [mode, setModeState] = useState(() => resolveInitialThemeMode(initialMode));

  useEffect(() => {
    if (typeof window !== 'undefined' && window.localStorage) {
      window.localStorage.setItem('themeMode', mode);
    }
    if (typeof document !== 'undefined') {
      document.documentElement.setAttribute('data-theme', mode);
    }
  }, [mode]);

  const setMode = useCallback((nextMode) => {
    if (nextMode === 'light' || nextMode === 'dark') {
      setModeState(nextMode);
    }
  }, []);

  const toggleColorMode = useCallback(() => {
    setModeState((prevMode) => (prevMode === 'light' ? 'dark' : 'light'));
  }, []);

  const theme = useMemo(() => (mode === 'dark' ? darkTheme : lightTheme), [mode]);

  const colorMode = useMemo(
    () => ({
      mode,
      setMode,
      toggleColorMode,
      toggleMode: toggleColorMode,
      theme,
    }),
    [mode, setMode, toggleColorMode, theme]
  );

  return (
    <ThemeContext.Provider value={colorMode}>
      <ThemeProvider theme={theme}>
        {children}
      </ThemeProvider>
    </ThemeContext.Provider>
  );
};
