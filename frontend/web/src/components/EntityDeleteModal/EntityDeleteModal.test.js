import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Unit and contract test suite for the reusable EntityDeleteModal component
 * and localized consequence messaging across all 5 core entity modules.
 */
test('EntityDeleteModal styles match The Silent Navigator Light and Dark design tokens using a fast scrim without backdrop-filter blur', () => {
  const stylesSource = fs.readFileSync(path.join(__dirname, 'styles.js'), 'utf-8');

  assert.match(stylesSource, /maxWidth:\s*480/);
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
  assert.match(stylesSource, /fontFamily:\s*'"Manrope", sans-serif'/);
  assert.match(stylesSource, /fontFamily:\s*'"Inter", sans-serif'/);
  assert.match(stylesSource, /export const ImpactNoticeBox\s*=/);
  assert.match(stylesSource, /export const CancelActionButton\s*=/);
  assert.match(stylesSource, /export const ConfirmActionButton\s*=/);

  // Ensure no heavy opaque 1px solid hex borders exist
  assert.doesNotMatch(stylesSource, /1px solid #/);
});

test('EntityDeleteModal View and Controller apply performance guards and render explanatory notice above CANCEL and CONFIRM buttons with accessibility and submitting lock', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');

  assert.match(viewSource, /const MODAL_TRANSITION_DURATION = \{ enter: 120, exit: 90 \};/);
  assert.match(viewSource, /disableScrollLock/);
  assert.match(viewSource, /transitionDuration=\{MODAL_TRANSITION_DURATION\}/);
  assert.match(viewSource, /const paperProps = useMemo\(/);
  assert.match(viewSource, /PaperProps=\{paperProps\}/);
  assert.match(viewSource, /const EntityDeleteModalView\s*=\s*memo\(/);
  assert.match(viewSource, /role:\s*'dialog'/);
  assert.match(viewSource, /'aria-modal':\s*'true'/);
  assert.match(viewSource, /aria-labelledby=\{titleId\}/);
  assert.match(viewSource, /aria-describedby=\{descriptionId\}/);
  assert.match(viewSource, /onClose=\{submitting \? undefined : onClose\}/);
  assert.match(viewSource, /<Alert severity=\{feedback\.type \|\| 'error'\}/);
  assert.match(viewSource, /<CancelActionButton[\s\S]*?>[\s\S]*?\{cancelLabel\}/);
  assert.match(viewSource, /<ConfirmActionButton[\s\S]*?onClick=\{onConfirm\}/);

  // Explanatory consequence text must appear above the action buttons footer
  const noticeIndex = viewSource.indexOf('<ImpactNoticeBox');
  const footerIndex = viewSource.indexOf('<DeleteModalFooter');
  assert.ok(noticeIndex !== -1 && footerIndex !== -1 && noticeIndex < footerIndex);

  assert.match(controllerSource, /const EntityDeleteModal\s*=\s*memo\(/);
  assert.match(controllerSource, /if\s*\(!open\)\s*\{\s*return null;\s*\}/);
  assert.match(controllerSource, /if\s*\(submitting\)\s*return;/);
  assert.match(controllerSource, /t\('EntityDeleteModal\.cancel'\)/);
  assert.match(controllerSource, /t\('EntityDeleteModal\.confirm'\)/);
});

test('Localized texts define explicit CANCEL/CONFIRM labels and cascade explanations for all 5 entities', () => {
  const textsRaw = fs.readFileSync(path.join(__dirname, '../../locales/texts.json'), 'utf-8');
  const texts = JSON.parse(textsRaw);

  assert.equal(texts.EntityDeleteModal.cancel, 'CANCEL');
  assert.equal(texts.EntityDeleteModal.confirm, 'CONFIRM');

  assert.match(texts.Banks.deleteDescription, /cards/i);
  assert.match(texts.Banks.deleteDescription, /transactions/i);

  assert.match(texts.Cards.deleteDescription, /card/i);
  assert.match(texts.Cards.deleteDescription, /transactions/i);

  assert.match(texts.Budget.deleteDescription, /categories/i);
  assert.match(texts.Budget.deleteDescription, /NOT be inactivated/i);

  assert.match(texts.Categories.deleteDescription, /subcategories/i);
  assert.match(texts.Categories.deleteDescription, /NOT be inactivated/i);

  assert.match(texts.Transactions.deleteDescription, /Cancelado/);
});

test('All 5 core entity pages integrate DeleteOutlineIcon and EntityDeleteModal without passing onDelete to EntityEditModal', () => {
  const pageViews = [
    '../../pages/Banks/View.jsx',
    '../../pages/Cards/View.jsx',
    '../../pages/Budget/View.jsx',
    '../../pages/Categories/View.jsx',
    '../../pages/Transactions/View.jsx',
  ];

  for (const relPath of pageViews) {
    const viewSource = fs.readFileSync(path.join(__dirname, relPath), 'utf-8');
    assert.match(viewSource, /DeleteOutlineIcon/, `${relPath} must render a trash icon`);
    assert.match(viewSource, /import EntityDeleteModal/, `${relPath} must import EntityDeleteModal`);
    assert.match(viewSource, /<EntityDeleteModal[\s\S]*?onConfirm=\{onConfirmDelete\}/, `${relPath} must wire EntityDeleteModal`);
    assert.doesNotMatch(viewSource, /\bonDelete\s*=/, `${relPath} must not pass onDelete`);
  }
});
