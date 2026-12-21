import React from 'react';
import { render } from '@testing-library/react';
import { ThemeModeProvider } from '../theme';
import { LanguageProvider } from '../global/i18n/LanguageContext';

/**
 * Renders a React UI tree wrapped in the canonical ThemeModeProvider (Light/Dark)
 * and LanguageProvider (`pt-br`/`en-us`), clearing persisted localStorage preferences
 * before every render for deterministic test isolation.
 *
 * @param {React.ReactElement} ui - Component or page element under test.
 * @param {Object} [options={}] - Rendering options.
 * @param {'light'|'dark'} [options.mode='light'] - Initial color theme mode.
 * @param {'pt-br'|'en-us'} [options.locale='pt-br'] - Initial UI locale.
 * @returns {import('@testing-library/react').RenderResult} React Testing Library render result.
 */
export const renderWithProviders = (
  ui,
  { mode = 'light', locale = 'pt-br', ...renderOptions } = {}
) => {
  if (typeof window !== 'undefined' && window.localStorage) {
    window.localStorage.clear();
  }

  const Wrapper = ({ children }) => (
    <ThemeModeProvider initialMode={mode}>
      <LanguageProvider initialLocale={locale}>
        {children}
      </LanguageProvider>
    </ThemeModeProvider>
  );

  return render(ui, { wrapper: Wrapper, ...renderOptions });
};
