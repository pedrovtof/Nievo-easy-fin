import React, { memo, useMemo } from 'react';
import {
  Typography,
  Box,
  CircularProgress,
  Button,
  Chip,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  MenuItem,
  RadioGroup,
  FormControlLabel,
  Radio,
  FormLabel,
  Alert,
  IconButton,
  Tooltip,
} from '@mui/material';
import AddIcon from '@mui/icons-material/Add';
import CategoryIcon from '@mui/icons-material/Category';
import SubdirectoryArrowRightIcon from '@mui/icons-material/SubdirectoryArrowRight';
import FlagIcon from '@mui/icons-material/Flag';
import EditOutlinedIcon from '@mui/icons-material/EditOutlined';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import EntityEditModal from '../../components/EntityEditModal';
import EntityDeleteModal from '../../components/EntityDeleteModal';
import NotificationPopup from '../../components/NotificationPopup';
import { useText } from '../../hooks/useText';
import {
  CategoriesWrapper,
  StatsGrid,
  StatCard,
  CategoryList,
  CategoryRow,
} from './styles';

/**
 * Memoized main content section for the Categories page.
 * Isolates hierarchy rows and stat cards from edit/delete/create modal state updates
 * and resolves parent names in O(1) time via a memoized lookup Map.
 *
 * @param {Object} props - Active categories list, action handlers, and translation helper.
 * @returns {JSX.Element} The rendered Categories main content.
 */
const CategoriesMainContent = memo(({
  categories,
  onOpenModal,
  onOpenEditModal,
  onOpenDeleteModal,
  t,
}) => {
  const { rootCount, subCount, categoriesById } = useMemo(() => {
    let roots = 0;
    let subs = 0;
    const map = new Map();
    for (const c of categories) {
      map.set(Number(c.id), c);
      if (c.parent_category) {
        subs += 1;
      } else {
        roots += 1;
      }
    }
    return { rootCount: roots, subCount: subs, categoriesById: map };
  }, [categories]);

  return (
    <>
      <Box display="flex" justifyContent="space-between" alignItems="flex-end" flexWrap="wrap" gap={2}>
        <Box maxWidth={620}>
          <Typography variant="h2" color="primary">
            {t('Categories.title')}
          </Typography>
          <Typography variant="body1" color="secondary" mt={0.5}>
            {t('Categories.subtitle')}
          </Typography>
        </Box>
        <Button
          variant="contained"
          color="primary"
          size="large"
          startIcon={<AddIcon />}
          onClick={onOpenModal}
        >
          {t('Categories.addCategory')}
        </Button>
      </Box>

      <StatsGrid>
        <StatCard>
          <Typography variant="caption" color="secondary" sx={{ textTransform: 'uppercase', letterSpacing: 1 }}>
            {t('Categories.totalCategories')}
          </Typography>
          <Typography variant="h2" color="primary">
            {categories.length}
          </Typography>
        </StatCard>
        <StatCard>
          <Typography variant="caption" color="secondary" sx={{ textTransform: 'uppercase', letterSpacing: 1 }}>
            {t('Categories.linkedToGoal')}
          </Typography>
          <Typography variant="h2" color="primary">
            {rootCount}
          </Typography>
        </StatCard>
        <StatCard>
          <Typography variant="caption" color="secondary" sx={{ textTransform: 'uppercase', letterSpacing: 1 }}>
            {t('Categories.subcategories')}
          </Typography>
          <Typography variant="h2" color="tertiary.main">
            {subCount}
          </Typography>
        </StatCard>
      </StatsGrid>

      <Box>
        <Typography variant="h3" color="primary" mb={3}>
          Category Hierarchy
        </Typography>
        {categories.length === 0 ? (
          <Box p={4} bgcolor="surface.main" borderRadius={3}>
            <Typography variant="body1" color="secondary">
              No categories registered yet. Create a category linked to one of your financial goals.
            </Typography>
          </Box>
        ) : (
          <CategoryList>
            {categories.map((cat, idx) => {
              const parentObj = cat.parent_category
                ? categoriesById.get(Number(cat.parent_category)) || null
                : null;

              return (
                <CategoryRow key={cat.id || idx} alternate={idx % 2 === 1 ? 1 : 0}>
                  <Box display="flex" alignItems="center" gap={2}>
                    <Box
                      sx={{
                        width: 44,
                        height: 44,
                        borderRadius: 3,
                        bgcolor: 'surface.high',
                        color: cat.parent_category ? 'tertiary.main' : 'primary.main',
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                      }}
                    >
                      {cat.parent_category ? (
                        <SubdirectoryArrowRightIcon fontSize="small" />
                      ) : (
                        <CategoryIcon fontSize="small" />
                      )}
                    </Box>
                    <Box>
                      <Typography variant="subtitle1" fontWeight={700} color="primary">
                        {cat.name}
                      </Typography>
                      <Typography variant="body2" color="secondary">
                        {cat.description || 'Financial classification'}
                      </Typography>
                    </Box>
                  </Box>

                  <Box display="flex" alignItems="center" gap={1.5}>
                    {cat.goal_name && (
                      <Chip
                        icon={<FlagIcon sx={{ fontSize: 16 }} />}
                        label={`Goal: ${cat.goal_name}`}
                        size="small"
                        sx={{
                          bgcolor: 'surface.high',
                          color: 'primary.main',
                          fontWeight: 600,
                        }}
                      />
                    )}
                    {cat.parent_category && (
                      <Chip
                        label={`Parent: ${parentObj ? parentObj.name : `#${cat.parent_category}`}`}
                        size="small"
                        sx={{
                          bgcolor: 'surface.highest',
                          color: 'tertiary.main',
                          fontWeight: 600,
                        }}
                      />
                    )}
                    <Box display="flex" alignItems="center" gap={0.5}>
                      <Tooltip title={t('Common.edit')}>
                        <IconButton
                          size="small"
                          aria-label={`Edit ${cat.name}`}
                          onClick={() => onOpenEditModal(cat)}
                          sx={{
                            color: 'text.secondary',
                            '&:hover': {
                              color: 'primary.main',
                              bgcolor: 'surface.high',
                            },
                          }}
                        >
                          <EditOutlinedIcon fontSize="small" />
                        </IconButton>
                      </Tooltip>
                      <Tooltip title={t('Common.delete')}>
                        <IconButton
                          size="small"
                          aria-label={`Remove ${cat.name}`}
                          onClick={() => onOpenDeleteModal(cat)}
                          sx={{
                            color: 'text.secondary',
                            '&:hover': {
                              color: 'error.main',
                              bgcolor: 'error.container',
                            },
                          }}
                        >
                          <DeleteOutlineIcon fontSize="small" />
                        </IconButton>
                      </Tooltip>
                    </Box>
                  </Box>
                </CategoryRow>
              );
            })}
          </CategoryList>
        )}
      </Box>
    </>
  );
});

CategoriesMainContent.displayName = 'CategoriesMainContent';

/**
 * Categories View Template
 * Pure presentation layer displaying user categories, creation dialog with exclusive linkage,
 * and Stitch-aligned EntityEditModal for partial category updates.
 *
 * @param {Object} props - Properties passed from the Categories controller.
 * @returns {JSX.Element} The rendered visual layer of the Categories page.
 */
const CategoriesView = ({
  categories,
  goals,
  loading,
  error,
  modalOpen,
  submitting,
  feedback,
  formData,
  onOpenModal,
  onCloseModal,
  onFormChange,
  onSubmit,
  editModalOpen,
  editingCategory,
  editFormData,
  editSubmitting,
  editFeedback,
  onOpenEditModal,
  onCloseEditModal,
  onEditFormChange,
  onEditSubmit,
  deleteModalOpen,
  deletingCategory,
  deleteSubmitting,
  deleteFeedback,
  onOpenDeleteModal,
  onCloseDeleteModal,
  onConfirmDelete,
  notification,
  onCloseNotification,
}) => {
  const { t } = useText();

  const availableParentCategories = useMemo(
    () => categories.filter((c) => Number(c.id) !== Number(editingCategory?.id)),
    [categories, editingCategory]
  );

  const goalMenuItems = useMemo(
    () =>
      goals.map((g) => (
        <MenuItem key={g.id} value={g.id}>
          {g.name} ({g.is_percent ? `${g.amount}%` : `R$ ${g.amount}`})
        </MenuItem>
      )),
    [goals]
  );

  const editParentMenuItems = useMemo(
    () =>
      availableParentCategories.map((c) => (
        <MenuItem key={c.id} value={Number(c.id)}>
          {c.name}
        </MenuItem>
      )),
    [availableParentCategories]
  );

  if (loading) {
    return (
      <Box display="flex" justifyContent="center" p={6}>
        <CircularProgress />
      </Box>
    );
  }

  if (error) {
    return <Alert severity="error">{error}</Alert>;
  }

  return (
    <CategoriesWrapper>
      <NotificationPopup
        notification={notification}
        onClose={onCloseNotification}
      />

      <CategoriesMainContent
        categories={categories}
        onOpenModal={onOpenModal}
        onOpenEditModal={onOpenEditModal}
        onOpenDeleteModal={onOpenDeleteModal}
        t={t}
      />

      <Dialog open={modalOpen} onClose={onCloseModal} maxWidth="sm" fullWidth disableScrollLock>
        {modalOpen && (
          <form onSubmit={onSubmit}>
            <DialogTitle sx={{ fontFamily: '"Manrope", sans-serif', fontWeight: 700 }}>
              {t('Categories.addCategory')}
            </DialogTitle>
            <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 3, pt: 2 }}>
              <Typography variant="body2" color="secondary">
                Each category must be exclusively linked to either a Financial Goal or an existing Parent Category.
              </Typography>
              {feedback && <Alert severity={feedback.type}>{feedback.message}</Alert>}

              <TextField
                label="Category Name"
                placeholder="e.g., Groceries & Market"
                value={formData.name}
                onChange={(e) => onFormChange('name', e.target.value)}
                fullWidth
                required
              />

              <TextField
                label="Description"
                placeholder="Brief note about what belongs in this category"
                value={formData.description}
                onChange={(e) => onFormChange('description', e.target.value)}
                fullWidth
              />

              <Box>
                <FormLabel sx={{ fontWeight: 600, fontSize: '0.875rem' }}>
                  Linkage Type (Exclusive)
                </FormLabel>
                <RadioGroup
                  row
                  value={formData.linkMode}
                  onChange={(e) => onFormChange('linkMode', e.target.value)}
                >
                  <FormControlLabel value="goal" control={<Radio />} label="Link to Financial Goal" />
                  <FormControlLabel
                    value="parent"
                    control={<Radio />}
                    label="Link to Parent Category"
                    disabled={categories.length === 0}
                  />
                </RadioGroup>
              </Box>

              {formData.linkMode === 'goal' ? (
                <TextField
                  select
                  label="Target Financial Goal"
                  value={formData.goalId}
                  onChange={(e) => onFormChange('goalId', e.target.value)}
                  fullWidth
                  required
                >
                  {goalMenuItems}
                </TextField>
              ) : (
                <TextField
                  select
                  label="Parent Category"
                  value={formData.parentCategoryId}
                  onChange={(e) => onFormChange('parentCategoryId', e.target.value)}
                  fullWidth
                  required
                >
                  {categories.map((c) => (
                    <MenuItem key={c.id} value={Number(c.id)}>
                      {c.name}
                    </MenuItem>
                  ))}
                </TextField>
              )}
            </DialogContent>
            <DialogActions sx={{ p: 3 }}>
              <Button onClick={onCloseModal} color="secondary">
                {t('Common.cancel')}
              </Button>
              <Button type="submit" variant="contained" color="primary" disabled={submitting}>
                {submitting ? t('Common.loading') : t('Common.save')}
              </Button>
            </DialogActions>
          </form>
        )}
      </Dialog>

      <EntityEditModal
        open={editModalOpen}
        onClose={onCloseEditModal}
        onSubmit={onEditSubmit}
        subtitle={t('Categories.editSubtitle')}
        entityLabel="Category"
        submitting={editSubmitting}
        feedback={editFeedback}
      >
        {editModalOpen && (
          <>
            <TextField
              label="Category Name"
              placeholder="e.g., Groceries & Market"
              value={editFormData.name}
              onChange={(e) => onEditFormChange('name', e.target.value)}
              inputProps={{ minLength: 2, maxLength: 99 }}
              fullWidth
              required
            />

            <TextField
              label="Description"
              placeholder="Brief note about what belongs in this category"
              value={editFormData.description}
              onChange={(e) => onEditFormChange('description', e.target.value)}
              inputProps={{ maxLength: 255 }}
              fullWidth
              multiline
              rows={2}
            />

            <Box>
              <FormLabel sx={{ fontWeight: 600, fontSize: '0.8rem', color: 'text.secondary' }}>
                Linkage Type (Exclusive)
              </FormLabel>
              <RadioGroup
                row
                value={editFormData.linkMode}
                onChange={(e) => onEditFormChange('linkMode', e.target.value)}
              >
                <FormControlLabel
                  value="goal"
                  control={<Radio size="small" />}
                  label="Financial Goal"
                />
                <FormControlLabel
                  value="parent"
                  control={<Radio size="small" />}
                  label="Parent Category"
                  disabled={availableParentCategories.length === 0}
                />
              </RadioGroup>
            </Box>

            {editFormData.linkMode === 'goal' ? (
              <TextField
                select
                label="Target Financial Goal"
                value={editFormData.goalId}
                onChange={(e) => onEditFormChange('goalId', e.target.value)}
                fullWidth
                required
              >
                {goalMenuItems}
              </TextField>
            ) : (
              <TextField
                select
                label="Parent Category"
                value={editFormData.parentCategoryId}
                onChange={(e) => onEditFormChange('parentCategoryId', e.target.value)}
                fullWidth
                required
              >
                {editParentMenuItems}
              </TextField>
            )}
          </>
        )}
      </EntityEditModal>

      <EntityDeleteModal
        open={deleteModalOpen}
        onClose={onCloseDeleteModal}
        onConfirm={onConfirmDelete}
        title={t('Categories.deleteCategory')}
        entityLabel="Category"
        entityName={deletingCategory?.name || ''}
        entityMeta={
          deletingCategory?.goal_name
            ? `Goal: ${deletingCategory.goal_name}`
            : deletingCategory?.parent_category
              ? `Parent Category #${deletingCategory.parent_category}`
              : ''
        }
        description={t('Categories.deleteDescription')}
        submitting={deleteSubmitting}
        feedback={deleteFeedback}
      />
    </CategoriesWrapper>
  );
};

export default CategoriesView;
