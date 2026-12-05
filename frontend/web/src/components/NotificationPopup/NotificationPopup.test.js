import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Unit test suite for the reusable NotificationPopup component.
 */
test('NotificationPopup defines DEFAULT_NOTIFICATION_TIMEOUT as 3500 ms (3.5 seconds) and defaults to top-center Snackbar with filled Alert', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');
  const stylesSource = fs.readFileSync(path.join(__dirname, 'styles.js'), 'utf-8');

  assert.match(viewSource, /export const DEFAULT_NOTIFICATION_TIMEOUT\s*=\s*3500;/);
  assert.match(viewSource, /autoHideDuration\s*=\s*DEFAULT_NOTIFICATION_TIMEOUT/);
  assert.match(
    viewSource,
    /anchorOrigin\s*=\s*\{\s*vertical:\s*['"]top['"],\s*horizontal:\s*['"]center['"]\s*\}/
  );
  assert.match(viewSource, /<Snackbar[\s\S]*?autoHideDuration=\{autoHideDuration\}/);
  assert.match(viewSource, /variant="filled"/);

  assert.match(controllerSource, /export\s*\{\s*DEFAULT_NOTIFICATION_TIMEOUT\s*\}/);
  assert.match(controllerSource, /autoHideDuration\s*=\s*DEFAULT_NOTIFICATION_TIMEOUT/);
  assert.match(controllerSource, /notification\?\.open/);
  assert.match(controllerSource, /notification\?\.message/);
  assert.match(controllerSource, /notification\?\.severity\s*\|\|\s*['"]success['"]/);

  assert.doesNotMatch(stylesSource, /1px solid/);
});
