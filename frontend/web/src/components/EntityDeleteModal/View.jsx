import React, { memo, useMemo } from 'react';
import { Alert, Box, CircularProgress, Typography } from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import WarningAmberRoundedIcon from '@mui/icons-material/WarningAmberRounded';
import {
  StyledDeleteDialog,
  DeleteModalHeader,
  WarningIconBadge,
  DeleteModalTitle,
  DeleteEntityTag,
  CloseIconButton,
  DeleteModalBody,
  TargetEntityBanner,
  ImpactNoticeBox,
  DeleteModalFooter,
  CancelActionButton,
  ConfirmActionButton,
} from './styles';

/**
 * Snappy fade transition timings shared across delete confirmation modal renders.
 */
const MODAL_TRANSITION_DURATION = { enter: 120, exit: 90 };

/**
 * EntityDeleteModal View Template
 * Pure presentation layer rendering a confirmation dialog with target entity summary,
 * explicit consequence explanation directly above the footer, inline error feedback,
 * and CANCEL / CONFIRM actions styled for Light and Dark modes.
 *
 * @param {Object} props - Properties passed from the EntityDeleteModal controller.
 * @param {boolean} [props.open=false] - Controls whether the modal is visible.
 * @param {string} props.titleId - DOM id bound to aria-labelledby for accessibility.
 * @param {string} props.descriptionId - DOM id bound to aria-describedby for accessibility.
 * @param {string} props.title - Modal heading text.
 * @param {string} [props.entityLabel=''] - Entity category pill (e.g., Bank, Card, Goal).
 * @param {string} [props.entityName=''] - Display name of the specific record being removed.
 * @param {string} [props.entityMeta=''] - Supporting metadata for the target record.
 * @param {string} props.impactHeading - Heading displayed inside the consequence explanation box.
 * @param {string} props.description - Detailed explanation of what will happen upon confirmation.
 * @param {string} props.closeAriaLabel - Accessible label for the close icon button.
 * @param {Object|null} [props.feedback=null] - Optional inline alert feedback ({ type, message }).
 * @param {boolean} [props.submitting=false] - Disables controls and shows loading state while removing.
 * @param {string} props.cancelLabel - Label rendered on the CANCEL button.
 * @param {string} props.confirmLabel - Label rendered on the CONFIRM button.
 * @param {string} props.confirmingLabel - Label rendered on the CONFIRM button during submission.
 * @param {Function} props.onClose - Callback invoked when the modal is dismissed or cancelled.
 * @param {Function} props.onConfirm - Callback invoked when the user confirms removal.
 * @returns {JSX.Element} The rendered EntityDeleteModal dialog.
 */
const EntityDeleteModalView = memo(({
  open = false,
  titleId,
  descriptionId,
  title,
  entityLabel = '',
  entityName = '',
  entityMeta = '',
  impactHeading,
  description,
  closeAriaLabel,
  feedback = null,
  submitting = false,
  cancelLabel,
  confirmLabel,
  confirmingLabel,
  onClose,
  onConfirm,
}) => {
  const paperProps = useMemo(
    () => ({
      role: 'dialog',
      'aria-modal': 'true',
      'aria-labelledby': titleId,
      'aria-describedby': descriptionId,
    }),
    [titleId, descriptionId]
  );

  return (
    <StyledDeleteDialog
      open={Boolean(open)}
      onClose={submitting ? undefined : onClose}
      aria-labelledby={titleId}
      aria-describedby={descriptionId}
      aria-modal="true"
      maxWidth={false}
      disableScrollLock
      transitionDuration={MODAL_TRANSITION_DURATION}
      PaperProps={paperProps}
    >
      <DeleteModalHeader>
        <Box display="flex" alignItems="flex-start" gap={1.75} minWidth={0}>
          <WarningIconBadge aria-hidden="true">
            <DeleteOutlineIcon fontSize="small" />
          </WarningIconBadge>
          <Box minWidth={0}>
            <DeleteModalTitle component="h2" id={titleId}>
              {title}
            </DeleteModalTitle>
            {entityLabel && <DeleteEntityTag>{entityLabel}</DeleteEntityTag>}
          </Box>
        </Box>
        <CloseIconButton
          type="button"
          aria-label={closeAriaLabel}
          onClick={onClose}
          disabled={submitting}
        >
          <CloseIcon sx={{ fontSize: 20 }} />
        </CloseIconButton>
      </DeleteModalHeader>

      <DeleteModalBody>
        {feedback && (
          <Alert severity={feedback.type || 'error'} sx={{ borderRadius: 2 }}>
            {feedback.message}
          </Alert>
        )}

        {entityName && (
          <TargetEntityBanner>
            <Typography
              variant="subtitle2"
              fontWeight={700}
              color="text.primary"
              sx={{ wordBreak: 'break-word' }}
            >
              {entityName}
            </Typography>
            {entityMeta && (
              <Typography
                variant="caption"
                color="text.secondary"
                sx={{ wordBreak: 'break-word' }}
              >
                {entityMeta}
              </Typography>
            )}
          </TargetEntityBanner>
        )}

        <ImpactNoticeBox id={descriptionId}>
          <WarningAmberRoundedIcon
            sx={{
              fontSize: 20,
              color: 'error.main',
              mt: 0.15,
              flexShrink: 0,
            }}
          />
          <Box minWidth={0}>
            <Typography
              sx={{
                fontFamily: '"Inter", sans-serif',
                fontSize: '0.75rem',
                fontWeight: 700,
                textTransform: 'uppercase',
                letterSpacing: '0.04em',
                color: 'error.main',
                mb: 0.5,
              }}
            >
              {impactHeading}
            </Typography>
            <Typography
              variant="body2"
              sx={{
                fontFamily: '"Inter", sans-serif',
                fontSize: '0.84rem',
                lineHeight: 1.55,
                color: 'text.primary',
              }}
            >
              {description}
            </Typography>
          </Box>
        </ImpactNoticeBox>
      </DeleteModalBody>

      <DeleteModalFooter>
        <CancelActionButton
          type="button"
          onClick={onClose}
          disabled={submitting}
        >
          {cancelLabel}
        </CancelActionButton>
        <ConfirmActionButton
          type="button"
          onClick={onConfirm}
          disabled={submitting}
        >
          {submitting ? (
            <Box display="inline-flex" alignItems="center" gap={1}>
              <CircularProgress size={14} color="inherit" />
              <span>{confirmingLabel}</span>
            </Box>
          ) : (
            confirmLabel
          )}
        </ConfirmActionButton>
      </DeleteModalFooter>
    </StyledDeleteDialog>
  );
});

EntityDeleteModalView.displayName = 'EntityDeleteModalView';

export default EntityDeleteModalView;
