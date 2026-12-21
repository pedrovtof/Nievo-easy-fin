import contentData from './index.json' with { type: 'json' };

/**
 * Primary application locale used when no persisted user preference is present.
 */
export const DEFAULT_LOCALE = 'pt-br';

/**
 * Supported locale identifiers available in the centralized content dictionary.
 */
export const SUPPORTED_LOCALES = Object.freeze(Object.keys(contentData));

/**
 * Raw multi-language copy dictionary imported from `content/index.json`.
 */
export const translations = contentData;

/**
 * Resolves the localized copy tree for a given locale, safely falling back to `DEFAULT_LOCALE`.
 *
 * @param {string} [locale=DEFAULT_LOCALE] - Requested locale key (e.g., "pt-br" or "en-us").
 * @returns {Object} Copy dictionary for the resolved locale.
 */
export const getTranslationsByLocale = (locale = DEFAULT_LOCALE) => {
  const normalized = typeof locale === 'string' ? locale.trim().toLowerCase() : DEFAULT_LOCALE;
  if (Object.prototype.hasOwnProperty.call(translations, normalized)) {
    return translations[normalized];
  }
  return translations[DEFAULT_LOCALE];
};
