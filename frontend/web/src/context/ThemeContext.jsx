/* eslint-disable react-refresh/only-export-components */
import React, { createContext, useState, useMemo, useEffect } from 'react';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import { getDesignTokens } from '../theme/theme';

/**
 * React context exposing the active theme mode ("light" or "dark") and toggle handler.
 */
export const ThemeContext = createContext({
  mode: 'light',
  toggleColorMode: () => {},
});

/**
 * Application Theme Provider
 * Persists the user's selected color mode, synchronizes the root `data-theme` attribute
 * with global CSS variables, and supplies the corresponding MUI theme instance.
 *
 * @param {Object} props - Component properties.
 * @param {React.ReactNode} props.children - Nested application tree.
 * @returns {JSX.Element} The theme-wrapped application tree.
 */
export const ThemeContextProvider = ({ children }) => {
  const [mode, setMode] = useState(() => {
    return localStorage.getItem('themeMode') || 'light';
  });

  useEffect(() => {
    localStorage.setItem('themeMode', mode);
    if (typeof document !== 'undefined') {
      document.documentElement.setAttribute('data-theme', mode);
    }
  }, [mode]);

  const colorMode = useMemo(
    () => ({
      mode,
      toggleColorMode: () => {
        setMode((prevMode) => (prevMode === 'light' ? 'dark' : 'light'));
      },
    }),
    [mode]
  );

  const theme = useMemo(() => createTheme(getDesignTokens(mode)), [mode]);

  return (
    <ThemeContext.Provider value={colorMode}>
      <ThemeProvider theme={theme}>
        {children}
      </ThemeProvider>
    </ThemeContext.Provider>
  );
};
