import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

/**
 * Unit and integration test suite for User Details endpoint (/api/public/v1/User/details)
 * across Settings page, Header navigation, and mockData interceptor.
 */
test('Settings API service exposes getUserDetails calling GET /api/public/v1/User/details and patchUser/updateSettings calling PATCH /api/public/v1/User via coreApi', () => {
  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /import\s*\{[^}]*coreApi[^}]*\}\s*from\s*['"]\.\.\/\.\.\/services\/api['"]/);
  assert.match(apiSource, /export const getUserDetails\s*=/);
  assert.match(apiSource, /coreApi\.get\(['"]\/api\/public\/v1\/User\/details['"]\)/);
  assert.match(apiSource, /export const parsePatchUserPhone\s*=/);
  assert.match(apiSource, /export const patchUser\s*=/);
  assert.match(apiSource, /export const updateSettings\s*=/);
  assert.match(apiSource, /coreApi\.patch\(['"]\/api\/public\/v1\/User['"]/);
  assert.match(apiSource, /full_name:/);
  assert.match(apiSource, /phone:\s*parsePatchUserPhone\(rawPhone\)/);
  assert.match(apiSource, /budget_alert:\s*budgetAlert/);
});

test('Settings Controller (index.jsx) fetches getUserDetails, normalizes name, email, phone, and status, fixes currency to BRL, sends PATCH payload on save, and uses top notification popup instead of browser alert()', () => {
  const controllerSource = fs.readFileSync(path.join(__dirname, 'index.jsx'), 'utf-8');
  assert.match(controllerSource, /getUserDetails/);
  assert.match(controllerSource, /export const normalizeUserDetailsProfile\s*=/);
  assert.match(controllerSource, /fullName:\s*raw\.name\s*\|\|\s*raw\.fullName/);
  assert.match(controllerSource, /phone:\s*raw\.phone/);
  assert.match(controllerSource, /status:\s*raw\.status\s*\|\|\s*['"]ACTIVE['"]/);
  assert.match(controllerSource, /currency:\s*['"]BRL['"]/);
  assert.doesNotMatch(controllerSource, /['"]USD['"]/);
  assert.match(controllerSource, /full_name:\s*profile\.fullName/);
  assert.match(controllerSource, /phone:\s*profile\.phone/);
  assert.match(controllerSource, /budget_alert:\s*toggles\.budgetWarnings/);
  assert.match(controllerSource, /setNotification\(/);
  assert.doesNotMatch(controllerSource, /\balert\s*\(/);

  const apiSource = fs.readFileSync(path.join(__dirname, 'api.js'), 'utf-8');
  assert.match(apiSource, /currency:\s*['"]BRL['"]/);
  assert.doesNotMatch(apiSource, /['"]USD['"]/);
});

test('Settings View (View.jsx) displays primary user details in a stacked vertical layout with top Snackbar popup and without Default Currency selector, duplicated status/phone, ProfileHeroCard, or unset toggles and complies with The Silent Navigator', () => {
  const viewSource = fs.readFileSync(path.join(__dirname, 'View.jsx'), 'utf-8');
  assert.match(viewSource, /export const formatUserPhone\s*=/);
  assert.match(viewSource, /User Details/);
  assert.match(viewSource, /formatUserPhone\(profile\.phone\)/);
  assert.match(viewSource, /label="Phone Number"/);
  assert.match(viewSource, /label="Email Address"[\s\S]*?disabled[\s\S]*?InputProps=\{\{\s*readOnly:\s*true\s*\}\}/);
  assert.match(viewSource, /import\s+NotificationPopup\s+from\s+['"]\.\.\/\.\.\/components\/NotificationPopup['"]/);
  assert.match(viewSource, /<NotificationPopup[\s\S]*?notification=\{notification\}[\s\S]*?onClose=\{onCloseNotification\}/);
  assert.doesNotMatch(viewSource, /onProfileChange\(['"]email['"]/);
  assert.doesNotMatch(viewSource, /Default Currency/);
  assert.doesNotMatch(viewSource, /onProfileChange\(['"]currency['"]/);
  assert.doesNotMatch(viewSource, /United States Dollar/);
  assert.doesNotMatch(viewSource, /md=\{7\}/);
  assert.doesNotMatch(viewSource, /md=\{5\}/);
  assert.doesNotMatch(viewSource, /sm=\{6\}/);
  assert.match(viewSource, /SectionCard\s+sx=\{\{\s*gap:\s*1\s*\}\}/);
  assert.doesNotMatch(viewSource, /sx=\{\{\s*mb:\s*1\s*\}\}/);

  assert.doesNotMatch(viewSource, /Authenticated Account Holder/);
  assert.doesNotMatch(viewSource, /ProfileHeroCard/);
  assert.doesNotMatch(viewSource, /Account Status/);
  assert.doesNotMatch(viewSource, /Registered Phone/);
  assert.doesNotMatch(viewSource, /label="Status"/);
  assert.doesNotMatch(viewSource, /Two-Factor Authentication \(2FA\)/);
  assert.doesNotMatch(viewSource, /Weekly Spending Digest/);
  assert.doesNotMatch(viewSource, /Unusual Activity Alerts/);

  const stylesSource = fs.readFileSync(path.join(__dirname, 'styles.js'), 'utf-8');
  assert.doesNotMatch(stylesSource, /1px solid/);
});

test('All financial views (Dashboard, Transactions, Budget, Categories) display Brazilian Real (R$) instead of USD ($)', () => {
  const dashboardHelpers = fs.readFileSync(path.join(__dirname, '../Dashboard/helpers.js'), 'utf-8');
  const dashboardKpi = fs.readFileSync(
    path.join(__dirname, '../Dashboard/components/BalanceKpiSection/index.jsx'),
    'utf-8'
  );
  assert.match(dashboardHelpers, /export const formatCurrencyBRL\s*=/);
  assert.match(dashboardHelpers, /R\$\s*\$\{formattedAbs\}/);
  assert.match(dashboardKpi, /formatCurrencyBRL\(total\)/);
  assert.match(dashboardKpi, /\+\$\{formatCurrencyBRL\(totalIncome\)\}/);
  assert.match(dashboardKpi, /-\$\{formatCurrencyBRL\(totalOutcome\)\}/);
  assert.doesNotMatch(dashboardKpi, /USD|\$\{total(Income|Outcome)?\}/);

  const transactionsView = fs.readFileSync(path.join(__dirname, '../Transactions/View.jsx'), 'utf-8');
  assert.match(transactionsView, /R\$\s*\{formatTransactionAmount\(tx\.amount\)\}/);
  assert.match(transactionsView, /label="Amount \(R\$\)"/);
  assert.doesNotMatch(transactionsView, /label="Amount \(\$\)"/);

  const budgetView = fs.readFileSync(path.join(__dirname, '../Budget/View.jsx'), 'utf-8');
  assert.match(budgetView, /R\$\s*\{totalMonetaryTarget\.toLocaleString\('pt-BR'/);
  assert.match(budgetView, /R\$\s*\$\{Number\(goal\.amount\)\.toLocaleString\('pt-BR'/);
  assert.match(budgetView, /Target Amount \(R\$\)/);
  assert.doesNotMatch(budgetView, /Target Amount \(\$\)/);

  const categoriesView = fs.readFileSync(path.join(__dirname, '../Categories/View.jsx'), 'utf-8');
  assert.match(categoriesView, /R\$\s*\$\{g\.amount\}/);
});

test('Header API and Controller integrate GET /api/public/v1/User/details to display authenticated user name and status', () => {
  const headerApiSource = fs.readFileSync(
    path.join(__dirname, '../../components/Header/api.js'),
    'utf-8'
  );
  assert.match(headerApiSource, /export const getUserDetails\s*=/);
  assert.match(headerApiSource, /\/api\/public\/v1\/User\/details/);

  const headerControllerSource = fs.readFileSync(
    path.join(__dirname, '../../components/Header/index.jsx'),
    'utf-8'
  );
  assert.match(headerControllerSource, /getUserDetails/);
  assert.match(headerControllerSource, /export const extractHeaderUserDetails\s*=/);
  assert.match(headerControllerSource, /userStatus/);

  const headerViewSource = fs.readFileSync(
    path.join(__dirname, '../../components/Header/View.jsx'),
    'utf-8'
  );
  assert.match(headerViewSource, /userStatus/);
});

test('Mock interceptor (mockData.js) supports GET /User/details and PATCH /User', () => {
  const mockSource = fs.readFileSync(
    path.join(__dirname, '../../services/mockData.js'),
    'utf-8'
  );
  assert.match(mockSource, /\/User\/details/);
  assert.match(mockSource, /email:\s*currentUser\.email/);
  assert.match(mockSource, /name:\s*currentUser\.name/);
  assert.match(mockSource, /phone:\s*currentUser\.phone\s*\?\?\s*null/);
  assert.match(mockSource, /status:\s*currentUser\.status\s*\|\|\s*['"]ACTIVE['"]/);
  assert.match(mockSource, /method\s*===\s*['"]patch['"]/);
  assert.match(mockSource, /body\.full_name/);
  assert.match(mockSource, /body\.budget_alert/);
});
