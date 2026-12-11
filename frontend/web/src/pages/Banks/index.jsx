/* eslint-disable react-refresh/only-export-components */
import React, { useState, useEffect, useCallback } from 'react';
import BanksView from './View';
import {
  getCatalogBanks,
  getUserBanks,
  createUserBank,
  updateUserBank,
  deleteUserBank,
} from './api';
import {
  resolveUserBankId,
  validateBankNickname,
  buildPutUserBankPayload,
  resolveDeleteBankName,
  buildDeleteUserBankParams,
} from './helpers';

export {
  resolveUserBankId,
  validateBankNickname,
  buildPutUserBankPayload,
  resolveDeleteBankName,
  buildDeleteUserBankParams,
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
 * Banks Page Controller
 * Manages the user's linked bank accounts, institution catalog, and bank nickname updates.
 *
 * @returns {JSX.Element} The rendered Banks page controller.
 */
const Banks = () => {
  const [userBanks, setUserBanks] = useState([]);
  const [catalogBanks, setCatalogBanks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const [modalOpen, setModalOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [feedback, setFeedback] = useState(null);
  const [formData, setFormData] = useState({
    selectedBankId: '',
    nickname: '',
  });

  const [editModalOpen, setEditModalOpen] = useState(false);
  const [editingBank, setEditingBank] = useState(null);
  const [editFormData, setEditFormData] = useState({ nickname: '' });
  const [editSubmitting, setEditSubmitting] = useState(false);
  const [editFeedback, setEditFeedback] = useState(null);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [deletingBank, setDeletingBank] = useState(null);
  const [deleteSubmitting, setDeleteSubmitting] = useState(false);
  const [deleteFeedback, setDeleteFeedback] = useState(null);
  const [notification, setNotification] = useState({
    open: false,
    severity: 'success',
    message: '',
  });

  const fetchAll = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [userRes, catalogRes] = await Promise.all([
        getUserBanks(),
        getCatalogBanks({ page: 1, page_size: 30 }),
      ]);
      const linked = extractList(userRes);
      const catalog = extractList(catalogRes);
      setUserBanks(linked);
      setCatalogBanks(catalog);
      if (catalog.length > 0) {
        setFormData((prev) => ({
          ...prev,
          selectedBankId: prev.selectedBankId || catalog[0].bank_id,
        }));
      }
    } catch (err) {
      console.error(err);
      setError('Unable to load bank accounts and institution catalog.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchAll();
  }, [fetchAll]);

  const handleOpenModal = useCallback(
    (preselectedBankId = null) => {
      setFeedback(null);
      setFormData({
        selectedBankId: preselectedBankId || catalogBanks[0]?.bank_id || '',
        nickname: '',
      });
      setModalOpen(true);
    },
    [catalogBanks]
  );

  const handleCloseModal = useCallback(() => {
    setModalOpen(false);
  }, []);

  const handleFormChange = useCallback((field, value) => {
    setFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const chosenBank = catalogBanks.find(
      (b) => Number(b.bank_id) === Number(formData.selectedBankId)
    );
    if (!chosenBank) {
      setFeedback({ type: 'error', message: 'Please select a valid banking institution.' });
      return;
    }

    try {
      setSubmitting(true);
      setFeedback(null);
      await createUserBank({
        bank_name: chosenBank.name,
        bank_type: Number(chosenBank.bank_type),
        nickname: formData.nickname.trim() || `${chosenBank.name} Account`,
      });
      setModalOpen(false);
      await fetchAll();
    } catch (err) {
      const apiMsg = err.response?.data?.messages?.[0] || 'Failed to link bank account.';
      setFeedback({ type: 'error', message: apiMsg });
    } finally {
      setSubmitting(false);
    }
  };

  const handleOpenEditModal = useCallback((bank) => {
    setEditingBank(bank);
    setEditFormData({ nickname: bank.nick_name || bank.name || '' });
    setEditFeedback(null);
    setEditModalOpen(true);
  }, []);

  const handleCloseEditModal = useCallback(() => {
    setEditModalOpen(false);
    setEditingBank(null);
    setEditFeedback(null);
  }, []);

  const handleEditFormChange = useCallback((field, value) => {
    setEditFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleCloseNotification = useCallback(() => {
    setNotification((prev) => ({ ...prev, open: false }));
  }, []);

  const handleOpenDeleteModal = useCallback((bank) => {
    setDeletingBank(bank);
    setDeleteFeedback(null);
    setDeleteModalOpen(true);
  }, []);

  const handleCloseDeleteModal = useCallback(() => {
    if (deleteSubmitting) return;
    setDeleteModalOpen(false);
    setDeletingBank(null);
    setDeleteFeedback(null);
  }, [deleteSubmitting]);

  const handleConfirmDelete = async () => {
    const bankName = resolveDeleteBankName(deletingBank);
    if (!bankName) {
      setDeleteFeedback({
        type: 'error',
        message: 'Unable to resolve the nickname for this bank account.',
      });
      return;
    }

    try {
      setDeleteSubmitting(true);
      setDeleteFeedback(null);
      const response = await deleteUserBank(bankName);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const apiMsg = response?.data?.messages?.[0] || 'Failed to remove bank account.';
        setDeleteFeedback({ type: 'error', message: apiMsg });
        return;
      }
      const successMsg = extractSuccessMessage(
        response,
        'User bank account removed successfully.'
      );
      setDeleteModalOpen(false);
      setDeletingBank(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchAll();
    } catch (err) {
      const apiMsg = err.response?.data?.messages?.[0] || 'Failed to remove bank account.';
      setDeleteFeedback({ type: 'error', message: apiMsg });
    } finally {
      setDeleteSubmitting(false);
    }
  };

  const handleEditSubmit = async () => {
    const nicknameError = validateBankNickname(editFormData.nickname);
    if (nicknameError) {
      setEditFeedback({ type: 'error', message: nicknameError });
      return;
    }

    const payload = buildPutUserBankPayload(editingBank, editFormData, catalogBanks);
    if (!payload.bank_id) {
      setEditFeedback({
        type: 'error',
        message: 'Unable to resolve the institution identifier for this bank account.',
      });
      return;
    }

    try {
      setEditSubmitting(true);
      setEditFeedback(null);
      const response = await updateUserBank(payload);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const apiMsg = response?.data?.messages?.[0] || 'Failed to update bank account.';
        setEditFeedback({ type: 'error', message: apiMsg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'Bank account updated successfully.');
      setEditModalOpen(false);
      setEditingBank(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchAll();
    } catch (err) {
      const apiMsg = err.response?.data?.messages?.[0] || 'Failed to update bank account.';
      setEditFeedback({ type: 'error', message: apiMsg });
    } finally {
      setEditSubmitting(false);
    }
  };

  return (
    <BanksView
      userBanks={userBanks}
      catalogBanks={catalogBanks}
      loading={loading}
      error={error}
      modalOpen={modalOpen}
      submitting={submitting}
      feedback={feedback}
      formData={formData}
      onOpenModal={handleOpenModal}
      onCloseModal={handleCloseModal}
      onFormChange={handleFormChange}
      onSubmit={handleSubmit}
      editModalOpen={editModalOpen}
      editingBank={editingBank}
      editFormData={editFormData}
      editSubmitting={editSubmitting}
      editFeedback={editFeedback}
      onOpenEditModal={handleOpenEditModal}
      onCloseEditModal={handleCloseEditModal}
      onEditFormChange={handleEditFormChange}
      onEditSubmit={handleEditSubmit}
      deleteModalOpen={deleteModalOpen}
      deletingBank={deletingBank}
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

export default Banks;
