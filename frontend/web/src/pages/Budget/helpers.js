/**
 * Converts an ISO date string into the YYYY-MM-DD value expected by date inputs.
 *
 * @param {string|null|undefined} isoString - Raw expiration date or ISO timestamp.
 * @returns {string} Date formatted as YYYY-MM-DD, or empty string when absent.
 */
export const formatGoalDateForInput = (isoString) => {
  if (!isoString) return '';
  const match = String(isoString).match(/^\d{4}-\d{2}-\d{2}/);
  if (match) return match[0];
  const parsed = new Date(isoString);
  if (Number.isNaN(parsed.getTime())) return '';
  return parsed.toISOString().slice(0, 10);
};

/**
 * Checks whether a YYYY-MM-DD date string is strictly in the future relative to today (UTC).
 *
 * @param {string} dateStr - Date value in YYYY-MM-DD format.
 * @param {Date} [referenceDate=new Date()] - Reference clock date for comparison.
 * @returns {boolean} True when the date is strictly greater than today.
 */
export const isFutureGoalDate = (dateStr, referenceDate = new Date()) => {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(String(dateStr || ''))) return false;
  const parsed = new Date(`${dateStr}T00:00:00Z`);
  if (Number.isNaN(parsed.getTime()) || parsed.toISOString().slice(0, 10) !== dateStr) {
    return false;
  }
  const todayYmd = referenceDate.toISOString().slice(0, 10);
  return dateStr > todayYmd;
};

/**
 * Computes a true partial PATCH payload for PATCH /api/public/v1/User/goal,
 * containing only `id` and fields whose values changed from the original goal.
 *
 * @param {Object} originalGoal - Original goal record from GET /api/public/v1/User/goal.
 * @param {Object} editFormData - Current edit form values ({ name, description, amount, is_percent, expire_at }).
 * @returns {Object} Partial PATCH payload with `id` and changed fields only.
 */
export const buildPatchUserGoalPayload = (originalGoal, editFormData) => {
  const payload = { id: Number(originalGoal?.id) };

  const trimmedName = String(editFormData?.name ?? '').trim();
  const originalName = String(originalGoal?.name ?? '').trim();
  if (trimmedName !== originalName) {
    payload.name = trimmedName;
  }

  const trimmedDesc = String(editFormData?.description ?? '').trim();
  const originalDesc = String(originalGoal?.description ?? '').trim();
  if (trimmedDesc !== originalDesc) {
    payload.description = trimmedDesc;
  }

  const nextIsPercent = Boolean(editFormData?.is_percent);
  const originalIsPercent = Boolean(originalGoal?.is_percent);
  if (nextIsPercent !== originalIsPercent) {
    payload.is_percent = nextIsPercent;
  }

  const rawAmount = String(editFormData?.amount ?? '').trim();
  const parsedAmount = rawAmount === '' ? NaN : Number(rawAmount);
  const originalAmount = Number(originalGoal?.amount);
  if (Number.isNaN(parsedAmount) || parsedAmount !== originalAmount) {
    payload.amount = parsedAmount;
  }

  const nextDate = String(editFormData?.expire_at ?? '').trim();
  const originalDate = formatGoalDateForInput(originalGoal?.expire_at);
  if (nextDate !== originalDate) {
    payload.expire_at = /^\d{4}-\d{2}-\d{2}$/.test(nextDate)
      ? new Date(`${nextDate}T23:59:59Z`).toISOString()
      : nextDate;
  }

  return payload;
};

/**
 * Validates the partial goal update payload and form state against backend rules.
 *
 * @param {Object} originalGoal - Original goal record before edits.
 * @param {Object} editFormData - Current edit form state.
 * @param {Object} payload - Partial payload produced by buildPatchUserGoalPayload.
 * @param {Date} [referenceDate=new Date()] - Reference clock date for future-date checks.
 * @returns {string|null} Validation error message or null when valid.
 */
export const validateEditGoalForm = (
  originalGoal,
  editFormData,
  payload,
  referenceDate = new Date()
) => {
  if (Object.keys(payload).length <= 1) {
    return 'No changes detected. Update at least one field before saving.';
  }

  if ('name' in payload && (payload.name.length < 2 || payload.name.length > 99)) {
    return 'Goal name must be between 2 and 99 characters.';
  }

  if ('description' in payload && payload.description.length > 255) {
    return 'Description must be at most 255 characters.';
  }

  const effectiveIsPercent =
    'is_percent' in payload ? payload.is_percent : Boolean(originalGoal?.is_percent);
  const effectiveAmount =
    'amount' in payload ? payload.amount : Number(originalGoal?.amount);

  if ('amount' in payload || 'is_percent' in payload) {
    if (!Number.isInteger(effectiveAmount) || effectiveAmount <= 0) {
      return 'Target amount must be a positive integer.';
    }
    if (effectiveIsPercent && effectiveAmount > 100) {
      return 'Percentage target must be an integer between 1 and 100.';
    }
  }

  if ('expire_at' in payload && !isFutureGoalDate(editFormData?.expire_at, referenceDate)) {
    return 'Target completion date must be in the future.';
  }

  return null;
};

/**
 * Builds the query parameter object for DELETE /api/public/v1/User/goal.
 *
 * @param {Object} goal - Financial goal record selected for removal.
 * @returns {{ id: number }} Normalized query parameter object.
 */
export const buildDeleteUserGoalParams = (goal) => ({
  id: Number(goal?.id),
});
