/**
 * Validates whether a raw financial amount input is positive and has at most 2 decimal places.
 *
 * @param {string|number} rawValue - Raw user input value for transaction amount.
 * @returns {boolean} True when the value is a positive number with up to 2 decimal places.
 */
export const isValidAmountInput = (rawValue) => {
  const normalized = String(rawValue ?? '').trim().replace(',', '.');
  if (!/^\d+(\.\d{1,2})?$/.test(normalized)) return false;
  return Number(normalized) >= 0.01;
};

/**
 * Parses a raw financial input into a 2-decimal number while avoiding IEEE-754 floating-point drift.
 *
 * @param {string|number} rawValue - Raw amount value from form state.
 * @returns {number} Normalized financial amount with up to 2 decimal places.
 */
export const parseAmountInput = (rawValue) => {
  const normalized = String(rawValue ?? '').trim().replace(',', '.');
  const parsed = Number.parseFloat(normalized);
  if (Number.isNaN(parsed)) return 0;
  return Number(parsed.toFixed(2));
};

/**
 * Formats an ISO timestamp or date string into a YYYY-MM-DD value for date inputs.
 *
 * @param {string|null|undefined} isoString - Raw transaction pay_date value.
 * @returns {string} Date string in YYYY-MM-DD format.
 */
const formatDateForInput = (isoString) => {
  if (!isoString) return new Date().toISOString().slice(0, 10);
  const match = String(isoString).match(/^\d{4}-\d{2}-\d{2}/);
  if (match) return match[0];
  const parsed = new Date(isoString);
  if (Number.isNaN(parsed.getTime())) return new Date().toISOString().slice(0, 10);
  return parsed.toISOString().slice(0, 10);
};

/**
 * Maps a transaction row from GET /api/public/v1/Payment into the 11-field edit form structure.
 * Converts signed amounts to unsigned positive strings and resolves all metadata IDs.
 *
 * @param {Object} tx - Transaction record selected for editing.
 * @param {Object} catalogs - Loaded metadata collections ({ statuses, situations, types, schedulers, banks, cards }).
 * @returns {Object} Normalized edit form state for the transaction.
 */
export const mapTransactionToEditForm = (
  tx,
  {
    statuses = [],
    situations = [],
    types = [],
    schedulers = [],
    banks = [],
    cards = [],
  } = {}
) => {
  const statusMatch = statuses.find(
    (s) => String(s?.name || '').toLowerCase() === String(tx?.status || '').toLowerCase()
  );
  const situationMatch = situations.find(
    (s) => String(s?.name || '').toLowerCase() === String(tx?.situation || '').toLowerCase()
  );
  const typeMatch = types.find(
    (t) => String(t?.name || '').toLowerCase() === String(tx?.type || '').toLowerCase()
  );

  const txBankNickname = String(tx?.user_bank_nickname || '').trim().toLowerCase();
  const txBankName = String(tx?.bank_name || '').trim().toLowerCase();
  const bankMatch =
    banks.find(
      (b) =>
        txBankNickname &&
        txBankName &&
        String(b?.nick_name || '').trim().toLowerCase() === txBankNickname &&
        String(b?.name || '').trim().toLowerCase() === txBankName
    ) ||
    banks.find(
      (b) => txBankNickname && String(b?.nick_name || '').trim().toLowerCase() === txBankNickname
    ) ||
    banks.find(
      (b) => txBankName && String(b?.name || '').trim().toLowerCase() === txBankName
    );

  const txCardName = String(tx?.user_card_name || '').trim().toLowerCase();
  const cardMatch = txCardName
    ? cards.find(
        (c) => String(c?.user_bank_card_nickname || '').trim().toLowerCase() === txCardName
      )
    : null;

  const txCron = String(tx?.cron_tab || '').trim();
  const schedulerMatch = txCron
    ? schedulers.find((s) => String(s?.cron_tab || '').trim() === txCron)
    : null;

  const rawAmount = tx?.amount;
  const positiveAmount =
    rawAmount !== null && rawAmount !== undefined && !Number.isNaN(Number(rawAmount))
      ? Math.abs(Number(rawAmount)).toFixed(2)
      : '';

  return {
    name: tx?.name || '',
    description: tx?.description || '',
    amount: positiveAmount,
    pay_date: formatDateForInput(tx?.pay_date),
    category_name: tx?.category || '',
    transaction_status: statusMatch?.id ?? statuses[0]?.id ?? '',
    transaction_situation: situationMatch?.id ?? situations[0]?.id ?? '',
    transaction_type: typeMatch?.id ?? types[0]?.id ?? '',
    bank: bankMatch?.resolvedBankId ?? banks[0]?.resolvedBankId ?? '',
    card: cardMatch ? Number(cardMatch.user_bank_card_id) : 0,
    scheduler: schedulerMatch ? Number(schedulerMatch.id) : 0,
  };
};

/**
 * Computes a true partial PATCH payload for PATCH /api/public/v1/Payment across all 11 editable fields.
 * Includes `card: 0` when clearing an existing card and `scheduler: 0` when clearing recurrence.
 *
 * @param {Object} initialForm - Baseline edit form captured when the modal opened.
 * @param {Object} editFormData - Current edit form values submitted by the user.
 * @param {string|number} txId - Identifier of the payment transaction being updated.
 * @returns {Object} Partial PATCH payload containing `id` and only changed fields.
 */
export const buildPatchTransactionPayload = (initialForm, editFormData, txId) => {
  const payload = { id: txId };

  const nextName = String(editFormData?.name ?? '').trim();
  const prevName = String(initialForm?.name ?? '').trim();
  if (nextName !== prevName) {
    payload.name = nextName;
  }

  const nextDesc = String(editFormData?.description ?? '').trim();
  const prevDesc = String(initialForm?.description ?? '').trim();
  if (nextDesc !== prevDesc) {
    payload.description = nextDesc;
  }

  const rawNextAmount = String(editFormData?.amount ?? '').trim().replace(',', '.');
  const rawPrevAmount = String(initialForm?.amount ?? '').trim().replace(',', '.');
  const parsedNextAmount = parseAmountInput(rawNextAmount);
  const parsedPrevAmount = parseAmountInput(rawPrevAmount);
  if (
    rawNextAmount !== rawPrevAmount &&
    (!isValidAmountInput(rawNextAmount) || parsedNextAmount !== parsedPrevAmount)
  ) {
    payload.amount = parsedNextAmount;
  }

  const nextDate = String(editFormData?.pay_date ?? '').trim();
  const prevDate = String(initialForm?.pay_date ?? '').trim();
  if (nextDate !== prevDate) {
    payload.pay_date = /^\d{4}-\d{2}-\d{2}$/.test(nextDate)
      ? new Date(`${nextDate}T12:00:00Z`).toISOString()
      : nextDate;
  }

  const nextCategory = String(editFormData?.category_name ?? '').trim();
  const prevCategory = String(initialForm?.category_name ?? '').trim();
  if (nextCategory !== prevCategory) {
    payload.category_name = nextCategory;
  }

  const nextStatus = Number(editFormData?.transaction_status);
  const prevStatus = Number(initialForm?.transaction_status);
  if (nextStatus !== prevStatus) {
    payload.transaction_status = nextStatus;
  }

  const nextSituation = Number(editFormData?.transaction_situation);
  const prevSituation = Number(initialForm?.transaction_situation);
  if (nextSituation !== prevSituation) {
    payload.transaction_situation = nextSituation;
  }

  const nextType = Number(editFormData?.transaction_type);
  const prevType = Number(initialForm?.transaction_type);
  if (nextType !== prevType) {
    payload.transaction_type = nextType;
  }

  const nextBank = Number(editFormData?.bank);
  const prevBank = Number(initialForm?.bank);
  if (nextBank !== prevBank) {
    payload.bank = nextBank;
  }

  const nextCard = Number(editFormData?.card || 0);
  const prevCard = Number(initialForm?.card || 0);
  if (nextCard !== prevCard) {
    payload.card = nextCard;
  }

  const nextScheduler = Number(editFormData?.scheduler || 0);
  const prevScheduler = Number(initialForm?.scheduler || 0);
  if (nextScheduler !== prevScheduler) {
    payload.scheduler = nextScheduler;
  }

  return payload;
};

/**
 * Validates the partial payment transaction edit payload and raw form inputs.
 *
 * @param {Object} editFormData - Current edit form values.
 * @param {Object} payload - Partial PATCH payload built by buildPatchTransactionPayload.
 * @returns {string|null} Validation error message or null when valid.
 */
export const validateEditTransactionForm = (editFormData, payload) => {
  if (Object.keys(payload).length <= 1) {
    return 'No changes detected. Update at least one field before saving.';
  }

  if ('name' in payload && (payload.name.length < 1 || payload.name.length > 150)) {
    return 'Transaction title must be between 1 and 150 characters.';
  }

  if ('description' in payload && payload.description.length > 255) {
    return 'Description must be at most 255 characters.';
  }

  if ('amount' in payload && !isValidAmountInput(editFormData?.amount)) {
    return 'Please enter a valid positive amount with up to 2 decimal places.';
  }

  if ('pay_date' in payload && !/^\d{4}-\d{2}-\d{2}$/.test(String(editFormData?.pay_date || ''))) {
    return 'Please select a valid payment date.';
  }

  return null;
};

/**
 * Checks whether a payment transaction is already cancelled (status 'Cancelado').
 * Used to highlight cancelled transactions in the history list and prevent duplicate cancellation attempts.
 *
 * @param {Object} tx - Payment transaction record from GET /api/public/v1/Payment.
 * @returns {boolean} True when the transaction status is 'Cancelado' (or English cancelled aliases).
 */
export const isTransactionCancelled = (tx) => {
  const normalized = String(tx?.status ?? '').trim().toLowerCase();
  return normalized === 'cancelado' || normalized === 'cancelled' || normalized === 'canceled';
};

/**
 * Builds the query parameter object for DELETE /api/public/v1/Payment.
 *
 * @param {Object} tx - Payment transaction record selected for cancellation.
 * @returns {{ id: string }} Normalized query parameter object containing the transaction UUID.
 */
export const buildDeleteTransactionParams = (tx) => ({
  id: String(tx?.id ?? '').trim(),
});
