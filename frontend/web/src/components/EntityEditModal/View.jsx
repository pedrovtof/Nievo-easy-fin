import React, { memo, useMemo } from 'react';
import { Alert, Box, Typography } from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import {
  StyledEntityDialog,
  ModalHeader,
  ModalTitle,
  ModalSubtitle,
  CloseIconButton,
  EntitySwitcherSection,
  EntitySwitcherTrack,
  ModalBody,
  EntityEditToggleCardContainer,
  TertiarySwitch,
  ModalFooter,
  FooterActionsGroup,
  CancelButton,
  SaveButton,
  DeleteButton,
} from './styles';

/**
 * Snappy fade transition timings shared across edit modal renders without reallocating objects.
 */
const MODAL_TRANSITION_DURATION = { enter: 120, exit: 90 };

/**
 * Reusable tonal toggle card matching the Stitch Alert Threshold control design.
 *
 * @param {Object} props - Properties controlling the toggle card.
 * @param {React.ReactNode} [props.icon] - Leading icon rendered in the tertiary accent color.
 * @param {string} props.title - Primary label displayed beside the icon.
 * @param {string} [props.subtitle] - Supporting helper text shown below the title.
 * @param {boolean} props.checked - Controlled checked state of the switch.
 * @param {Function} props.onChange - Change handler receiving the switch event.
 * @param {boolean} [props.disabled=false] - Disables interaction when true.
 * @param {string} [props.ariaLabel] - Accessible label applied to the switch input.
 * @returns {JSX.Element} The rendered tonal toggle card.
 */
export const EntityEditToggleCard = memo(({
  icon,
  title,
  subtitle,
  checked = false,
  onChange,
  disabled = false,
  ariaLabel,
}) => (
  <EntityEditToggleCardContainer>
    <Box display="flex" alignItems="center" gap={1.5} minWidth={0}>
      {icon && (
        <Box
          sx={{
            color: 'tertiary.main',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            flexShrink: 0,
          }}
        >
          {icon}
        </Box>
      )}
      <Box minWidth={0}>
        <Typography
          sx={{
            fontSize: '0.75rem',
            fontWeight: 600,
            color: 'text.primary',
            lineHeight: 1.35,
          }}
        >
          {title}
        </Typography>
        {subtitle && (
          <Typography
            sx={{
              fontSize: '0.6875rem',
              color: 'text.secondary',
              lineHeight: 1.35,
            }}
          >
            {subtitle}
          </Typography>
        )}
      </Box>
    </Box>
    <TertiarySwitch
      checked={Boolean(checked)}
      onChange={onChange}
      disabled={disabled}
      inputProps={{ 'aria-label': ariaLabel || title }}
    />
  </EntityEditToggleCardContainer>
));

EntityEditToggleCard.displayName = 'EntityEditToggleCard';

/**
 * EntityEditModal View Template
 * Pure presentation layer implementing the Stitch "Entity Edit Modal Template" with
 * full Light (Ethos Clarity) and Dark (Nocturnal Calm) theme support.
 *
 * @param {Object} props - Properties passed from the EntityEditModal controller.
 * @param {boolean} [props.open=false] - Controls modal visibility.
 * @param {string} props.titleId - DOM id bound to aria-labelledby for accessibility.
 * @param {string} props.title - Main editorial modal title.
 * @param {string} [props.subtitle] - Contextual subtitle shown under the title.
 * @param {string} [props.entityLabel] - Active entity name displayed centered inside the tonal context bar.
 * @param {string} props.closeAriaLabel - Accessible label for the close icon button.
 * @param {string} props.entityTypeAriaLabel - Accessible label for the entity context bar.
 * @param {Object|null} [props.feedback=null] - Inline alert feedback object ({ type, message }).
 * @param {boolean} [props.submitting=false] - Disables submission and close actions while saving.
 * @param {string} props.cancelLabel - Label rendered on the Cancel button.
 * @param {string} props.saveLabel - Label rendered on the primary Save Changes button.
 * @param {string} props.savingLabel - Label rendered on the primary button while submitting.
 * @param {string} props.deleteLabel - Label rendered on the optional Delete button.
 * @param {Function} props.onClose - Callback fired when the user dismisses the modal.
 * @param {Function} props.onSubmit - Form submit callback.
 * @param {Function|null} [props.onDelete=null] - Optional delete handler; button is omitted when absent.
 * @param {React.ReactNode} props.children - Form inputs and custom sections rendered in the body.
 * @returns {JSX.Element} The rendered EntityEditModal dialog.
 */
const EntityEditModalView = memo(({
  open = false,
  titleId,
  title,
  subtitle,
  entityLabel,
  closeAriaLabel,
  entityTypeAriaLabel,
  feedback = null,
  submitting = false,
  cancelLabel,
  saveLabel,
  savingLabel,
  deleteLabel,
  onClose,
  onSubmit,
  onDelete = null,
  children,
}) => {
  const showDeleteButton = typeof onDelete === 'function';
  const paperProps = useMemo(
    () => ({
      role: 'dialog',
      'aria-modal': 'true',
      'aria-labelledby': titleId,
    }),
    [titleId]
  );

  return (
    <StyledEntityDialog
      open={Boolean(open)}
      onClose={submitting ? undefined : onClose}
      aria-labelledby={titleId}
      aria-modal="true"
      maxWidth={false}
      disableScrollLock
      transitionDuration={MODAL_TRANSITION_DURATION}
      PaperProps={paperProps}
    >
      <ModalHeader>
        <Box minWidth={0}>
          <ModalTitle component="h2" id={titleId}>
            {title}
          </ModalTitle>
          {subtitle && <ModalSubtitle>{subtitle}</ModalSubtitle>}
        </Box>
        <CloseIconButton
          type="button"
          aria-label={closeAriaLabel}
          onClick={onClose}
          disabled={submitting}
        >
          <CloseIcon sx={{ fontSize: 20 }} />
        </CloseIconButton>
      </ModalHeader>

      {entityLabel && (
        <EntitySwitcherSection>
          <EntitySwitcherTrack role="note" aria-label={entityTypeAriaLabel}>
            {entityLabel}
          </EntitySwitcherTrack>
        </EntitySwitcherSection>
      )}

      <form onSubmit={onSubmit} noValidate={false}>
        <ModalBody>
          {feedback && (
            <Alert severity={feedback.type || 'error'} sx={{ borderRadius: 2 }}>
              {feedback.message}
            </Alert>
          )}
          {children}
        </ModalBody>

        <ModalFooter hasDelete={showDeleteButton}>
          {showDeleteButton && (
            <DeleteButton
              type="button"
              startIcon={<DeleteOutlineIcon sx={{ fontSize: 16 }} />}
              onClick={onDelete}
              disabled={submitting}
            >
              {deleteLabel}
            </DeleteButton>
          )}

          <FooterActionsGroup>
            <CancelButton type="button" onClick={onClose} disabled={submitting}>
              {cancelLabel}
            </CancelButton>
            <SaveButton type="submit" disabled={submitting}>
              {submitting ? savingLabel : saveLabel}
            </SaveButton>
          </FooterActionsGroup>
        </ModalFooter>
      </form>
    </StyledEntityDialog>
  );
});

EntityEditModalView.displayName = 'EntityEditModalView';

export default EntityEditModalView;
