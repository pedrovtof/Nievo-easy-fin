/* eslint-disable react-refresh/only-export-components */
import React, { useState, useEffect, useCallback } from 'react';
import TransactionsView from './View';
import {
  getPaymentTransactions,
  createPaymentTransaction,
  updatePaymentTransaction,
  deletePaymentTransaction,
  getTransactionStatuses,
  getTransactionSituations,
  getTransactionTypes,
  getPaymentSchedulers,
  getUserCategories,
  getUserBanks,
  getCatalogBanks,
  getUserCards,
} from './api';
import {
  isValidAmountInput,
  parseAmountInput,
  mapTransactionToEditForm,
  buildPatchTransactionPayload,
  validateEditTransactionForm,
  isTransactionCancelled,
  buildDeleteTransactionParams,
} from './helpers';

export {
  mapTransactionToEditForm,
  buildPatchTransactionPayload,
  validateEditTransactionForm,
  isTransactionCancelled,
  buildDeleteTransactionParams,
};

/**
 * Extract array items safely from standard or paginated Core API responses.
 *
 * @param {Object} response - Raw Axios response object.
 * @returns {Array} Extracted list of items.
 */
const extractList = (response) => {
  const payload = response?.data?.data ?? response?.data ?? [];
  if (Array.isArray(payload)) return payload;
  if (Array.isArray(payload.items)) return payload.items;
  return [];
};

/**
 * Extracts a human-readable success message from Core API update responses.
 *
 * @param {Object} response - Axios response returned by the API.
 * @param {string} fallback - Default message when the payload has no text.
 * @returns {string} Confirmation message to display in NotificationPopup.
 */
const extractSuccessMessage = (response, fallback) => {
  const payload = response?.data?.data;
  if (payload && typeof payload.message === 'string' && payload.message.trim()) {
    return payload.message.trim();
  }
  if (typeof payload === 'string' && payload.trim()) {
    return payload.trim();
  }
  return fallback;
};

/**
 * Validates whether a raw financial amount input is positive and has at most 2 decimal places.
 *
 * @param {string|number} rawValue - Raw user input value for transaction amount.
 * @returns {boolean} True when the value is a positive number with up to 2 decimal places.
 */
export const isValidTransactionAmountInput = (rawValue) => isValidAmountInput(rawValue);

/**
 * Parses a raw financial input into a 2-decimal number while avoiding IEEE-754 floating-point drift.
 *
 * @param {string|number} rawValue - Raw amount value from form state.
 * @returns {number} Normalized financial amount with up to 2 decimal places.
 */
export const parseTransactionAmount = (rawValue) => {
  const parsed = parseAmountInput(rawValue);
  return Number(parsed.toFixed(2));
};

/**
 * Transactions Page Controller
 * Fetches and manages the user's payment transaction history, creation modal,
 * and partial transaction updates via PATCH /api/public/v1/Payment.
 *
 * @returns {JSX.Element} The rendered Transactions page controller.
 */
const Transactions = () => {
  const [transactions, setTransactions] = useState([]);
  const [statuses, setStatuses] = useState([]);
  const [situations, setSituations] = useState([]);
  const [types, setTypes] = useState([]);
  const [schedulers, setSchedulers] = useState([]);
  const [categories, setCategories] = useState([]);
  const [banks, setBanks] = useState([]);
  const [cards, setCards] = useState([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const [filters, setFilters] = useState({
    transaction_status_id: '',
    transaction_situation_id: '',
    transaction_type_id: '',
    category: '',
    user_bank_card: '',
  });

  const [modalOpen, setModalOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [feedback, setFeedback] = useState(null);
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    amount: '',
    pay_date: new Date().toISOString().slice(0, 10),
    category_name: '',
    transaction_status: '',
    transaction_situation: '',
    transaction_type: '',
    bank: '',
    card: 0,
    scheduler: 0,
  });

  const [editModalOpen, setEditModalOpen] = useState(false);
  const [editingTransaction, setEditingTransaction] = useState(null);
  const [initialEditForm, setInitialEditForm] = useState(null);
  const [editFormData, setEditFormData] = useState({
    name: '',
    description: '',
    amount: '',
    pay_date: new Date().toISOString().slice(0, 10),
    category_name: '',
    transaction_status: '',
    transaction_situation: '',
    transaction_type: '',
    bank: '',
    card: 0,
    scheduler: 0,
  });
  const [editSubmitting, setEditSubmitting] = useState(false);
  const [editFeedback, setEditFeedback] = useState(null);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [deletingTransaction, setDeletingTransaction] = useState(null);
  const [deleteSubmitting, setDeleteSubmitting] = useState(false);
  const [deleteFeedback, setDeleteFeedback] = useState(null);
  const [notification, setNotification] = useState({
    open: false,
    severity: 'success',
    message: '',
  });

  const fetchMetadata = useCallback(async () => {
    try {
      const [statusRes, situationRes, typeRes, schedRes, catRes, userBankRes, catalogBankRes, cardRes] =
        await Promise.all([
          getTransactionStatuses({ page: 1, page_size: 20 }),
          getTransactionSituations({ page: 1, page_size: 20 }),
          getTransactionTypes({ page: 1, page_size: 20 }),
          getPaymentSchedulers({ page: 1, page_size: 20 }),
          getUserCategories({ page: 1, page_size: 30, active: true }),
          getUserBanks(),
          getCatalogBanks({ page: 1, page_size: 30 }),
          getUserCards({ page: 1, page_size: 30, active: true }),
        ]);

      const statusList = extractList(statusRes);
      const situationList = extractList(situationRes);
      const typeList = extractList(typeRes);
      const schedList = extractList(schedRes);
      const catList = extractList(catRes);
      const userBankList = extractList(userBankRes);
      const catalogBankList = extractList(catalogBankRes);
      const cardList = extractList(cardRes);

      const enrichedBanks = userBankList.map((ub, idx) => {
        const matched = catalogBankList.find(
          (cb) => cb.name?.toLowerCase() === ub.name?.toLowerCase()
        );
        return {
          ...ub,
          resolvedBankId: ub.bank_id || matched?.bank_id || idx + 1,
        };
      });

      const availableBanks =
        enrichedBanks.length > 0
          ? enrichedBanks
          : catalogBankList.map((cb) => ({
              name: cb.name,
              nick_name: cb.name,
              resolvedBankId: cb.bank_id,
            }));

      setStatuses(statusList);
      setSituations(situationList);
      setTypes(typeList);
      setSchedulers(schedList);
      setCategories(catList);
      setBanks(availableBanks);
      setCards(cardList);

      setFormData((prev) => ({
        ...prev,
        category_name: prev.category_name || catList[0]?.name || '',
        transaction_status: prev.transaction_status || statusList[0]?.id || 1,
        transaction_situation: prev.transaction_situation || situationList[0]?.id || 1,
        transaction_type: prev.transaction_type || typeList[0]?.id || 1,
        bank: prev.bank || availableBanks[0]?.resolvedBankId || 1,
      }));
    } catch (err) {
      console.error(err);
    }
  }, []);

  const fetchTransactions = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const query = { page: 1, page_size: 20 };
      if (filters.transaction_status_id) query.transaction_status_id = Number(filters.transaction_status_id);
      if (filters.transaction_situation_id) query.transaction_situation_id = Number(filters.transaction_situation_id);
      if (filters.transaction_type_id) query.transaction_type_id = Number(filters.transaction_type_id);
      if (filters.category) query.category = Number(filters.category);
      if (filters.user_bank_card) query.user_bank_card = Number(filters.user_bank_card);

      const res = await getPaymentTransactions(query);
      setTransactions(extractList(res));
    } catch (err) {
      console.error(err);
      setError('Failed to load payment transactions.');
    } finally {
      setLoading(false);
    }
  }, [filters]);

  useEffect(() => {
    fetchMetadata();
  }, [fetchMetadata]);

  useEffect(() => {
    fetchTransactions();
  }, [fetchTransactions]);

  const handleFilterChange = useCallback((field, value) => {
    setFilters((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleResetFilters = useCallback(() => {
    setFilters({
      transaction_status_id: '',
      transaction_situation_id: '',
      transaction_type_id: '',
      category: '',
      user_bank_card: '',
    });
  }, []);

  const handleOpenModal = useCallback(() => {
    setFeedback(null);
    setFormData({
      name: '',
      description: '',
      amount: '',
      pay_date: new Date().toISOString().slice(0, 10),
      category_name: categories[0]?.name || '',
      transaction_status: statuses[0]?.id || 1,
      transaction_situation: situations[0]?.id || 1,
      transaction_type: types[0]?.id || 1,
      bank: banks[0]?.resolvedBankId || 1,
      card: 0,
      scheduler: 0,
    });
    setModalOpen(true);
  }, [categories, statuses, situations, types, banks]);

  const handleCloseModal = useCallback(() => setModalOpen(false), []);

  const handleFormChange = useCallback((field, value) => {
    setFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!isValidTransactionAmountInput(formData.amount)) {
      setFeedback({
        type: 'error',
        message: 'Please enter a valid positive amount with up to 2 decimal places.',
      });
      return;
    }

    try {
      setSubmitting(true);
      setFeedback(null);
      const isoDate = new Date(`${formData.pay_date}T12:00:00Z`).toISOString();
      await createPaymentTransaction({
        name: formData.name.trim(),
        description: formData.description.trim(),
        amount: parseTransactionAmount(formData.amount),
        pay_date: isoDate,
        category_name: formData.category_name,
        transaction_status: Number(formData.transaction_status),
        transaction_situation: Number(formData.transaction_situation),
        transaction_type: Number(formData.transaction_type),
        bank: Number(formData.bank),
        card: Number(formData.card) || 0,
        scheduler: Number(formData.scheduler) || 0,
      });
      setModalOpen(false);
      await fetchTransactions();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to record payment transaction.';
      setFeedback({ type: 'error', message: msg });
    } finally {
      setSubmitting(false);
    }
  };

  const handleOpenEditModal = useCallback(
    (tx) => {
      const mapped = mapTransactionToEditForm(tx, {
        statuses,
        situations,
        types,
        schedulers,
        banks,
        cards,
      });
      setEditingTransaction(tx);
      setInitialEditForm(mapped);
      setEditFormData(mapped);
      setEditFeedback(null);
      setEditModalOpen(true);
    },
    [statuses, situations, types, schedulers, banks, cards]
  );

  const handleCloseEditModal = useCallback(() => {
    setEditModalOpen(false);
    setEditingTransaction(null);
    setInitialEditForm(null);
    setEditFeedback(null);
  }, []);

  const handleEditFormChange = useCallback((field, value) => {
    setEditFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleCloseNotification = useCallback(() => {
    setNotification((prev) => ({ ...prev, open: false }));
  }, []);

  const handleOpenDeleteModal = useCallback((tx) => {
    if (isTransactionCancelled(tx)) return;
    setDeletingTransaction(tx);
    setDeleteFeedback(null);
    setDeleteModalOpen(true);
  }, []);

  const handleCloseDeleteModal = useCallback(() => {
    if (deleteSubmitting) return;
    setDeleteModalOpen(false);
    setDeletingTransaction(null);
    setDeleteFeedback(null);
  }, [deleteSubmitting]);

  const handleConfirmDelete = async () => {
    if (isTransactionCancelled(deletingTransaction)) {
      setDeleteFeedback({
        type: 'error',
        message: 'This payment transaction is already cancelled.',
      });
      return;
    }

    const { id } = buildDeleteTransactionParams(deletingTransaction);
    if (!id) {
      setDeleteFeedback({
        type: 'error',
        message: 'Unable to resolve the identifier for this payment transaction.',
      });
      return;
    }

    try {
      setDeleteSubmitting(true);
      setDeleteFeedback(null);
      const response = await deletePaymentTransaction(id);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to cancel payment transaction.';
        setDeleteFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(
        response,
        'Payment transaction cancelled successfully.'
      );
      setDeleteModalOpen(false);
      setDeletingTransaction(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchTransactions();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to cancel payment transaction.';
      setDeleteFeedback({ type: 'error', message: msg });
    } finally {
      setDeleteSubmitting(false);
    }
  };

  const handleEditSubmit = async () => {
    const payload = buildPatchTransactionPayload(
      initialEditForm,
      editFormData,
      editingTransaction?.id
    );
    const validationError = validateEditTransactionForm(editFormData, payload);
    if (validationError) {
      setEditFeedback({ type: 'error', message: validationError });
      return;
    }

    try {
      setEditSubmitting(true);
      setEditFeedback(null);
      const response = await updatePaymentTransaction(payload);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to update payment transaction.';
        setEditFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'Transaction updated successfully.');
      setEditModalOpen(false);
      setEditingTransaction(null);
      setInitialEditForm(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchTransactions();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to update payment transaction.';
      setEditFeedback({ type: 'error', message: msg });
    } finally {
      setEditSubmitting(false);
    }
  };

  return (
    <TransactionsView
      transactions={transactions}
      statuses={statuses}
      situations={situations}
      types={types}
      schedulers={schedulers}
      categories={categories}
      banks={banks}
      cards={cards}
      filters={filters}
      loading={loading}
      error={error}
      modalOpen={modalOpen}
      submitting={submitting}
      feedback={feedback}
      formData={formData}
      onFilterChange={handleFilterChange}
      onResetFilters={handleResetFilters}
      onOpenModal={handleOpenModal}
      onCloseModal={handleCloseModal}
      onFormChange={handleFormChange}
      onSubmit={handleSubmit}
      editModalOpen={editModalOpen}
      editFormData={editFormData}
      editSubmitting={editSubmitting}
      editFeedback={editFeedback}
      onOpenEditModal={handleOpenEditModal}
      onCloseEditModal={handleCloseEditModal}
      onEditFormChange={handleEditFormChange}
      onEditSubmit={handleEditSubmit}
      deleteModalOpen={deleteModalOpen}
      deletingTransaction={deletingTransaction}
      deleteSubmitting={deleteSubmitting}
      deleteFeedback={deleteFeedback}
      onOpenDeleteModal={handleOpenDeleteModal}
      onCloseDeleteModal={handleCloseDeleteModal}
      onConfirmDelete={handleConfirmDelete}
      notification={notification}
      onCloseNotification={handleCloseNotification}
    />
  );
};

export default Transactions;
