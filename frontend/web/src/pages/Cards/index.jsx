/* eslint-disable react-refresh/only-export-components */
import React, { useState, useEffect, useCallback } from 'react';
import CardsView from './View';
import {
  getUserCards,
  createUserCard,
  updateUserCard,
  deleteUserCard,
  getCatalogBankCards,
  getCatalogBanks,
  getCardTypes,
  getCardFlags,
} from './api';
import {
  formatCardDateForInput,
  isFutureCardDate,
  validateEditCardForm,
  buildPutUserCardPayload,
  canDeleteUserCard,
  buildDeleteUserCardParams,
} from './helpers';

export {
  formatCardDateForInput,
  isFutureCardDate,
  validateEditCardForm,
  buildPutUserCardPayload,
  canDeleteUserCard,
  buildDeleteUserCardParams,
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
 * Cards Page Controller
 * Orchestrates user wallet cards, card catalog products, card metadata, and wallet card updates.
 *
 * @returns {JSX.Element} The rendered Cards page controller.
 */
const Cards = () => {
  const [userCards, setUserCards] = useState([]);
  const [catalogCards, setCatalogCards] = useState([]);
  const [banks, setBanks] = useState([]);
  const [cardTypes, setCardTypes] = useState([]);
  const [cardFlags, setCardFlags] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const [filters, setFilters] = useState({
    bank_id: '',
    flag: '',
    active: true,
  });

  const [modalOpen, setModalOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [feedback, setFeedback] = useState(null);
  const [formData, setFormData] = useState({
    bank_id: '',
    card_id: '',
    nickname: '',
    expire_at: '2029-12-31',
  });

  const [editModalOpen, setEditModalOpen] = useState(false);
  const [editingCard, setEditingCard] = useState(null);
  const [editFormData, setEditFormData] = useState({
    nickname: '',
    expire_at: '',
  });
  const [editSubmitting, setEditSubmitting] = useState(false);
  const [editFeedback, setEditFeedback] = useState(null);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [deletingCard, setDeletingCard] = useState(null);
  const [deleteSubmitting, setDeleteSubmitting] = useState(false);
  const [deleteFeedback, setDeleteFeedback] = useState(null);
  const [notification, setNotification] = useState({
    open: false,
    severity: 'success',
    message: '',
  });

  const fetchMetadataAndCatalog = useCallback(async () => {
    try {
      const [banksRes, catalogRes, typesRes, flagsRes] = await Promise.all([
        getCatalogBanks({ page: 1, page_size: 30 }),
        getCatalogBankCards({ page: 1, page_size: 30 }),
        getCardTypes({ page: 1, page_size: 20 }),
        getCardFlags({ page: 1, page_size: 20 }),
      ]);
      const bankList = extractList(banksRes);
      const cardList = extractList(catalogRes);
      setBanks(bankList);
      setCatalogCards(cardList);
      setCardTypes(extractList(typesRes));
      setCardFlags(extractList(flagsRes));

      if (bankList.length > 0 || cardList.length > 0) {
        setFormData((prev) => ({
          ...prev,
          bank_id: prev.bank_id || bankList[0]?.bank_id || '',
          card_id: prev.card_id || cardList[0]?.id || '',
        }));
      }
    } catch (err) {
      console.error(err);
    }
  }, []);

  const fetchWalletCards = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const query = {
        page: 1,
        page_size: 20,
        active: filters.active,
      };
      if (filters.bank_id) query.bank_id = Number(filters.bank_id);
      if (filters.flag) query.flag = filters.flag;

      const res = await getUserCards(query);
      setUserCards(extractList(res));
    } catch (err) {
      console.error(err);
      setError('Failed to load wallet cards.');
    } finally {
      setLoading(false);
    }
  }, [filters]);

  useEffect(() => {
    fetchMetadataAndCatalog();
  }, [fetchMetadataAndCatalog]);

  useEffect(() => {
    fetchWalletCards();
  }, [fetchWalletCards]);

  const handleFilterChange = useCallback((field, value) => {
    setFilters((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleOpenModal = useCallback(
    (catalogItem = null) => {
      setFeedback(null);
      if (catalogItem) {
        const matchedBank = banks.find(
          (b) => b.name?.toLowerCase() === catalogItem.bank?.toLowerCase()
        );
        setFormData({
          bank_id: matchedBank?.bank_id || banks[0]?.bank_id || 1,
          card_id: catalogItem.id,
          nickname: catalogItem.card_name || '',
          expire_at: '2029-12-31',
        });
      } else {
        setFormData({
          bank_id: banks[0]?.bank_id || 1,
          card_id: catalogCards[0]?.id || 1,
          nickname: '',
          expire_at: '2029-12-31',
        });
      }
      setModalOpen(true);
    },
    [banks, catalogCards]
  );

  const handleCloseModal = useCallback(() => setModalOpen(false), []);

  const handleFormChange = useCallback((field, value) => {
    setFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      setSubmitting(true);
      setFeedback(null);
      const isoExpire = new Date(`${formData.expire_at}T23:59:59Z`).toISOString();
      await createUserCard({
        bank_id: Number(formData.bank_id),
        card_id: Number(formData.card_id),
        nickname: formData.nickname.trim(),
        expire_at: isoExpire,
      });
      setModalOpen(false);
      await fetchWalletCards();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to register card to your wallet.';
      setFeedback({ type: 'error', message: msg });
    } finally {
      setSubmitting(false);
    }
  };

  const handleOpenEditModal = useCallback((card) => {
    setEditingCard(card);
    setEditFormData({
      nickname: card.user_bank_card_nickname || '',
      expire_at: formatCardDateForInput(card.expired_at),
    });
    setEditFeedback(null);
    setEditModalOpen(true);
  }, []);

  const handleCloseEditModal = useCallback(() => {
    setEditModalOpen(false);
    setEditingCard(null);
    setEditFeedback(null);
  }, []);

  const handleEditFormChange = useCallback((field, value) => {
    setEditFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleCloseNotification = useCallback(() => {
    setNotification((prev) => ({ ...prev, open: false }));
  }, []);

  const handleOpenDeleteModal = useCallback((card) => {
    if (!canDeleteUserCard(card)) return;
    setDeletingCard(card);
    setDeleteFeedback(null);
    setDeleteModalOpen(true);
  }, []);

  const handleCloseDeleteModal = useCallback(() => {
    if (deleteSubmitting) return;
    setDeleteModalOpen(false);
    setDeletingCard(null);
    setDeleteFeedback(null);
  }, [deleteSubmitting]);

  const handleConfirmDelete = async () => {
    if (!canDeleteUserCard(deletingCard)) {
      setDeleteFeedback({
        type: 'error',
        message: 'Unable to remove this wallet card because it is inactive or missing an identifier.',
      });
      return;
    }

    try {
      setDeleteSubmitting(true);
      setDeleteFeedback(null);
      const { user_bank_card_id: cardId } = buildDeleteUserCardParams(deletingCard);
      const response = await deleteUserCard(cardId);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to remove wallet card.';
        setDeleteFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'User bank card removed successfully.');
      setDeleteModalOpen(false);
      setDeletingCard(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchWalletCards();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to remove wallet card.';
      setDeleteFeedback({ type: 'error', message: msg });
    } finally {
      setDeleteSubmitting(false);
    }
  };

  const handleEditSubmit = async () => {
    const validationError = validateEditCardForm(editFormData);
    if (validationError) {
      setEditFeedback({ type: 'error', message: validationError });
      return;
    }

    try {
      setEditSubmitting(true);
      setEditFeedback(null);
      const payload = buildPutUserCardPayload(editingCard, editFormData);
      const response = await updateUserCard(payload);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to update wallet card.';
        setEditFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'Card updated successfully.');
      setEditModalOpen(false);
      setEditingCard(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchWalletCards();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to update wallet card.';
      setEditFeedback({ type: 'error', message: msg });
    } finally {
      setEditSubmitting(false);
    }
  };

  return (
    <CardsView
      userCards={userCards}
      catalogCards={catalogCards}
      banks={banks}
      cardTypes={cardTypes}
      cardFlags={cardFlags}
      filters={filters}
      loading={loading}
      error={error}
      modalOpen={modalOpen}
      submitting={submitting}
      feedback={feedback}
      formData={formData}
      onFilterChange={handleFilterChange}
      onOpenModal={handleOpenModal}
      onCloseModal={handleCloseModal}
      onFormChange={handleFormChange}
      onSubmit={handleSubmit}
      editModalOpen={editModalOpen}
      editingCard={editingCard}
      editFormData={editFormData}
      editSubmitting={editSubmitting}
      editFeedback={editFeedback}
      onOpenEditModal={handleOpenEditModal}
      onCloseEditModal={handleCloseEditModal}
      onEditFormChange={handleEditFormChange}
      onEditSubmit={handleEditSubmit}
      deleteModalOpen={deleteModalOpen}
      deletingCard={deletingCard}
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

export default Cards;
