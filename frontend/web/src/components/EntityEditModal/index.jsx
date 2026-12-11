import React, { memo, useCallback, useId } from 'react';
import { useText } from '../../hooks/useText';
import EntityEditModalView, { EntityEditToggleCard } from './View';
import { EntityEditFieldRow, EntityEditContextBanner } from './styles';

export { EntityEditFieldRow, EntityEditContextBanner, EntityEditToggleCard };

/**
 * EntityEditModal Controller
 * Reusable modal container aligned with the Stitch "Entity Edit Modal Template".
 * Normalizes localized labels, skips Dialog tree mounting while closed, prevents dismissal
 * during submission, and intentionally omits any Delete/Inactivate action unless an explicit
 * `onDelete` callback is provided.
 *
 * @param {Object} props - Modal configuration properties.
 * @param {boolean} [props.open=false] - Controls whether the modal is open.
 * @param {string} [props.title] - Optional override for the modal header title.
 * @param {string} [props.subtitle] - Contextual subtitle describing the update target.
 * @param {string} [props.entityLabel] - Active entity name displayed centered in the header context bar.
 * @param {Object|null} [props.feedback=null] - Optional inline alert feedback ({ type, message }).
 * @param {boolean} [props.submitting=false] - Indicates an active update request.
 * @param {string} [props.cancelLabel] - Optional override for the Cancel button text.
 * @param {string} [props.saveLabel] - Optional override for the Save Changes button text.
 * @param {string} [props.savingLabel] - Optional override for the submitting state text.
 * @param {string} [props.deleteLabel] - Optional override for the Delete button text.
 * @param {Function} [props.onClose] - Callback invoked to close the modal.
 * @param {Function} [props.onSubmit] - Callback invoked when the form is submitted.
 * @param {Function|null} [props.onDelete=null] - Optional delete callback; omitted by default.
 * @param {React.ReactNode} props.children - Form controls rendered inside the modal body.
 * @returns {JSX.Element|null} The rendered EntityEditModal component, or null while closed.
 */
const EntityEditModal = memo(({
  open = false,
  title,
  subtitle = '',
  entityLabel = '',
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
  const { t } = useText();
  const titleId = useId();

  const handleClose = useCallback(() => {
    if (submitting) return;
    if (typeof onClose === 'function') {
      onClose();
    }
  }, [submitting, onClose]);

  const handleSubmit = useCallback(
    (event) => {
      event.preventDefault();
      if (submitting) return;
      if (typeof onSubmit === 'function') {
        onSubmit(event);
      }
    },
    [submitting, onSubmit]
  );

  if (!open) {
    return null;
  }

  return (
    <EntityEditModalView
      open={open}
      titleId={titleId}
      title={title || t('EntityEditModal.title')}
      subtitle={subtitle}
      entityLabel={entityLabel}
      closeAriaLabel={t('EntityEditModal.closeAriaLabel')}
      entityTypeAriaLabel={t('EntityEditModal.entityTypeAriaLabel')}
      feedback={feedback}
      submitting={submitting}
      cancelLabel={cancelLabel || t('EntityEditModal.cancel')}
      saveLabel={saveLabel || t('EntityEditModal.saveChanges')}
      savingLabel={savingLabel || t('EntityEditModal.saving')}
      deleteLabel={deleteLabel || t('EntityEditModal.delete')}
      onClose={handleClose}
      onSubmit={handleSubmit}
      onDelete={onDelete}
    >
      {children}
    </EntityEditModalView>
  );
});

EntityEditModal.displayName = 'EntityEditModal';

export default EntityEditModal;
