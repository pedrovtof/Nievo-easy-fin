import React from 'react';
import { IconButton, Button, Box } from '@mui/material';
import NotificationsIcon from '@mui/icons-material/Notifications';
import AddIcon from '@mui/icons-material/Add';
import LogoutIcon from '@mui/icons-material/Logout';
import {
  HeaderContainer,
  TitleBox,
  GreetingTitle,
  GreetingSubtitle,
  StatusChip,
  ActionBox,
  NotificationIconButton,
  NotificationBadge,
} from './styles';
import { useText } from '../../hooks/useText';

/**
 * Header View Template
 * Pure presentation layer rendering personalized greeting, account status badge, and quick actions
 * with WCAG AA+ contrast across Light (Ethos Clarity) and Dark (Nocturnal Calm) themes.
 *
 * @param {Object} props - Properties passed from the Header controller.
 * @param {string} props.userName - Authenticated user display name.
 * @param {string} props.userStatus - Account status label (e.g., "ACTIVE").
 * @param {string} props.dateString - Formatted current date string.
 * @param {Function} props.onNewTransaction - Callback invoked when the primary transaction button is clicked.
 * @param {Function} props.onNotifications - Callback invoked when the notifications icon is clicked.
 * @param {Function} props.onLogout - Callback invoked when the logout icon is clicked.
 * @returns {JSX.Element} The rendered Header visual layer.
 */
const HeaderView = ({ userName, userStatus, dateString, onNewTransaction, onNotifications, onLogout }) => {
  const { t } = useText();

  return (
    <HeaderContainer position="static" elevation={0}>
      <TitleBox>
        <Box display="flex" alignItems="center" gap={1.5} flexWrap="wrap">
          <GreetingTitle variant="h3">
            Good morning, {userName}
          </GreetingTitle>
          {userStatus && (
            <StatusChip label={userStatus} size="small" />
          )}
        </Box>
        <GreetingSubtitle variant="subtitle1">
          Here&apos;s your financial overview for {dateString}
        </GreetingSubtitle>
      </TitleBox>
      <ActionBox>
        <NotificationIconButton
          onClick={onNotifications}
          aria-label="Notifications"
          title="Notifications"
        >
          <NotificationsIcon />
          <NotificationBadge />
        </NotificationIconButton>
        <IconButton onClick={onLogout} color="error" title="Logout" aria-label="Logout">
          <LogoutIcon />
        </IconButton>
        <Button
          variant="contained"
          color="primary"
          startIcon={<AddIcon />}
          onClick={onNewTransaction}
        >
          {t('Transactions.addTransaction')}
        </Button>
      </ActionBox>
    </HeaderContainer>
  );
};

export default HeaderView;
