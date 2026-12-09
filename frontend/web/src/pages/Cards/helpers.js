/**
 * Converts an ISO date string into the YYYY-MM-DD value expected by native date inputs.
 *
 * @param {string|null|undefined} isoString - Raw date or ISO timestamp.
 * @returns {string} Date string in YYYY-MM-DD format, or empty string when absent.
 */
export const formatCardDateForInput = (isoString) => {
  if (!isoString) return '';
  const match = String(isoString).match(/^\d{4}-\d{2}-\d{2}/);
  if (match) return match[0];
  const parsed = new Date(isoString);
  if (Number.isNaN(parsed.getTime())) return '';
  return parsed.toISOString().slice(0, 10);
};

/**
 * Checks whether a YYYY-MM-DD date string represents a strictly future date relative to today (UTC).
 *
 * @param {string} dateStr - Date input value in YYYY-MM-DD format.
 * @param {Date} [referenceDate=new Date()] - Reference clock date for comparison.
 * @returns {boolean} True when the date is strictly greater than today.
 */
export const isFutureCardDate = (dateStr, referenceDate = new Date()) => {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(String(dateStr || ''))) return false;
  const parsed = new Date(`${dateStr}T00:00:00Z`);
  if (Number.isNaN(parsed.getTime()) || parsed.toISOString().slice(0, 10) !== dateStr) {
    return false;
  }
  const todayYmd = referenceDate.toISOString().slice(0, 10);
  return dateStr > todayYmd;
};

/**
 * Validates card edit form fields before calling PUT /api/public/v1/User/bank-card.
 *
 * @param {Object} editFormData - Form state ({ nickname, expire_at }).
 * @param {Date} [referenceDate=new Date()] - Reference clock date for future-date validation.
 * @returns {string|null} Validation error message or null when valid.
 */
export const validateEditCardForm = (editFormData, referenceDate = new Date()) => {
  const trimmedNickname = String(editFormData?.nickname ?? '').trim();
  if (trimmedNickname.length < 1 || trimmedNickname.length > 150) {
    return 'Card nickname must be between 1 and 150 characters.';
  }
  if (!isFutureCardDate(editFormData?.expire_at, referenceDate)) {
    return 'Expiration date must be a valid future date.';
  }
  return null;
};

/**
 * Builds the PUT /api/public/v1/User/bank-card request payload.
 *
 * @param {Object} editingCard - Selected wallet card record.
 * @param {Object} editFormData - Form state ({ nickname, expire_at }).
 * @returns {{ id: number, nickname: string, expire_at: string }} Normalized PUT payload.
 */
export const buildPutUserCardPayload = (editingCard, editFormData) => ({
  id: Number(editingCard?.user_bank_card_id),
  nickname: String(editFormData?.nickname ?? '').trim(),
  expire_at: new Date(`${editFormData.expire_at}T23:59:59Z`).toISOString(),
});

/**
 * Checks whether a user bank card is active and eligible for removal.
 *
 * @param {Object} card - Wallet card record returned by GET /api/public/v1/User/bank-card.
 * @returns {boolean} True when the card is active and has a positive user_bank_card_id.
 */
export const canDeleteUserCard = (card) => {
  const cardId = Number(card?.user_bank_card_id);
  return Boolean(card && card.active !== false && Number.isInteger(cardId) && cardId > 0);
};

/**
 * Builds the query parameter object for DELETE /api/public/v1/User/bank-card.
 *
 * @param {Object} card - Selected wallet card record.
 * @returns {{ user_bank_card_id: number }} Normalized query parameter object.
 */
export const buildDeleteUserCardParams = (card) => ({
  user_bank_card_id: Number(card?.user_bank_card_id),
});
