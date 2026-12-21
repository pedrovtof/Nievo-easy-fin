/* eslint-disable react-refresh/only-export-components */
import React, { createContext, useContext, useState, useMemo, useEffect, useCallback } from 'react';
import {
  DEFAULT_LOCALE,
  SUPPORTED_LOCALES,
  getTranslationsByLocale,
} from '../content/index.js';

const STORAGE_KEY = 'nievo_app_locale';

/**
 * React context storing the active application locale, default locale metadata,
 * localized copy tree, and locale switcher handler.
 */
export const LanguageContext = createContext(null);

/**
 * Normalizes a candidate locale string against supported application locales.
 *
 * @param {string|null|undefined} candidate - Locale candidate string.
 * @returns {string|null} Matching supported locale or null when unsupported.
 */
const normalizeSupportedLocale = (candidate) => {
  if (typeof candidate !== 'string') return null;
  const lowered = candidate.trim().toLowerCase();
  return SUPPORTED_LOCALES.includes(lowered) ? lowered : null;
};

/**
 * Resolves the initial active locale using explicit prop override, persisted storage,
 * or the primary application default (`pt-br`).
 *
 * @param {string|undefined} initialLocale - Optional explicit initial locale.
 * @returns {string} Valid supported locale identifier.
 */
const resolveInitialLocale = (initialLocale) => {
  const fromProp = normalizeSupportedLocale(initialLocale);
  if (fromProp) return fromProp;

  if (typeof window !== 'undefined' && window.localStorage) {
    const fromStorage = normalizeSupportedLocale(window.localStorage.getItem(STORAGE_KEY));
    if (fromStorage) return fromStorage;
  }

  return DEFAULT_LOCALE;
};

/**
 * Global Language Provider
 * Manages reactive bilingual copy (`pt-br` primary default + `en-us`), persists selection
 * in localStorage, and synchronizes `document.documentElement.lang`.
 *
 * @param {Object} props - Provider properties.
 * @param {React.ReactNode} props.children - Nested application tree.
 * @param {string} [props.initialLocale] - Optional explicit initial locale (useful in tests).
 * @returns {JSX.Element} Provider wrapping children with localization state.
 */
export const LanguageProvider = ({ children, initialLocale }) => {
  const [locale, setLocaleState] = useState(() => resolveInitialLocale(initialLocale));

  useEffect(() => {
    if (typeof window !== 'undefined' && window.localStorage) {
      window.localStorage.setItem(STORAGE_KEY, locale);
    }
    if (typeof document !== 'undefined') {
      document.documentElement.lang = locale;
    }
  }, [locale]);

  const setLocale = useCallback((nextLocale) => {
    const normalized = normalizeSupportedLocale(nextLocale);
    if (normalized) {
      setLocaleState(normalized);
    }
  }, []);

  const value = useMemo(
    () => ({
      locale,
      defaultLocale: DEFAULT_LOCALE,
      supportedLocales: SUPPORTED_LOCALES,
      setLocale,
      content: getTranslationsByLocale(locale),
    }),
    [locale, setLocale]
  );

  return (
    <LanguageContext.Provider value={value}>
      {children}
    </LanguageContext.Provider>
  );
};

/**
 * Hook exposing the active locale, default locale, switcher callback, and localized content tree.
 * Throws a descriptive error if invoked outside of `<LanguageProvider>`.
 *
 * @returns {{ locale: string, defaultLocale: string, supportedLocales: readonly string[], setLocale: (locale: string) => void, content: Object }} Active language state.
 */
export const useLanguage = () => {
  const context = useContext(LanguageContext);
  if (!context) {
    throw new Error('useLanguage must be used within a LanguageProvider.');
  }
  return context;
};
