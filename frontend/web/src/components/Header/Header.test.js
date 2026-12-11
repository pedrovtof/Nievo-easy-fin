import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { getDesignTokens } from '../../theme/theme.js';
import { hexToRgba, resolveHeaderThemeStyles } from './helpers.js';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Parses a 6-digit hex color or rgba() CSS string into normalized RGB channels.
 *
 * @param {string} color - Hexadecimal or rgba() color string.
 * @returns {{ r: number, g: number, b: number, a: number }} Parsed color channels.
 */
const parseCssColor = (color) => {
  const rgbaMatch = color.match(
    /^rgba?\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)(?:\s*,\s*([0-9.]+))?\s*\)$/i
  );
  if (rgbaMatch) {
    return {
      r: Number(rgbaMatch[1]),
      g: Number(rgbaMatch[2]),
      b: Number(rgbaMatch[3]),
      a: rgbaMatch[4] === undefined ? 1 : Number(rgbaMatch[4]),
    };
  }

  const hex = color.trim().replace(/^#/, '');
  return {
    r: parseInt(hex.slice(0, 2), 16),
    g: parseInt(hex.slice(2, 4), 16),
    b: parseInt(hex.slice(4, 6), 16),
    a: 1,
  };
};

/**
 * Alpha-composites a semi-transparent foreground color over an opaque backdrop color.
 *
 * @param {string} foreground - Translucent or opaque foreground CSS color.
 * @param {string} backdrop - Opaque backdrop hex color.
 * @returns {{ r: number, g: number, b: number }} Resulting blended RGB channels.
 */
const compositeOver = (foreground, backdrop) => {
  const fg = parseCssColor(foreground);
  const bg = parseCssColor(backdrop);
  return {
    r: Math.round(fg.r * fg.a + bg.r * (1 - fg.a)),
    g: Math.round(fg.g * fg.a + bg.g * (1 - fg.a)),
    b: Math.round(fg.b * fg.a + bg.b * (1 - fg.a)),
  };
};

/**
 * Computes WCAG 2.1 relative luminance for an RGB triplet.
 *
 * @param {{ r: number, g: number, b: number }} rgb - RGB color triplet (0-255).
 * @returns {number} Relative luminance value between 0 and 1.
 */
const relativeLuminance = ({ r, g, b }) => {
  const linear = [r, g, b].map((channel) => {
    const srgb = channel / 255;
    return srgb <= 0.03928 ? srgb / 12.92 : ((srgb + 0.055) / 1.055) ** 2.4;
  });
  return 0.2126 * linear[0] + 0.7152 * linear[1] + 0.0722 * linear[2];
};

/**
 * Computes the WCAG 2.1 contrast ratio between two RGB colors.
 *
 * @param {{ r: number, g: number, b: number }} first - First RGB color.
 * @param {{ r: number, g: number, b: number }} second - Second RGB color.
 * @returns {number} Contrast ratio (>= 1).
 */
const contrastRatio = (first, second) => {
  const l1 = relativeLuminance(first);
  const l2 = relativeLuminance(second);
  const lighter = Math.max(l1, l2);
  const darker = Math.min(l1, l2);
  return (lighter + 0.05) / (darker + 0.05);
};

/**
 * Unit and contract test suite verifying Header Light (Ethos Clarity) and
 * Dark (Nocturnal Calm) surface tokens, typography contrast, status chip legibility,
 * and theme-aware body styling.
 */
test('hexToRgba converts 6-digit and 3-digit hex colors accurately and returns unparseable inputs safely', () => {
  assert.equal(hexToRgba('#232527', 0.85), 'rgba(35, 37, 39, 0.85)');
  assert.equal(hexToRgba('#ffffff', 0.8), 'rgba(255, 255, 255, 0.8)');
  assert.equal(hexToRgba('#fff', 0.5), 'rgba(255, 255, 255, 0.5)');
  assert.equal(hexToRgba('transparent', 0.5), 'transparent');
});

test('resolveHeaderThemeStyles resolves Nocturnal Calm dark tokens from theme.js without white washout', () => {
  const darkTheme = getDesignTokens('dark');
  const tokens = resolveHeaderThemeStyles(darkTheme);

  assert.equal(tokens.isDark, true);
  assert.equal(tokens.backgroundColor, 'rgba(35, 37, 39, 0.85)');
  assert.equal(tokens.backdropFilter, 'blur(20px)');
  assert.equal(tokens.backgroundImage, 'none');
  assert.equal(tokens.borderBottom, '1px solid rgba(190, 198, 220, 0.08)');
  assert.equal(tokens.greetingColor, '#e3e2e6');
  assert.equal(tokens.subtitleColor, '#c3c6cf');
  assert.equal(tokens.chipBackground, '#35373a');
  assert.equal(tokens.chipColor, '#86cbff');
  assert.equal(tokens.chipBorder, '1px solid rgba(134, 203, 255, 0.24)');
  assert.equal(tokens.notificationIconColor, '#c3c6cf');
  assert.equal(tokens.badgeRingColor, '#232527');
  assert.equal(tokens.logoutIconColor, '#ffb4ab');
});

test('resolveHeaderThemeStyles preserves Ethos Clarity light tokens from theme.js', () => {
  const lightTheme = getDesignTokens('light');
  const tokens = resolveHeaderThemeStyles(lightTheme);

  assert.equal(tokens.isDark, false);
  assert.equal(tokens.backgroundColor, 'rgba(255, 255, 255, 0.8)');
  assert.equal(tokens.backdropFilter, 'blur(20px)');
  assert.equal(tokens.backgroundImage, 'none');
  assert.equal(tokens.borderBottom, 'none');
  assert.equal(tokens.greetingColor, '#1a1c1e');
  assert.equal(tokens.subtitleColor, '#43474e');
  assert.equal(tokens.chipBackground, '#eef0f4');
  assert.equal(tokens.chipColor, '#00639e');
  assert.equal(tokens.chipBorder, 'none');
  assert.equal(tokens.notificationIconColor, '#43474e');
  assert.equal(tokens.badgeRingColor, '#ffffff');
  assert.equal(tokens.logoutIconColor, '#ba1a1a');
});

test('Header foreground elements meet WCAG AA+ (>= 4.5:1) contrast in both Light and Dark themes', () => {
  for (const mode of ['light', 'dark']) {
    const theme = getDesignTokens(mode);
    const tokens = resolveHeaderThemeStyles(theme);
    const compositedHeaderBg = compositeOver(tokens.backgroundColor, theme.palette.background.default);

    const greetingContrast = contrastRatio(parseCssColor(tokens.greetingColor), compositedHeaderBg);
    const subtitleContrast = contrastRatio(parseCssColor(tokens.subtitleColor), compositedHeaderBg);
    const chipContrast = contrastRatio(
      parseCssColor(tokens.chipColor),
      parseCssColor(tokens.chipBackground)
    );
    const notifContrast = contrastRatio(
      parseCssColor(tokens.notificationIconColor),
      compositedHeaderBg
    );
    const logoutContrast = contrastRatio(
      parseCssColor(tokens.logoutIconColor),
      compositedHeaderBg
    );
    const primaryButtonBgContrast = contrastRatio(
      parseCssColor(theme.palette.primary.main),
      compositedHeaderBg
    );

    assert.ok(
      greetingContrast >= 4.5,
      `${mode} greeting contrast (${greetingContrast.toFixed(2)}) must be >= 4.5`
    );
    assert.ok(
      subtitleContrast >= 4.5,
      `${mode} subtitle contrast (${subtitleContrast.toFixed(2)}) must be >= 4.5`
    );
    assert.ok(
      greetingContrast > subtitleContrast,
      `${mode} greeting contrast (${greetingContrast.toFixed(2)}) must exceed subtitle contrast (${subtitleContrast.toFixed(2)})`
    );
    assert.ok(
      chipContrast >= 4.5,
      `${mode} status chip contrast (${chipContrast.toFixed(2)}) must be >= 4.5`
    );
    assert.ok(
      notifContrast >= 4.5,
      `${mode} notifications icon contrast (${notifContrast.toFixed(2)}) must be >= 4.5`
    );
    assert.ok(
      logoutContrast >= 4.5,
      `${mode} logout icon contrast (${logoutContrast.toFixed(2)}) must be >= 4.5`
    );
    assert.ok(
      primaryButtonBgContrast >= 4.5,
      `${mode} primary CTA surface contrast (${primaryButtonBgContrast.toFixed(2)}) must be >= 4.5`
    );
  }
});

test('Header styles and View use theme-aware styled exports without hardcoded light-only backgrounds or opaque hex borders', () => {
  const stylesSource = fs.readFileSync(path.join(__dirname, 'styles.js'), 'utf-8');
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');

  assert.match(stylesSource, /import\s*\{\s*resolveHeaderThemeStyles\s*\}\s*from\s*'\.\/helpers'/);
  assert.doesNotMatch(stylesSource, /backgroundColor:\s*'rgba\(255,\s*255,\s*255,\s*0\.8\)'/);
  assert.match(stylesSource, /backgroundColor:\s*tokens\.backgroundColor/);
  assert.match(stylesSource, /backdropFilter:\s*tokens\.backdropFilter/);
  assert.match(stylesSource, /backgroundImage:\s*tokens\.backgroundImage/);
  assert.match(stylesSource, /export const GreetingTitle\s*=/);
  assert.match(stylesSource, /export const GreetingSubtitle\s*=/);
  assert.match(stylesSource, /export const StatusChip\s*=/);
  assert.match(stylesSource, /export const NotificationIconButton\s*=/);
  assert.doesNotMatch(stylesSource, /1px solid #/);

  assert.match(viewSource, /<HeaderContainer\s+position="static"\s+elevation=\{0\}>/);
  assert.match(viewSource, /<GreetingTitle\s+variant="h3">/);
  assert.match(viewSource, /<StatusChip\s+label=\{userStatus\}\s+size="small"\s*\/>/);
  assert.match(viewSource, /<GreetingSubtitle\s+variant="subtitle1">/);
  assert.match(viewSource, /<NotificationIconButton[\s\S]*?aria-label="Notifications"/);
  assert.match(viewSource, /aria-label="Logout"/);
});

test('Global index.css and ThemeContext synchronize dark-mode body background without white bleed-through', () => {
  const cssSource = fs.readFileSync(path.join(__dirname, '../../index.css'), 'utf-8');
  const themeContextSource = fs.readFileSync(
    path.join(__dirname, '../../context/ThemeContext.jsx'),
    'utf-8'
  );

  assert.doesNotMatch(cssSource, /background-color:\s*#f7f9fc/i);
  assert.match(cssSource, /:root\[data-theme='dark'\]\s*\{[\s\S]*?--app-background-default:\s*#1a1c1e;/);
  assert.match(cssSource, /background-color:\s*var\(--app-background-default\);/);
  assert.match(
    themeContextSource,
    /document\.documentElement\.setAttribute\('data-theme',\s*mode\)/
  );
});
