import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Unit and contract test suite for the reusable EntityEditModal component.
 */
test('EntityEditModal styles match Stitch Light (Ethos Clarity) and Dark (Nocturnal Calm) design tokens without opaque borders', () => {
  const stylesSource = fs.readFileSync(path.join(__dirname, 'styles.js'), 'utf-8');

  assert.match(stylesSource, /maxWidth:\s*520/);
  assert.match(stylesSource, /borderRadius:\s*16/);
  assert.match(stylesSource, /overflow:\s*'hidden'/);
  assert.match(stylesSource, /backdropFilter:\s*isDark\s*\?\s*'blur\(12px\)'\s*:\s*'blur\(4px\)'/);
  assert.match(stylesSource, /backgroundColor:\s*isDark\s*\?\s*'#283140'\s*:\s*'#ffffff'/);
  assert.match(stylesSource, /1px solid rgba\(143, 160, 184, 0\.14\)/);
  assert.match(stylesSource, /0px 24px 48px rgba\(45, 52, 53, 0\.14\)/);
  assert.match(stylesSource, /fontFamily:\s*'"Manrope", sans-serif'/);
  assert.match(stylesSource, /fontFamily:\s*'"Inter", sans-serif'/);
  assert.match(stylesSource, /maxHeight:\s*'65vh'/);
  assert.match(stylesSource, /overflowY:\s*'auto'/);
  assert.match(stylesSource, /rgba\(242, 244, 244, 0\.6\)/);
  assert.match(stylesSource, /#1c2027/);
  assert.match(stylesSource, /export const EntityEditFieldRow\s*=/);
  assert.match(stylesSource, /export const EntityEditContextBanner\s*=/);
  assert.match(stylesSource, /export const EntityEditToggleCardContainer\s*=/);
  assert.match(stylesSource, /export const TertiarySwitch\s*=/);

  // Ensure no heavy opaque 1px solid borders exist
  assert.doesNotMatch(stylesSource, /1px solid #/);
});

test('EntityEditModal View implements accessibility attributes, Stitch segmented pill bar, and omits Delete button when onDelete is absent', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');

  assert.match(viewSource, /const showDeleteButton = typeof onDelete === 'function';/);
  assert.match(viewSource, /\{showDeleteButton && \(/);
  assert.match(viewSource, /role:\s*'dialog'/);
  assert.match(viewSource, /'aria-modal':\s*'true'/);
  assert.match(viewSource, /aria-labelledby=\{titleId\}/);
  assert.match(viewSource, /aria-label=\{closeAriaLabel\}/);
  assert.match(viewSource, /role="tablist"/);
  assert.match(viewSource, /role="tab"/);
  assert.match(viewSource, /aria-selected="true"/);
  assert.match(viewSource, /export const EntityEditToggleCard\s*=/);

  assert.match(controllerSource, /onDelete\s*=\s*null/);
  assert.match(controllerSource, /event\.preventDefault\(\)/);
  assert.match(controllerSource, /if\s*\(submitting\)\s*return;/);
});

test('None of the 5 CRUD pages pass onDelete to EntityEditModal (update must never inactivate entities)', () => {
  const pageViews = [
    '../../pages/Banks/View.jsx',
    '../../pages/Cards/View.jsx',
    '../../pages/Budget/View.jsx',
    '../../pages/Categories/View.jsx',
    '../../pages/Transactions/View.jsx',
  ];

  for (const relPath of pageViews) {
    const viewSource = fs.readFileSync(path.join(__dirname, relPath), 'utf-8');
    assert.match(viewSource, /<EntityEditModal[\s\S]*?>/, `${relPath} must render EntityEditModal`);
    assert.doesNotMatch(viewSource, /\bonDelete\s*=/, `${relPath} must not pass onDelete`);
  }
});

test('Global dark theme fixes 6-digit hex color for primary.dim in theme.js', () => {
  const themeSource = fs.readFileSync(path.join(__dirname, '../../theme/theme.js'), 'utf-8');
  assert.match(themeSource, /primary:\s*\{\s*main:\s*'#bec6dc',\s*dim:\s*'#a3adbe'\s*\}/);
  assert.doesNotMatch(themeSource, /#a3ad2['"]/);
});
