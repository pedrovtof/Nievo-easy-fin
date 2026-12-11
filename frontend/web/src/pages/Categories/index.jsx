/* eslint-disable react-refresh/only-export-components */
import React, { useState, useEffect, useCallback } from 'react';
import CategoriesView from './View';
import {
  getUserCategories,
  createUserCategory,
  updateUserCategory,
  deleteUserCategory,
  getUserGoals,
} from './api';
import {
  resolveCategoryOriginalGoalId,
  mapCategoryToEditForm,
  buildPatchUserCategoryPayload,
  validateEditCategoryForm,
  buildDeleteUserCategoryParams,
} from './helpers';

export {
  resolveCategoryOriginalGoalId,
  mapCategoryToEditForm,
  buildPatchUserCategoryPayload,
  validateEditCategoryForm,
  buildDeleteUserCategoryParams,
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
 * Categories Page Controller
 * Manages user spending categories, exclusive Goal vs. Parent Category linkage,
 * and partial category updates via PATCH /api/public/v1/User/category.
 *
 * @returns {JSX.Element} The rendered Categories page controller.
 */
const Categories = () => {
  const [categories, setCategories] = useState([]);
  const [goals, setGoals] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const [modalOpen, setModalOpen] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [feedback, setFeedback] = useState(null);
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    linkMode: 'goal',
    goalId: '',
    parentCategoryId: '',
  });

  const [editModalOpen, setEditModalOpen] = useState(false);
  const [editingCategory, setEditingCategory] = useState(null);
  const [editFormData, setEditFormData] = useState({
    name: '',
    description: '',
    linkMode: 'goal',
    goalId: '',
    parentCategoryId: '',
  });
  const [editSubmitting, setEditSubmitting] = useState(false);
  const [editFeedback, setEditFeedback] = useState(null);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [deletingCategory, setDeletingCategory] = useState(null);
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
      const [catRes, goalRes] = await Promise.all([
        getUserCategories({ page: 1, page_size: 30, active: true }),
        getUserGoals({ page: 1, page_size: 30, active: true }),
      ]);
      const catList = extractList(catRes);
      const goalList = extractList(goalRes);
      setCategories(catList);
      setGoals(goalList);
    } catch (err) {
      console.error(err);
      setError('Failed to load categories and goals.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchAll();
  }, [fetchAll]);

  const handleOpenModal = useCallback(() => {
    setFeedback(null);
    setFormData({
      name: '',
      description: '',
      linkMode: goals.length > 0 ? 'goal' : 'parent',
      goalId: goals[0]?.id || '',
      parentCategoryId: categories[0]?.id || '',
    });
    setModalOpen(true);
  }, [goals, categories]);

  const handleCloseModal = useCallback(() => setModalOpen(false), []);

  const handleFormChange = useCallback((field, value) => {
    setFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      setSubmitting(true);
      setFeedback(null);
      const payload = {
        name: formData.name.trim(),
        description: formData.description.trim(),
        goal: formData.linkMode === 'goal' ? Number(formData.goalId) : null,
        parent_category: formData.linkMode === 'parent' ? Number(formData.parentCategoryId) : null,
      };
      await createUserCategory(payload);
      setModalOpen(false);
      await fetchAll();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to create category.';
      setFeedback({ type: 'error', message: msg });
    } finally {
      setSubmitting(false);
    }
  };

  const handleOpenEditModal = useCallback(
    (category) => {
      setEditingCategory(category);
      setEditFormData(mapCategoryToEditForm(category, goals, categories));
      setEditFeedback(null);
      setEditModalOpen(true);
    },
    [goals, categories]
  );

  const handleCloseEditModal = useCallback(() => {
    setEditModalOpen(false);
    setEditingCategory(null);
    setEditFeedback(null);
  }, []);

  const handleEditFormChange = useCallback((field, value) => {
    setEditFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleCloseNotification = useCallback(() => {
    setNotification((prev) => ({ ...prev, open: false }));
  }, []);

  const handleOpenDeleteModal = useCallback((category) => {
    setDeletingCategory(category);
    setDeleteFeedback(null);
    setDeleteModalOpen(true);
  }, []);

  const handleCloseDeleteModal = useCallback(() => {
    if (deleteSubmitting) return;
    setDeleteModalOpen(false);
    setDeletingCategory(null);
    setDeleteFeedback(null);
  }, [deleteSubmitting]);

  const handleConfirmDelete = async () => {
    const { id } = buildDeleteUserCategoryParams(deletingCategory);
    if (!Number.isInteger(id) || id <= 0) {
      setDeleteFeedback({
        type: 'error',
        message: 'Unable to resolve the identifier for this category.',
      });
      return;
    }

    try {
      setDeleteSubmitting(true);
      setDeleteFeedback(null);
      const response = await deleteUserCategory(id);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to remove category.';
        setDeleteFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'User category removed successfully.');
      setDeleteModalOpen(false);
      setDeletingCategory(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchAll();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to remove category.';
      setDeleteFeedback({ type: 'error', message: msg });
    } finally {
      setDeleteSubmitting(false);
    }
  };

  const handleEditSubmit = async () => {
    const payload = buildPatchUserCategoryPayload(editingCategory, editFormData, goals);
    const validationError = validateEditCategoryForm(editingCategory, editFormData, payload);
    if (validationError) {
      setEditFeedback({ type: 'error', message: validationError });
      return;
    }

    try {
      setEditSubmitting(true);
      setEditFeedback(null);
      const response = await updateUserCategory(payload);
      if (response?.status >= 400 || response?.data?.error || response?.data?.success === false) {
        const msg = response?.data?.messages?.[0] || 'Failed to update category.';
        setEditFeedback({ type: 'error', message: msg });
        return;
      }
      const successMsg = extractSuccessMessage(response, 'Category updated successfully.');
      setEditModalOpen(false);
      setEditingCategory(null);
      setNotification({
        open: true,
        severity: 'success',
        message: successMsg,
      });
      await fetchAll();
    } catch (err) {
      const msg = err.response?.data?.messages?.[0] || 'Failed to update category.';
      setEditFeedback({ type: 'error', message: msg });
    } finally {
      setEditSubmitting(false);
    }
  };

  return (
    <CategoriesView
      categories={categories}
      goals={goals}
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
      editingCategory={editingCategory}
      editFormData={editFormData}
      editSubmitting={editSubmitting}
      editFeedback={editFeedback}
      onOpenEditModal={handleOpenEditModal}
      onCloseEditModal={handleCloseEditModal}
      onEditFormChange={handleEditFormChange}
      onEditSubmit={handleEditSubmit}
      deleteModalOpen={deleteModalOpen}
      deletingCategory={deletingCategory}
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

export default Categories;
