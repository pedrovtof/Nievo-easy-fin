import texts from '../locales/texts.json' with { type: 'json' };

/**
 * Resolves a dot-delimited localization key from the static texts dictionary.
 *
 * @param {string} key - Dot-separated translation path (e.g., "EntityEditModal.title").
 * @returns {string} Localized string or the original key when missing.
 */
const translateText = (key) => {
  const keys = key.split('.');
  let result = texts;
  for (const k of keys) {
    if (result && result[k]) {
      result = result[k];
    } else {
      console.warn(`Text key not found: ${key}`);
      return key;
    }
  }
  return result;
};

const TEXT_HOOK_RESULT = Object.freeze({ t: translateText });

/**
 * Provides a referentially stable localization lookup helper so memoized child
 * components do not re-render due to newly allocated translation functions.
 *
 * @returns {{ t: (key: string) => string }} Stable localization API object.
 */
export const useText = () => TEXT_HOOK_RESULT;
