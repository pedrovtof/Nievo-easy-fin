import React, { memo, useCallback, useId } from 'react';
import { useText } from '../../hooks/useText';
import EntityDeleteModalView from './View';

/**
 * EntityDeleteModal Controller
 * Reusable removal/cancellation confirmation dialog aligned with "The Silent Navigator"
 * design system. Normalizes localized labels, skips Dialog tree mounting while closed,
 * explains entity-specific cascade rules above the CANCEL and CONFIRM actions, and blocks
 * accidental dismissal during submission.
 *
 * @param {Object} props - Modal configuration properties.
 * @param {boolean} [props.open=false] - Controls whether the confirmation modal is open.
 * @param {string} [props.title] - Optional override for the modal header title.
 * @param {string} [props.entityLabel=''] - Entity type badge rendered in the header.
 * @param {string} [props.entityName=''] - Primary name/nickname of the item being removed.
 * @param {string} [props.entityMeta=''] - Additional read-only metadata for the item.
 * @param {string} [props.impactHeading] - Optional override for the explanation section heading.
 * @param {string} [props.description=''] - Explanation text describing what will happen upon confirmation.
 * @param {Object|null} [props.feedback=null] - Optional inline alert feedback ({ type, message }).
 * @param {boolean} [props.submitting=false] - Indicates an active removal request.
 * @param {string} [props.cancelLabel] - Optional override for the CANCEL button text.
 * @param {string} [props.confirmLabel] - Optional override for the CONFIRM button text.
 * @param {string} [props.confirmingLabel] - Optional override for the submitting state text.
 * @param {Function} [props.onClose] - Callback invoked to cancel and close the modal.
 * @param {Function} [props.onConfirm] - Callback invoked when the user clicks CONFIRM.
 * @returns {JSX.Element|null} The rendered EntityDeleteModal component, or null while closed.
 */
const EntityDeleteModal = memo(({
  open = false,
  title,
  entityLabel = '',
  entityName = '',
  entityMeta = '',
  impactHeading,
  description = '',
  feedback = null,
  submitting = false,
  cancelLabel,
  confirmLabel,
  confirmingLabel,
  onClose,
  onConfirm,
}) => {
  const { t } = useText();
  const titleId = useId();
  const descriptionId = useId();

  const handleClose = useCallback(() => {
    if (submitting) return;
    if (typeof onClose === 'function') {
      onClose();
    }
  }, [submitting, onClose]);

  const handleConfirm = useCallback(() => {
    if (submitting) return;
    if (typeof onConfirm === 'function') {
      onConfirm();
    }
  }, [submitting, onConfirm]);

  if (!open) {
    return null;
  }

  return (
    <EntityDeleteModalView
      open={open}
      titleId={titleId}
      descriptionId={descriptionId}
      title={title || t('EntityDeleteModal.title')}
      entityLabel={entityLabel}
      entityName={entityName}
      entityMeta={entityMeta}
      impactHeading={impactHeading || t('EntityDeleteModal.impactHeading')}
      description={description}
      closeAriaLabel={t('EntityDeleteModal.closeAriaLabel')}
      feedback={feedback}
      submitting={submitting}
      cancelLabel={cancelLabel || t('EntityDeleteModal.cancel')}
      confirmLabel={confirmLabel || t('EntityDeleteModal.confirm')}
      confirmingLabel={confirmingLabel || t('EntityDeleteModal.confirming')}
      onClose={handleClose}
      onConfirm={handleConfirm}
    />
  );
});

EntityDeleteModal.displayName = 'EntityDeleteModal';

export default EntityDeleteModal;
