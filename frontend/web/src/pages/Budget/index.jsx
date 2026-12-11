/* eslint-disable react-refresh/only-export-components */
import React, { useState, useEffect, useCallback, useMemo } from 'react';
import BudgetView from './View';
import { getUserGoals, createUserGoal, updateUserGoal, deleteUserGoal } from './api';
import {
  formatGoalDateForInput,
  isFutureGoalDate,
  buildPatchUserGoalPayload,
  validateEditGoalForm,
  buildDeleteUserGoalParams,
} from './helpers';

export {
  formatGoalDateForInput,
  isFutureGoalDate,
  buildPatchUserGoalPayload,
  validateEditGoalForm,
  buildDeleteUserGoalParams,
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
 * Budget & Goals Page Controller
 * Fetches and manages user financial goals via GET, POST, and PATCH /api/public/v1/User/goal.
 *
 * @returns {JSX.Element} The rendered Budget page controller.
 */
const Budget = () => {
  const [goals, setGoals] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const [modalOpen, setModalOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [feedback, setFeedback] = useState(null);
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    amount: '',
    is_percent: false,
    expire_at: '2027-12-31',
  });

  const [editModalOpen, setEditModalOpen] = useState(false);
  const [editingGoal, setEditingGoal] = useState(null);
  const [editFormData, setEditFormData] = useState({
    name: '',
    description: '',
    amount: '',
    is_percent: false,
    expire_at: '',
  });
  const [editSubmitting, setEditSubmitting] = useState(false);
  const [editFeedback, setEditFeedback] = useState(null);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [deletingGoal, setDeletingGoal] = useState(null);
  const [deleteSubmitting, setDeleteSubmitting] = useState(false);
  const [deleteFeedback, setDeleteFeedback] = useState(null);
  const [notification, setNotification] = useState({
    open: false,
    severity: 'success',
    message: '',
  });

  const fetchGoals = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await getUserGoals({ page: 1, page_size: 20, active: true });
      setGoals(extractList(response));
    } catch (err) {
      console.error(err);
      setError('Failed to load financial goals and budget targets.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchGoals();
  }, [fetchGoals]);

  const handleOpenModal = useCallback(() => {
    setFeedback(null);
    setFormData({
      name: '',
      description: '',
      amount: '',
      is_percent: false,
      expire_at: '2027-12-31',
    });
    setModalOpen(true);
  }, []);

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
      await createUserGoal({
        name: formData.name.trim(),
        description: formData.description.trim(),
        amount: Number(formData.amount),
        is_percent: Boolean(formData.is_percent),
        expire_at: isoExpire,
      });
      setModalOpen(false);
      await fetchGoals();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to create financial goal.';
      setFeedback({ type: 'error', message: msg });
    } finally {
      setSubmitting(false);
    }
  };

  const handleOpenEditModal = useCallback((goal) => {
    setEditingGoal(goal);
    setEditFormData({
      name: goal.name || '',
      description: goal.description || '',
      amount: goal.amount !== null && goal.amount !== undefined ? String(goal.amount) : '',
      is_percent: Boolean(goal.is_percent),
      expire_at: formatGoalDateForInput(goal.expire_at),
    });
    setEditFeedback(null);
    setEditModalOpen(true);
  }, []);

  const handleCloseEditModal = useCallback(() => {
    setEditModalOpen(false);
    setEditingGoal(null);
    setEditFeedback(null);
  }, []);

  const handleEditFormChange = useCallback((field, value) => {
    setEditFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleCloseNotification = useCallback(() => {
    setNotification((prev) => ({ ...prev, open: false }));
  }, []);

  const handleOpenDeleteModal = useCallback((goal) => {
    setDeletingGoal(goal);
    setDeleteFeedback(null);
    setDeleteModalOpen(true);
  }, []);

  const handleCloseDeleteModal = useCallback(() => {
    if (deleteSubmitting) return;
    setDeleteModalOpen(false);
    setDeletingGoal(null);
    setDeleteFeedback(null);
  }, [deleteSubmitting]);

  const handleConfirmDelete = async () => {
    const { id } = buildDeleteUserGoalParams(deletingGoal);
    if (!Number.isInteger(id) || id <= 0) {
      setDeleteFeedback({
        type: 'error',
        message: 'Unable to resolve the identifier for this financial goal.',
      });
      return;
    }

    try {
      setDeleteSubmitting(true);
      setDeleteFeedback(null);
      const response = await deleteUserGoal(id);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to remove financial goal.';
        setDeleteFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'User goal removed successfully.');
      setDeleteModalOpen(false);
      setDeletingGoal(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchGoals();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to remove financial goal.';
      setDeleteFeedback({ type: 'error', message: msg });
    } finally {
      setDeleteSubmitting(false);
    }
  };

  const handleEditSubmit = async () => {
    const payload = buildPatchUserGoalPayload(editingGoal, editFormData);
    const validationError = validateEditGoalForm(editingGoal, editFormData, payload);
    if (validationError) {
      setEditFeedback({ type: 'error', message: validationError });
      return;
    }

    try {
      setEditSubmitting(true);
      setEditFeedback(null);
      const response = await updateUserGoal(payload);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to update financial goal.';
        setEditFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'Goal updated successfully.');
      setEditModalOpen(false);
      setEditingGoal(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchGoals();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to update financial goal.';
      setEditFeedback({ type: 'error', message: msg });
    } finally {
      setEditSubmitting(false);
    }
  };

  const totalMonetaryTarget = useMemo(
    () =>
      goals
        .filter((g) => !g.is_percent)
        .reduce((acc, g) => acc + (Number(g.amount) || 0), 0),
    [goals]
  );

  return (
    <BudgetView
      goals={goals}
      totalMonetaryTarget={totalMonetaryTarget}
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
      editingGoal={editingGoal}
      editFormData={editFormData}
      editSubmitting={editSubmitting}
      editFeedback={editFeedback}
      onOpenEditModal={handleOpenEditModal}
      onCloseEditModal={handleCloseEditModal}
      onEditFormChange={handleEditFormChange}
      onEditSubmit={handleEditSubmit}
      deleteModalOpen={deleteModalOpen}
      deletingGoal={deletingGoal}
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

export default Budget;
