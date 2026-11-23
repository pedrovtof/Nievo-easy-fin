import { styled } from '@mui/material/styles';
import { Alert } from '@mui/material';

/**
 * Styled MUI Alert for the reusable NotificationPopup component.
 * Follows The Silent Navigator design system with soft ambient elevation and rounded corners.
 */
export const NotificationAlert = styled(Alert)(({ theme }) => ({
  width: '100%',
  borderRadius: theme.shape.borderRadius,
  boxShadow: '0px 24px 48px rgba(45, 52, 53, 0.06)',
}));
