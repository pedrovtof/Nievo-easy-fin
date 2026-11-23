import React from 'react';
import NotificationPopupView, { DEFAULT_NOTIFICATION_TIMEOUT } from './View';

export { DEFAULT_NOTIFICATION_TIMEOUT };

/**
 * NotificationPopup Controller
 * Normalizes notification props (supporting either a consolidated `notification` state object
 * or individual `open`, `message`, and `severity` props) and renders the reusable popup
 * with a default timeout of 3500 ms (3.5 seconds).
 *
 * @param {Object} props - Component properties.
 * @param {Object} [props.notification] - Optional state object ({ open, message, severity }).
 * @param {boolean} [props.open] - Explicit open state override.
 * @param {string} [props.message] - Explicit message override.
 * @param {'success'|'error'|'warning'|'info'} [props.severity] - Explicit severity override.
 * @param {Function} [props.onClose] - Callback fired when the popup closes.
 * @param {number} [props.autoHideDuration=3500] - Auto-hide timeout in milliseconds (default 3500 ms).
 * @param {Object} [props.anchorOrigin] - Anchor origin position (default top-center).
 * @returns {JSX.Element} The rendered NotificationPopup component.
 */
const NotificationPopup = ({
  notification,
  open,
  message,
  severity,
  onClose,
  autoHideDuration = DEFAULT_NOTIFICATION_TIMEOUT,
  anchorOrigin = { vertical: 'top', horizontal: 'center' },
}) => {
  const resolvedOpen = open !== undefined ? open : Boolean(notification?.open);
  const resolvedMessage = message !== undefined ? message : notification?.message || '';
  const resolvedSeverity = severity || notification?.severity || 'success';

  return (
    <NotificationPopupView
      open={resolvedOpen}
      message={resolvedMessage}
      severity={resolvedSeverity}
      onClose={onClose}
      autoHideDuration={autoHideDuration}
      anchorOrigin={anchorOrigin}
    />
  );
};

export default NotificationPopup;
