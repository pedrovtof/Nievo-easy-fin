import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { useText } from '../../hooks/useText.js';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Unit and contract test suite for the reusable EntityEditModal component.
 */
test('EntityEditModal styles match Stitch Light (Ethos Clarity) and Dark (Nocturnal Calm) design tokens using a fast scrim without backdrop-filter blur', () => {
  const stylesSource = fs.readFileSync(path.join(__dirname, 'styles.js'), 'utf-8');

  assert.match(stylesSource, /maxWidth:\s*520/);
  assert.match(stylesSource, /borderRadius:\s*16/);
  assert.match(stylesSource, /overflow:\s*'hidden'/);
  assert.match(stylesSource, /contain:\s*'layout paint style'/);
  assert.match(
    stylesSource,
    /backgroundColor:\s*isDark\s*\?\s*'rgba\(15, 20, 26, 0\.72\)'\s*:\s*'rgba\(15, 23, 42, 0\.45\)'/
  );
  assert.doesNotMatch(stylesSource, /\bbackdropFilter\b/);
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

  // Ensure the entity context bar renders as a single centered tonal div without an inner pill div
  assert.doesNotMatch(stylesSource, /EntitySwitcherPill/);
  assert.match(
    stylesSource,
    /export const EntitySwitcherTrack\s*=\s*styled\(Box\)\(\(\{\s*theme\s*\}\)\s*=>\s*\{[\s\S]*?display:\s*'flex'[\s\S]*?alignItems:\s*'center'[\s\S]*?justifyContent:\s*'center'[\s\S]*?textAlign:\s*'center'[\s\S]*?backgroundColor:\s*isDark\s*\?\s*'#181D26'\s*:\s*'#f2f4f4'[\s\S]*?color:\s*isDark\s*\?\s*'#dfe2ec'\s*:\s*'#2d3435'/
  );
});

test('EntityEditModal View and Controller apply performance guards, accessibility attributes, single centered context bar, and omit Delete when onDelete is absent', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');

  assert.match(viewSource, /const MODAL_TRANSITION_DURATION = \{ enter: 120, exit: 90 \};/);
  assert.match(viewSource, /disableScrollLock/);
  assert.match(viewSource, /transitionDuration=\{MODAL_TRANSITION_DURATION\}/);
  assert.match(viewSource, /const paperProps = useMemo\(/);
  assert.match(viewSource, /PaperProps=\{paperProps\}/);
  assert.match(viewSource, /const showDeleteButton = typeof onDelete === 'function';/);
  assert.match(viewSource, /\{showDeleteButton && \(/);
  assert.match(viewSource, /role:\s*'dialog'/);
  assert.match(viewSource, /'aria-modal':\s*'true'/);
  assert.match(viewSource, /aria-labelledby=\{titleId\}/);
  assert.match(viewSource, /aria-label=\{closeAriaLabel\}/);
  assert.doesNotMatch(viewSource, /EntitySwitcherPill/);
  assert.doesNotMatch(viewSource, /role="tablist"/);
  assert.doesNotMatch(viewSource, /role="tab"/);
  assert.match(
    viewSource,
    /<EntitySwitcherTrack\s+role="note"\s+aria-label=\{entityTypeAriaLabel\}>\s*\{entityLabel\}\s*<\/EntitySwitcherTrack>/
  );
  assert.match(viewSource, /export const EntityEditToggleCard\s*=\s*memo\(/);
  assert.match(viewSource, /const EntityEditModalView\s*=\s*memo\(/);

  assert.match(controllerSource, /const EntityEditModal\s*=\s*memo\(/);
  assert.match(controllerSource, /if\s*\(!open\)\s*\{\s*return null;\s*\}/);
  assert.match(controllerSource, /onDelete\s*=\s*null/);
  assert.match(controllerSource, /event\.preventDefault\(\)/);
  assert.match(controllerSource, /if\s*\(submitting\)\s*return;/);
});

test('None of the 5 CRUD pages pass onDelete to EntityEditModal and all isolate background lists from edit modal renders', () => {
  const pages = ['Banks', 'Cards', 'Budget', 'Categories', 'Transactions'];

  for (const page of pages) {
    const viewRelPath = `../../pages/${page}/View.jsx`;
    const controllerRelPath = `../../pages/${page}/index.jsx`;
    const viewSource = fs.readFileSync(path.join(__dirname, viewRelPath), 'utf-8');
    const controllerSource = fs.readFileSync(path.join(__dirname, controllerRelPath), 'utf-8');

    assert.match(viewSource, /<EntityEditModal[\s\S]*?>/, `${viewRelPath} must render EntityEditModal`);
    assert.doesNotMatch(viewSource, /\bonDelete\s*=/, `${viewRelPath} must not pass onDelete`);
    assert.match(viewSource, new RegExp(`const ${page}MainContent = memo\\(`), `${viewRelPath} must memoize main background content`);
    assert.match(viewSource, /\{editModalOpen && \(/, `${viewRelPath} must lazily build edit modal form children when open`);
    assert.match(controllerSource, /const handleOpenEditModal = useCallback\(/, `${controllerRelPath} must memoize handleOpenEditModal`);
    assert.match(controllerSource, /const handleEditFormChange = useCallback\(/, `${controllerRelPath} must memoize handleEditFormChange`);
  }
});

test('useText returns a referentially stable localization API across calls', () => {
  const first = useText();
  const second = useText();

  assert.strictEqual(first, second);
  assert.strictEqual(first.t, second.t);
  assert.equal(first.t('EntityEditModal.title'), 'Edit Entity');
  assert.equal(first.t('EntityEditModal.saveChanges'), 'Save Changes');
});

test('Global dark theme fixes 6-digit hex color for primary.dim in theme.js', () => {
  const themeSource = fs.readFileSync(path.join(__dirname, '../../theme/theme.js'), 'utf-8');
  assert.match(themeSource, /primary:\s*\{\s*main:\s*'#bec6dc',\s*dim:\s*'#a3adbe'\s*\}/);
  assert.doesNotMatch(themeSource, /#a3ad2['"]/);
});
