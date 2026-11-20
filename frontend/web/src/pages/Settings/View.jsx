import React from 'react';
import {
  Typography,
  Box,
  CircularProgress,
  TextField,
  Switch,
  Button,
  FormControlLabel,
  Alert,
  Snackbar,
} from '@mui/material';
import PersonIcon from '@mui/icons-material/Person';
import LockIcon from '@mui/icons-material/Lock';
import TuneIcon from '@mui/icons-material/Tune';
import SaveIcon from '@mui/icons-material/Save';
import { useText } from '../../hooks/useText';
import {
  SettingsContainer,
  SectionCard,
  SectionHeader,
  IconBadge,
} from './styles';

/**
 * Formats an integer or string phone number into a human-friendly representation.
 *
 * @param {number|string|null|undefined} phone - Raw phone value from User/details.
 * @returns {string} Formatted phone string or fallback message.
 */
export const formatUserPhone = (phone) => {
  if (phone === null || phone === undefined || String(phone).trim() === '') {
    return 'Not registered';
  }
  return String(phone);
};

/**
 * Settings View Template
 * Pure presentation component for displaying authenticated user details (name, email, phone, status)
 * and editing preferences in a stacked single-column layout under The Silent Navigator design system.
 *
 * @param {Object} props - Properties mapping state and handlers from the Controller.
 * @returns {JSX.Element} The rendered visual layer of the Settings page.
 */
const SettingsView = ({
  profile,
  toggles,
  loading,
  error,
  notification,
  onCloseNotification,
  globalDarkMode,
  onGlobalDarkModeToggle,
  onProfileChange,
  onToggleChange,
  onSave,
  onChangePassword,
}) => {
  const { t } = useText();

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

  if (!profile || !toggles) return null;

  return (
    <SettingsContainer>
      <Snackbar
        open={Boolean(notification?.open)}
        autoHideDuration={4000}
        onClose={onCloseNotification}
        anchorOrigin={{ vertical: 'top', horizontal: 'center' }}
      >
        <Alert
          onClose={onCloseNotification}
          severity={notification?.severity || 'success'}
          variant="filled"
          sx={{ width: '100%' }}
        >
          {notification?.message}
        </Alert>
      </Snackbar>

      <Box maxWidth={650}>
        <Typography variant="h2" color="primary">
          {t('Settings.title')}
        </Typography>
        <Typography variant="body1" color="secondary" mt={0.5}>
          Review your verified account details, security credentials, and personal preferences.
        </Typography>
      </Box>

      <Box display="flex" flexDirection="column" gap={4}>
        <SectionCard>
          <SectionHeader>
            <IconBadge>
              <PersonIcon />
            </IconBadge>
            <Box>
              <Typography variant="h6" color="primary" fontWeight="bold">
                User Details
              </Typography>
              <Typography variant="caption" color="secondary">
                Synchronized from your Nievo EasyFin profile
              </Typography>
            </Box>
          </SectionHeader>

          <Box display="flex" flexDirection="column" gap={3}>
            <TextField
              label="Full Name"
              value={profile.fullName}
              onChange={(e) => onProfileChange('fullName', e.target.value)}
              fullWidth
            />
            <TextField
              label="Email Address"
              type="email"
              value={profile.email}
              disabled
              InputProps={{ readOnly: true }}
              fullWidth
            />
            <TextField
              label="Phone Number"
              value={profile.phone ?? ''}
              onChange={(e) => onProfileChange('phone', e.target.value)}
              placeholder={formatUserPhone(profile.phone)}
              fullWidth
            />
          </Box>
        </SectionCard>

        <SectionCard>
          <SectionHeader>
            <IconBadge>
              <LockIcon />
            </IconBadge>
            <Box>
              <Typography variant="h6" color="primary" fontWeight="bold">
                Security
              </Typography>
              <Typography variant="caption" color="secondary">
                Manage authentication and account protection
              </Typography>
            </Box>
          </SectionHeader>
          <Box display="flex" justifyContent="space-between" alignItems="center">
            <Box>
              <Typography variant="body2" fontWeight="bold">
                Password
              </Typography>
              <Typography variant="caption" color="text.secondary">
                Protected with PBKDF2 cryptographic hashing
              </Typography>
            </Box>
            <Button variant="outlined" onClick={onChangePassword}>
              Change Password
            </Button>
          </Box>
        </SectionCard>

        <SectionCard>
          <SectionHeader>
            <IconBadge>
              <TuneIcon />
            </IconBadge>
            <Box>
              <Typography variant="h6" color="primary" fontWeight="bold">
                Preferences
              </Typography>
              <Typography variant="caption" color="secondary">
                Customize display theme and notification alerts
              </Typography>
            </Box>
          </SectionHeader>

          <Box display="flex" justifyContent="space-between" alignItems="center">
            <Typography variant="body2" fontWeight="bold">
              Dark Mode
            </Typography>
            <Switch checked={globalDarkMode} onChange={onGlobalDarkModeToggle} />
          </Box>

          <Box mt={1} display="flex" flexDirection="column" gap={1}>
            <Typography variant="body2" fontWeight="bold" mb={1}>
              Notifications
            </Typography>
            <FormControlLabel
              control={
                <Switch
                  checked={toggles.budgetWarnings}
                  onChange={() => onToggleChange('budgetWarnings')}
                />
              }
              label={<Typography variant="body2">Budget Limit Warnings</Typography>}
            />
          </Box>
        </SectionCard>

        <SectionCard sx={{ gap: 1 }}>
          <Button
            variant="contained"
            color="primary"
            startIcon={<SaveIcon />}
            fullWidth
            size="large"
            onClick={onSave}
          >
            Save Changes
          </Button>
          <Button variant="text" color="inherit" fullWidth size="large">
            Cancel
          </Button>
        </SectionCard>
      </Box>
    </SettingsContainer>
  );
};

export default SettingsView;
