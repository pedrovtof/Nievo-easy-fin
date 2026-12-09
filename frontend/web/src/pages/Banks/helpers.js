/**
 * Resolves the catalog bank_id for a linked user bank account.
 * Prefers an explicit positive bank_id on the record and falls back to matching the
 * institution name against the loaded bank catalog.
 *
 * @param {Object} userBank - Linked bank record from GET /api/public/v1/User/banks.
 * @param {Array<Object>} [catalogBanks=[]] - Supported institutions from GET /api/public/v1/Bank.
 * @returns {number|null} Resolved positive bank_id, or null when no match exists.
 */
export const resolveUserBankId = (userBank, catalogBanks = []) => {
  const directId = Number(userBank?.bank_id);
  if (Number.isInteger(directId) && directId > 0) {
    return directId;
  }

  const targetName = String(userBank?.name || '').trim().toLowerCase();
  if (!targetName) return null;

  const matched = catalogBanks.find(
    (item) => String(item?.name || '').trim().toLowerCase() === targetName
  );
  const catalogId = Number(matched?.bank_id);
  return Number.isInteger(catalogId) && catalogId > 0 ? catalogId : null;
};

/**
 * Validates the editable bank account nickname (1 to 150 characters after trimming).
 *
 * @param {string} nickname - Raw nickname entered by the user.
 * @returns {string|null} Validation error message or null when valid.
 */
export const validateBankNickname = (nickname) => {
  const trimmed = String(nickname ?? '').trim();
  if (trimmed.length < 1 || trimmed.length > 150) {
    return 'Account nickname must be between 1 and 150 characters.';
  }
  return null;
};

/**
 * Builds the PUT /api/public/v1/User/banks request payload from the selected bank and form data.
 *
 * @param {Object} editingBank - Currently selected linked bank record.
 * @param {Object} editFormData - Form state containing `{ nickname }`.
 * @param {Array<Object>} [catalogBanks=[]] - Public bank catalog for bank_id resolution.
 * @returns {{ bank_id: number|null, nickname: string }} Normalized PUT payload.
 */
export const buildPutUserBankPayload = (editingBank, editFormData, catalogBanks = []) => ({
  bank_id: resolveUserBankId(editingBank, catalogBanks),
  nickname: String(editFormData?.nickname ?? '').trim(),
});

/**
 * Resolves the bank_name query parameter expected by DELETE /api/public/v1/User/banks.
 * Prefers `bank.nick_name` because the backend looks up accounts by user_bank.nick_name,
 * falling back safely to `bank.name` when no nickname is present.
 *
 * @param {Object} userBank - Linked bank account record selected for removal.
 * @returns {string} Trimmed bank nickname (or institution name fallback).
 */
export const resolveDeleteBankName = (userBank) => {
  const nickname = String(userBank?.nick_name ?? '').trim();
  if (nickname) return nickname;
  return String(userBank?.name ?? '').trim();
};

/**
 * Builds the query parameter object for DELETE /api/public/v1/User/banks.
 *
 * @param {Object} userBank - Linked bank account record selected for removal.
 * @returns {{ bank_name: string }} Normalized query parameter object.
 */
export const buildDeleteUserBankParams = (userBank) => ({
  bank_name: resolveDeleteBankName(userBank),
});
