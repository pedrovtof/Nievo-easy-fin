/* eslint-disable react-refresh/only-export-components */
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
  Grid,
  Alert,
  IconButton,
  Tooltip,
  InputAdornment,
} from '@mui/material';
import AddIcon from '@mui/icons-material/Add';
import NorthEastIcon from '@mui/icons-material/NorthEast';
import SouthWestIcon from '@mui/icons-material/SouthWest';
import AutorenewIcon from '@mui/icons-material/Autorenew';
import EditOutlinedIcon from '@mui/icons-material/EditOutlined';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import EntityEditModal, { EntityEditFieldRow } from '../../components/EntityEditModal';
import EntityDeleteModal from '../../components/EntityDeleteModal';
import NotificationPopup from '../../components/NotificationPopup';
import { useText } from '../../hooks/useText';
import { isTransactionCancelled } from './helpers';
import {
  TransactionsWrapper,
  FiltersBar,
  TransactionsListContainer,
  TransactionRow,
} from './styles';

/**
 * Shared cached date formatter for transaction rows to avoid instantiating
 * Intl.DateTimeFormat repeatedly inside list renders.
 */
const TRANSACTION_DATE_FORMATTER = new Intl.DateTimeFormat('en-US', {
  month: 'short',
  day: 'numeric',
  year: 'numeric',
});

/**
 * Formats a financial transaction amount safely, displaying at least 2 decimal places
 * while preserving additional decimal precision when returned by the backend.
 *
 * @param {number|string} amount - Raw transaction amount from the API.
 * @returns {string} Formatted unsigned currency string.
 */
export const formatTransactionAmount = (amount) => {
  const numeric = Math.abs(Number(amount) || 0);
  const parts = String(amount ?? '').replace('-', '').split('.');
  const decimalPlaces = parts[1] ? Math.min(Math.max(parts[1].length, 2), 6) : 2;
  return numeric.toFixed(decimalPlaces);
};

/**
 * Memoized main content section for the Transactions page.
 * Isolates the filter bar and transaction history rows from edit/delete/create modal state
 * updates so opening or typing inside EntityEditModal never re-renders the transaction list.
 *
 * @param {Object} props - Transactions, metadata collections, filters, callbacks, and translation helper.
 * @returns {JSX.Element} The rendered Transactions header, filter bar, and list.
 */
const TransactionsMainContent = memo(({
  transactions,
  statuses,
  situations,
  types,
  categories,
  cards,
  filters,
  loading,
  error,
  onFilterChange,
  onResetFilters,
  onOpenModal,
  onOpenEditModal,
  onOpenDeleteModal,
  t,
}) => (
  <>
    <Box display="flex" justifyContent="space-between" alignItems="flex-end" flexWrap="wrap" gap={2}>
      <Box maxWidth={620}>
        <Typography variant="h2" color="primary">
          {t('Transactions.title')}
        </Typography>
        <Typography variant="body1" color="secondary" mt={0.5}>
          {t('Transactions.subtitle')}
        </Typography>
      </Box>
      <Button
        variant="contained"
        color="primary"
        size="large"
        startIcon={<AddIcon />}
        onClick={onOpenModal}
      >
        {t('Transactions.addTransaction')}
      </Button>
    </Box>

    <FiltersBar>
      <Typography
        variant="caption"
        fontWeight={700}
        color="secondary"
        sx={{ textTransform: 'uppercase', letterSpacing: 1 }}
      >
        Filters:
      </Typography>

      <TextField
        select
        size="small"
        label="Status"
        value={filters.transaction_status_id}
        onChange={(e) => onFilterChange('transaction_status_id', e.target.value)}
        sx={{ minWidth: 150 }}
      >
        <MenuItem value="">All Statuses</MenuItem>
        {statuses.map((st) => (
          <MenuItem key={st.id} value={st.id}>
            {st.name}
          </MenuItem>
        ))}
      </TextField>

      <TextField
        select
        size="small"
        label="Situation"
        value={filters.transaction_situation_id || ''}
        onChange={(e) => onFilterChange('transaction_situation_id', e.target.value)}
        sx={{ minWidth: 150 }}
      >
        <MenuItem value="">All Situations</MenuItem>
        {situations.map((sit) => (
          <MenuItem key={sit.id} value={sit.id}>
            {sit.name}
          </MenuItem>
        ))}
      </TextField>

      <TextField
        select
        size="small"
        label="Type"
        value={filters.transaction_type_id}
        onChange={(e) => onFilterChange('transaction_type_id', e.target.value)}
        sx={{ minWidth: 150 }}
      >
        <MenuItem value="">All Types</MenuItem>
        {types.map((tp) => (
          <MenuItem key={tp.id} value={tp.id}>
            {tp.name}
          </MenuItem>
        ))}
      </TextField>

      <TextField
        select
        size="small"
        label="Category"
        value={filters.category}
        onChange={(e) => onFilterChange('category', e.target.value)}
        sx={{ minWidth: 170 }}
      >
        <MenuItem value="">All Categories</MenuItem>
        {categories.map((cat) => (
          <MenuItem key={cat.id} value={cat.id}>
            {cat.name}
          </MenuItem>
        ))}
      </TextField>

      <TextField
        select
        size="small"
        label="Card"
        value={filters.user_bank_card}
        onChange={(e) => onFilterChange('user_bank_card', e.target.value)}
        sx={{ minWidth: 170 }}
      >
        <MenuItem value="">All Cards</MenuItem>
        {cards.map((c) => (
          <MenuItem key={c.user_bank_card_id} value={c.user_bank_card_id}>
            {c.user_bank_card_nickname}
          </MenuItem>
        ))}
      </TextField>

      <Button variant="text" color="secondary" onClick={onResetFilters} sx={{ ml: 'auto' }}>
        Clear Filters
      </Button>
    </FiltersBar>

    {error && <Alert severity="error">{error}</Alert>}

    {loading ? (
      <Box display="flex" justifyContent="center" p={6}>
        <CircularProgress />
      </Box>
    ) : transactions.length === 0 ? (
      <Box p={5} bgcolor="surface.main" borderRadius={3} textAlign="center">
        <Typography variant="body1" color="secondary">
          No transactions found for the selected filters. Click &ldquo;{t('Transactions.addTransaction')}&rdquo; to record a new entry.
        </Typography>
      </Box>
    ) : (
      <TransactionsListContainer>
        {transactions.map((tx, idx) => {
          const sitLower = tx.situation?.toLowerCase();
          const isIncome =
            sitLower === 'entrada' ||
            sitLower === 'income' ||
            (!sitLower &&
              (tx.type?.toLowerCase() === 'income' || tx.type?.toLowerCase() === 'receita'));
          const isCancelled = isTransactionCancelled(tx);
          const formattedDate = tx.pay_date
            ? TRANSACTION_DATE_FORMATTER.format(new Date(tx.pay_date))
            : '';

          return (
            <TransactionRow key={tx.id || idx} alternate={idx % 2 === 1 ? 1 : 0}>
              <Box display="flex" alignItems="center" gap={2.5} minWidth={240}>
                <Box
                  sx={{
                    width: 44,
                    height: 44,
                    borderRadius: 3,
                    bgcolor: isIncome ? 'success.container' : 'surface.high',
                    color: isIncome ? 'success.main' : 'primary.main',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                  }}
                >
                  {isIncome ? <SouthWestIcon fontSize="small" /> : <NorthEastIcon fontSize="small" />}
                </Box>
                <Box>
                  <Typography variant="subtitle1" fontWeight={700} color="primary">
                    {tx.name}
                  </Typography>
                  <Typography variant="body2" color="secondary">
                    {tx.description}
                  </Typography>
                </Box>
              </Box>

              <Box display="flex" alignItems="center" gap={1.5} flexWrap="wrap">
                {tx.situation && (
                  <Chip
                    label={tx.situation}
                    size="small"
                    sx={{
                      bgcolor: isIncome ? 'success.container' : 'error.container',
                      color: isIncome ? 'success.main' : 'error.main',
                      fontWeight: 600,
                    }}
                  />
                )}
                <Chip
                  label={tx.category || 'Uncategorized'}
                  size="small"
                  sx={{ bgcolor: 'surface.high', color: 'primary.main', fontWeight: 600 }}
                />
                <Chip
                  label={tx.status || 'Completed'}
                  size="small"
                  sx={{
                    bgcolor: isCancelled ? 'error.container' : 'surface.highest',
                    color: isCancelled
                      ? 'error.main'
                      : tx.status?.toLowerCase() === 'pending'
                        ? 'tertiary.main'
                        : 'text.secondary',
                    fontWeight: isCancelled ? 700 : 600,
                  }}
                />
                {tx.cron_tab && (
                  <Chip
                    icon={<AutorenewIcon sx={{ fontSize: 14 }} />}
                    label="Recurring"
                    size="small"
                    sx={{ bgcolor: 'surface.high', color: 'tertiary.main', fontWeight: 600 }}
                  />
                )}
              </Box>

              <Box display="flex" alignItems="center" gap={1.5} ml="auto">
                <Box textAlign="right" minWidth={180} sx={{ opacity: isCancelled ? 0.72 : 1 }}>
                  <Typography
                    variant="h3"
                    sx={{
                      fontSize: '1.25rem',
                      textDecoration: isCancelled ? 'line-through' : 'none',
                    }}
                    color={isCancelled ? 'text.secondary' : isIncome ? 'success.main' : 'primary.main'}
                  >
                    {isIncome ? '+' : '-'}R$ {formatTransactionAmount(tx.amount)}
                  </Typography>
                  <Typography variant="caption" color="secondary" display="block">
                    {tx.user_bank_nickname || tx.bank_name}
                    {tx.user_card_name ? ` • ${tx.user_card_name}` : ''} • {formattedDate}
                  </Typography>
                </Box>
                <Box display="flex" alignItems="center" gap={0.5}>
                  <Tooltip title={t('Common.edit')}>
                    <IconButton
                      size="small"
                      aria-label={`Edit ${tx.name}`}
                      onClick={() => onOpenEditModal(tx)}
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
                  {!isCancelled && (
                    <Tooltip title={t('Common.delete')}>
                      <IconButton
                        size="small"
                        aria-label={`Cancel ${tx.name}`}
                        onClick={() => onOpenDeleteModal(tx)}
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
                  )}
                </Box>
              </Box>
            </TransactionRow>
          );
        })}
      </TransactionsListContainer>
    )}
  </>
));

TransactionsMainContent.displayName = 'TransactionsMainContent';

/**
 * Transactions View Template
 * Pure presentation component displaying a filterable list of transactions, creation dialog,
 * and Stitch-aligned EntityEditModal for partial transaction updates.
 *
 * @param {Object} props - Contains transactions data, metadata lists, filters, and modal handlers.
 * @returns {JSX.Element} The rendered visual layer of the Transactions page.
 */
const TransactionsView = ({
  transactions,
  statuses,
  situations = [],
  types,
  schedulers,
  categories,
  banks,
  cards,
  filters,
  loading,
  error,
  modalOpen,
  submitting,
  feedback,
  formData,
  onFilterChange,
  onResetFilters,
  onOpenModal,
  onCloseModal,
  onFormChange,
  onSubmit,
  editModalOpen,
  editFormData,
  editSubmitting,
  editFeedback,
  onOpenEditModal,
  onCloseEditModal,
  onEditFormChange,
  onEditSubmit,
  deleteModalOpen,
  deletingTransaction,
  deleteSubmitting,
  deleteFeedback,
  onOpenDeleteModal,
  onCloseDeleteModal,
  onConfirmDelete,
  notification,
  onCloseNotification,
}) => {
  const { t } = useText();

  const selectedEditCategoryName = editFormData?.category_name;
  const hasSelectedEditCategory = useMemo(
    () =>
      !selectedEditCategoryName ||
      categories.some((cat) => cat.name === selectedEditCategoryName),
    [categories, selectedEditCategoryName]
  );

  const situationMenuItems = useMemo(
    () =>
      situations.map((sit) => (
        <MenuItem key={sit.id} value={sit.id}>
          {sit.name}
        </MenuItem>
      )),
    [situations]
  );

  const typeMenuItems = useMemo(
    () =>
      types.map((tp) => (
        <MenuItem key={tp.id} value={tp.id}>
          {tp.name}
        </MenuItem>
      )),
    [types]
  );

  const statusMenuItems = useMemo(
    () =>
      statuses.map((st) => (
        <MenuItem key={st.id} value={st.id}>
          {st.name}
        </MenuItem>
      )),
    [statuses]
  );

  const categoryMenuItems = useMemo(
    () =>
      categories.map((cat) => (
        <MenuItem key={cat.id} value={cat.name}>
          {cat.name}
        </MenuItem>
      )),
    [categories]
  );

  const bankMenuItems = useMemo(
    () =>
      banks.map((b, i) => (
        <MenuItem key={`${b.resolvedBankId}-${i}`} value={b.resolvedBankId}>
          {b.nick_name || b.name}
        </MenuItem>
      )),
    [banks]
  );

  const cardMenuItems = useMemo(
    () =>
      cards.map((c) => (
        <MenuItem key={c.user_bank_card_id} value={c.user_bank_card_id}>
          {c.user_bank_card_nickname}
        </MenuItem>
      )),
    [cards]
  );

  const schedulerMenuItems = useMemo(
    () =>
      schedulers.map((sch) => (
        <MenuItem key={sch.id} value={sch.id}>
          {sch.name}
        </MenuItem>
      )),
    [schedulers]
  );

  return (
    <TransactionsWrapper>
      <NotificationPopup
        notification={notification}
        onClose={onCloseNotification}
      />

      <TransactionsMainContent
        transactions={transactions}
        statuses={statuses}
        situations={situations}
        types={types}
        categories={categories}
        cards={cards}
        filters={filters}
        loading={loading}
        error={error}
        onFilterChange={onFilterChange}
        onResetFilters={onResetFilters}
        onOpenModal={onOpenModal}
        onOpenEditModal={onOpenEditModal}
        onOpenDeleteModal={onOpenDeleteModal}
        t={t}
      />

      <Dialog open={modalOpen} onClose={onCloseModal} maxWidth="sm" fullWidth disableScrollLock>
        {modalOpen && (
          <form onSubmit={onSubmit}>
            <DialogTitle sx={{ fontFamily: '"Manrope", sans-serif', fontWeight: 700 }}>
              {t('Transactions.addTransaction')}
            </DialogTitle>
            <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2.5, pt: 2 }}>
              {feedback && <Alert severity={feedback.type}>{feedback.message}</Alert>}

              <TextField
                label="Transaction Title"
                placeholder="e.g., Supermarket Shopping"
                value={formData.name}
                onChange={(e) => onFormChange('name', e.target.value)}
                fullWidth
                required
              />

              <TextField
                label="Description"
                placeholder="Detailed note about this payment"
                value={formData.description}
                onChange={(e) => onFormChange('description', e.target.value)}
                fullWidth
                required
              />

              <Grid container spacing={2}>
                <Grid item xs={12} sm={6}>
                  <TextField
                    label="Amount (R$)"
                    type="number"
                    placeholder="0.00"
                    inputProps={{ min: 0.01, step: '0.01' }}
                    value={formData.amount}
                    onChange={(e) => onFormChange('amount', e.target.value)}
                    fullWidth
                    required
                  />
                </Grid>
                <Grid item xs={12} sm={6}>
                  <TextField
                    label="Pay Date"
                    type="date"
                    value={formData.pay_date}
                    onChange={(e) => onFormChange('pay_date', e.target.value)}
                    InputLabelProps={{ shrink: true }}
                    fullWidth
                    required
                  />
                </Grid>
              </Grid>

              <Grid container spacing={2}>
                <Grid item xs={12} sm={4}>
                  <TextField
                    select
                    label="Situation"
                    value={formData.transaction_situation || ''}
                    onChange={(e) => onFormChange('transaction_situation', e.target.value)}
                    fullWidth
                    required
                  >
                    {situationMenuItems}
                  </TextField>
                </Grid>
                <Grid item xs={12} sm={4}>
                  <TextField
                    select
                    label="Transaction Type"
                    value={formData.transaction_type}
                    onChange={(e) => onFormChange('transaction_type', e.target.value)}
                    fullWidth
                    required
                  >
                    {typeMenuItems}
                  </TextField>
                </Grid>
                <Grid item xs={12} sm={4}>
                  <TextField
                    select
                    label="Status"
                    value={formData.transaction_status}
                    onChange={(e) => onFormChange('transaction_status', e.target.value)}
                    fullWidth
                    required
                  >
                    {statusMenuItems}
                  </TextField>
                </Grid>
              </Grid>

              <TextField
                select
                label="Category"
                value={formData.category_name}
                onChange={(e) => onFormChange('category_name', e.target.value)}
                fullWidth
                required
              >
                {categoryMenuItems}
              </TextField>

              <Grid container spacing={2}>
                <Grid item xs={12} sm={6}>
                  <TextField
                    select
                    label="Bank Account"
                    value={formData.bank}
                    onChange={(e) => onFormChange('bank', e.target.value)}
                    fullWidth
                    required
                  >
                    {bankMenuItems}
                  </TextField>
                </Grid>
                <Grid item xs={12} sm={6}>
                  <TextField
                    select
                    label="Card (Optional)"
                    value={formData.card}
                    onChange={(e) => onFormChange('card', e.target.value)}
                    fullWidth
                  >
                    <MenuItem value={0}>Direct Account (No Card)</MenuItem>
                    {cardMenuItems}
                  </TextField>
                </Grid>
              </Grid>

              <TextField
                select
                label="Recurrence Schedule"
                value={formData.scheduler}
                onChange={(e) => onFormChange('scheduler', e.target.value)}
                fullWidth
              >
                <MenuItem value={0}>No Recurrence (One-Time)</MenuItem>
                {schedulerMenuItems}
              </TextField>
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
        subtitle={t('Transactions.editSubtitle')}
        entityLabel="Transaction"
        submitting={editSubmitting}
        feedback={editFeedback}
      >
        {editModalOpen && (
          <>
            <TextField
              label="Transaction Title"
              placeholder="e.g., Supermarket Shopping"
              value={editFormData.name}
              onChange={(e) => onEditFormChange('name', e.target.value)}
              inputProps={{ maxLength: 150 }}
              fullWidth
              required
            />

            <TextField
              label="Description"
              placeholder="Detailed note about this payment"
              value={editFormData.description}
              onChange={(e) => onEditFormChange('description', e.target.value)}
              inputProps={{ maxLength: 255 }}
              fullWidth
              multiline
              rows={2}
            />

            <EntityEditFieldRow>
              <TextField
                label="Amount (R$)"
                type="number"
                placeholder="0.00"
                inputProps={{ min: 0.01, step: '0.01' }}
                InputProps={{
                  startAdornment: <InputAdornment position="start">R$</InputAdornment>,
                }}
                value={editFormData.amount}
                onChange={(e) => onEditFormChange('amount', e.target.value)}
                fullWidth
                required
              />

              <TextField
                label="Pay Date"
                type="date"
                value={editFormData.pay_date}
                onChange={(e) => onEditFormChange('pay_date', e.target.value)}
                InputLabelProps={{ shrink: true }}
                fullWidth
                required
              />
            </EntityEditFieldRow>

            <EntityEditFieldRow>
              <TextField
                select
                label="Situation"
                value={editFormData.transaction_situation || ''}
                onChange={(e) => onEditFormChange('transaction_situation', e.target.value)}
                fullWidth
                required
              >
                {situationMenuItems}
              </TextField>

              <TextField
                select
                label="Transaction Type"
                value={editFormData.transaction_type || ''}
                onChange={(e) => onEditFormChange('transaction_type', e.target.value)}
                fullWidth
                required
              >
                {typeMenuItems}
              </TextField>
            </EntityEditFieldRow>

            <EntityEditFieldRow>
              <TextField
                select
                label="Status"
                value={editFormData.transaction_status || ''}
                onChange={(e) => onEditFormChange('transaction_status', e.target.value)}
                fullWidth
                required
              >
                {statusMenuItems}
              </TextField>

              <TextField
                select
                label="Category"
                value={editFormData.category_name || ''}
                onChange={(e) => onEditFormChange('category_name', e.target.value)}
                fullWidth
                required
              >
                {!hasSelectedEditCategory && (
                  <MenuItem value={editFormData.category_name}>
                    {editFormData.category_name}
                  </MenuItem>
                )}
                {categoryMenuItems}
              </TextField>
            </EntityEditFieldRow>

            <EntityEditFieldRow>
              <TextField
                select
                label="Bank Account"
                value={editFormData.bank || ''}
                onChange={(e) => onEditFormChange('bank', e.target.value)}
                fullWidth
                required
              >
                {bankMenuItems}
              </TextField>

              <TextField
                select
                label="Card (Optional)"
                value={editFormData.card ?? 0}
                onChange={(e) => onEditFormChange('card', Number(e.target.value))}
                fullWidth
              >
                <MenuItem value={0}>Direct Account (No Card)</MenuItem>
                {cardMenuItems}
              </TextField>
            </EntityEditFieldRow>

            <TextField
              select
              label="Recurrence Schedule"
              value={editFormData.scheduler ?? 0}
              onChange={(e) => onEditFormChange('scheduler', Number(e.target.value))}
              fullWidth
            >
              <MenuItem value={0}>No Recurrence (One-Time)</MenuItem>
              {schedulerMenuItems}
            </TextField>
          </>
        )}
      </EntityEditModal>

      <EntityDeleteModal
        open={deleteModalOpen}
        onClose={onCloseDeleteModal}
        onConfirm={onConfirmDelete}
        title={t('Transactions.deleteTransaction')}
        entityLabel="Transaction"
        entityName={deletingTransaction?.name || ''}
        entityMeta={
          deletingTransaction
            ? [
                deletingTransaction.situation,
                `R$ ${formatTransactionAmount(deletingTransaction.amount)}`,
              ]
                .filter(Boolean)
                .join(' • ')
            : ''
        }
        description={t('Transactions.deleteDescription')}
        submitting={deleteSubmitting}
        feedback={deleteFeedback}
      />
    </TransactionsWrapper>
  );
};

export default TransactionsView;
