import React from 'react';
import { Snackbar } from '@mui/material';
import { NotificationAlert } from './styles';

/**
 * Default auto-hide timeout in milliseconds (3.5 seconds) for reusable notification popups.
 */
export const DEFAULT_NOTIFICATION_TIMEOUT = 3500;

/**
 * NotificationPopup View Template
 * Reusable top-screen Snackbar and filled Alert popup component with a default
 * auto-hide duration of 3500 ms (3.5 seconds).
 *
 * @param {Object} props - Properties for configuring the popup notification.
 * @param {boolean} [props.open=false] - Controls whether the popup is visible.
 * @param {string} [props.message=''] - Feedback message displayed inside the alert.
 * @param {'success'|'error'|'warning'|'info'} [props.severity='success'] - Visual severity level.
 * @param {Function} [props.onClose] - Handler invoked when the popup requests to close.
 * @param {number} [props.autoHideDuration=3500] - Time in milliseconds before auto-dismissing (defaults to 3500 ms).
 * @param {Object} [props.anchorOrigin] - Snackbar anchor position (defaults to top-center).
 * @returns {JSX.Element} The rendered Snackbar alert popup.
 */
const NotificationPopupView = ({
  open = false,
  message = '',
  severity = 'success',
  onClose,
  autoHideDuration = DEFAULT_NOTIFICATION_TIMEOUT,
  anchorOrigin = { vertical: 'top', horizontal: 'center' },
}) => (
  <Snackbar
    open={Boolean(open)}
    autoHideDuration={autoHideDuration}
    onClose={onClose}
    anchorOrigin={anchorOrigin}
  >
    <NotificationAlert
      onClose={onClose}
      severity={severity}
      variant="filled"
    >
      {message}
    </NotificationAlert>
  </Snackbar>
);

export default NotificationPopupView;
