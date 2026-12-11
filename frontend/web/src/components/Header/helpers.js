/**
 * Converts a 3-digit or 6-digit hexadecimal color string into an RGBA CSS color string.
 *
 * @param {string} hexColor - Hexadecimal color string (e.g., "#232527" or "#fff").
 * @param {number} alpha - Opacity value between 0 and 1.
 * @returns {string} Formatted `rgba(r, g, b, alpha)` CSS string, or the original input when unparseable.
 */
export const hexToRgba = (hexColor, alpha) => {
  if (typeof hexColor !== 'string') {
    return hexColor;
  }

  const normalized = hexColor.trim().replace(/^#/, '');
  let expanded = normalized;

  if (normalized.length === 3) {
    expanded = normalized
      .split('')
      .map((char) => `${char}${char}`)
      .join('');
  }

  if (!/^[0-9a-fA-F]{6}$/.test(expanded)) {
    return hexColor;
  }

  const red = parseInt(expanded.slice(0, 2), 16);
  const green = parseInt(expanded.slice(2, 4), 16);
  const blue = parseInt(expanded.slice(4, 6), 16);

  return `rgba(${red}, ${green}, ${blue}, ${alpha})`;
};

/**
 * Resolves theme-aware visual tokens for the top Header bar across Light (Ethos Clarity)
 * and Dark (Nocturnal Calm) modes.
 *
 * Ensures the sticky frosted header derives its translucent background from `palette.background.paper`,
 * disables MUI Paper elevation washout overlays (`backgroundImage: 'none'`), and maintains
 * WCAG AA+ contrast for greeting text, subtitle, status badge, and quick action icons.
 *
 * @param {Object} theme - Active MUI theme (or design-token object containing `palette`).
 * @returns {Object} Resolved Header surface, typography, badge, and icon style tokens.
 */
export const resolveHeaderThemeStyles = (theme) => {
  const palette = theme?.palette ?? {};
  const isDark = palette.mode === 'dark';

  const paperColor = palette.background?.paper || (isDark ? '#232527' : '#ffffff');
  const primaryMain = palette.primary?.main || (isDark ? '#bec6dc' : '#555f71');
  const tertiaryMain = palette.tertiary?.main || (isDark ? '#86cbff' : '#00639e');
  const textPrimary = palette.text?.primary || (isDark ? '#e3e2e6' : '#1a1c1e');
  const textSecondary = palette.text?.secondary || (isDark ? '#c3c6cf' : '#43474e');
  const errorMain = palette.error?.main || (isDark ? '#ffb4ab' : '#ba1a1a');
  const surfaceHigh = palette.surface?.high || (isDark ? '#2a2c2e' : '#eef0f4');
  const surfaceHighest = palette.surface?.highest || (isDark ? '#35373a' : '#e2e5ea');

  return {
    isDark,
    backgroundColor: hexToRgba(paperColor, isDark ? 0.85 : 0.8),
    backdropFilter: 'blur(20px)',
    backgroundImage: 'none',
    borderBottom: isDark ? `1px solid ${hexToRgba(primaryMain, 0.08)}` : 'none',
    greetingColor: textPrimary,
    subtitleColor: textSecondary,
    chipBackground: isDark ? surfaceHighest : surfaceHigh,
    chipColor: tertiaryMain,
    chipBorder: isDark ? `1px solid ${hexToRgba(tertiaryMain, 0.24)}` : 'none',
    notificationIconColor: textSecondary,
    notificationHoverBackground: hexToRgba(primaryMain, isDark ? 0.12 : 0.08),
    badgeRingColor: paperColor,
    logoutIconColor: errorMain,
  };
};
