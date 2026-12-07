import { styled } from '@mui/material/styles';
import { Box, Button, Dialog, IconButton, Switch, Typography } from '@mui/material';

/**
 * Styled MUI Dialog implementing the Stitch "Entity Edit Modal Template".
 * Applies glassmorphism backdrop blur and tonal elevation for both Light (Ethos Clarity)
 * and Dark (Nocturnal Calm) modes without heavy opaque borders.
 */
export const StyledEntityDialog = styled(Dialog)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    '& .MuiBackdrop-root': {
      backgroundColor: isDark ? 'rgba(15, 20, 26, 0.8)' : 'rgba(15, 23, 42, 0.4)',
      backdropFilter: isDark ? 'blur(12px)' : 'blur(4px)',
    },
    '& .MuiDialog-paper': {
      width: '100%',
      maxWidth: 520,
      margin: theme.spacing(2),
      borderRadius: 16,
      overflow: 'hidden',
      backgroundImage: 'none',
      backgroundColor: isDark ? '#283140' : '#ffffff',
      border: isDark ? '1px solid rgba(143, 160, 184, 0.14)' : 'none',
      boxShadow: isDark
        ? '0px 24px 48px rgba(0, 0, 0, 0.36)'
        : '0px 24px 48px rgba(45, 52, 53, 0.14)',
    },
  };
});

/**
 * Header container aligning the editorial title, subtitle, and circular close trigger.
 */
export const ModalHeader = styled(Box)(({ theme }) => ({
  padding: theme.spacing(3, 3, 2),
  display: 'flex',
  alignItems: 'flex-start',
  justifyContent: 'space-between',
  gap: theme.spacing(2),
}));

/**
 * Primary modal heading set in Manrope for editorial clarity.
 */
export const ModalTitle = styled(Typography)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    fontFamily: '"Manrope", sans-serif',
    fontSize: '1.25rem',
    fontWeight: 700,
    lineHeight: 1.3,
    letterSpacing: '-0.02em',
    color: isDark ? '#dfe2ec' : '#2d3435',
  };
});

/**
 * Muted editorial subtitle displayed directly under the modal title.
 */
export const ModalSubtitle = styled(Typography)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.75rem',
    lineHeight: 1.4,
    marginTop: theme.spacing(0.5),
    color: isDark ? '#c4c6cd' : '#596061',
  };
});

/**
 * Circular close button matching Stitch hover tonal feedback.
 */
export const CloseIconButton = styled(IconButton)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(0.75),
    borderRadius: 9999,
    color: isDark ? '#c4c6cd' : '#596061',
    transition: 'background-color 0.2s ease, color 0.2s ease',
    '&:hover': {
      color: isDark ? '#dfe2ec' : '#2d3435',
      backgroundColor: isDark ? 'rgba(143, 160, 184, 0.12)' : '#f2f4f4',
    },
  };
});

/**
 * Outer padding wrapper for the Entity Type segmented pill bar.
 */
export const EntitySwitcherSection = styled(Box)(({ theme }) => ({
  padding: theme.spacing(0, 3, 2.5),
}));

/**
 * Tonal segmented track housing the active entity indicator pill.
 */
export const EntitySwitcherTrack = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    display: 'grid',
    gridTemplateColumns: 'repeat(3, 1fr)',
    gap: theme.spacing(0.5),
    padding: theme.spacing(0.5),
    borderRadius: 12,
    backgroundColor: isDark ? '#181D26' : '#f2f4f4',
  };
});

/**
 * Elevated active pill highlighting the entity currently being edited.
 */
export const EntitySwitcherPill = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    gridColumn: 2,
    padding: theme.spacing(1, 1.5),
    borderRadius: 8,
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.75rem',
    fontWeight: 600,
    textAlign: 'center',
    userSelect: 'none',
    backgroundColor: isDark ? '#31353d' : '#ffffff',
    color: isDark ? '#dfe2ec' : '#2d3435',
    boxShadow: isDark
      ? '0px 1px 3px rgba(0, 0, 0, 0.28)'
      : '0px 1px 2px rgba(45, 52, 53, 0.08)',
  };
});

/**
 * Scrollable modal form body with Stitch tonal input styling for both Light and Dark modes.
 */
export const ModalBody = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(0.75, 3, 2),
    display: 'flex',
    flexDirection: 'column',
    gap: theme.spacing(2),
    maxHeight: '65vh',
    overflowY: 'auto',
    '& .MuiOutlinedInput-root': {
      borderRadius: 12,
      backgroundColor: isDark ? '#181D26' : '#f2f4f4',
      fontFamily: '"Inter", sans-serif',
      fontSize: '0.875rem',
      fontWeight: 500,
      color: isDark ? '#dfe2ec' : '#2d3435',
      transition: 'background-color 0.15s ease, box-shadow 0.15s ease',
      '& fieldset': {
        border: isDark ? '1px solid rgba(143, 160, 184, 0.12)' : 'none',
      },
      '&:hover fieldset': {
        border: isDark ? '1px solid rgba(143, 160, 184, 0.22)' : 'none',
      },
      '&.Mui-focused': {
        backgroundColor: isDark ? '#1f2632' : '#ffffff',
        boxShadow: isDark
          ? '0 0 0 2px rgba(66, 153, 225, 0.45)'
          : '0 0 0 2px rgba(0, 99, 158, 0.35)',
      },
      '&.Mui-focused fieldset': {
        border: isDark ? '1px solid rgba(66, 153, 225, 0.5)' : 'none',
      },
    },
    '& .MuiInputLabel-root': {
      fontFamily: '"Inter", sans-serif',
      fontSize: '0.8rem',
      fontWeight: 500,
      color: isDark ? '#c4c6cd' : '#596061',
    },
    '& .MuiInputLabel-root.Mui-focused': {
      color: isDark ? '#99cbff' : '#00639e',
    },
  };
});

/**
 * Responsive 2-column grid helper for paired inputs inside the edit modal.
 */
export const EntityEditFieldRow = styled(Box)(({ theme }) => ({
  display: 'grid',
  gridTemplateColumns: '1fr',
  gap: theme.spacing(2),
  [theme.breakpoints.up('sm')]: {
    gridTemplateColumns: '1fr 1fr',
  },
}));

/**
 * Tonal read-only context box for displaying non-editable metadata inside the edit modal.
 */
export const EntityEditContextBanner = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(1.75, 2),
    borderRadius: 12,
    backgroundColor: isDark ? '#181D26' : '#f2f4f4',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between',
    flexWrap: 'wrap',
    gap: theme.spacing(1.5),
  };
});

/**
 * Tonal toggle card matching Stitch's Alert Threshold control pattern.
 */
export const EntityEditToggleCardContainer = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(1.75),
    borderRadius: 12,
    backgroundColor: isDark ? '#181D26' : '#f2f4f4',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: theme.spacing(2),
  };
});

/**
 * Tertiary-accented switch styled after the Stitch toggle pill.
 */
export const TertiarySwitch = styled(Switch)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';
  const activeTrack = isDark ? '#4299E1' : '#00639e';
  const inactiveTrack = isDark ? '#31353d' : '#dde4e5';

  return {
    width: 44,
    height: 24,
    padding: 0,
    flexShrink: 0,
    '& .MuiSwitch-switchBase': {
      padding: 2,
      transitionDuration: '200ms',
      '&.Mui-checked': {
        transform: 'translateX(20px)',
        color: '#ffffff',
        '& + .MuiSwitch-track': {
          backgroundColor: activeTrack,
          opacity: 1,
          border: 0,
        },
      },
    },
    '& .MuiSwitch-thumb': {
      boxSizing: 'border-box',
      width: 20,
      height: 20,
      backgroundColor: '#ffffff',
      boxShadow: '0px 1px 2px rgba(45, 52, 53, 0.18)',
    },
    '& .MuiSwitch-track': {
      borderRadius: 9999,
      backgroundColor: inactiveTrack,
      opacity: 1,
    },
  };
});

/**
 * Tonal footer bar aligning optional destructive action on the left and Save/Cancel on the right.
 */
export const ModalFooter = styled(Box, {
  shouldForwardProp: (prop) => prop !== 'hasDelete',
})(({ theme, hasDelete }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(2.5, 3),
    marginTop: theme.spacing(1),
    display: 'flex',
    alignItems: 'center',
    justifyContent: hasDelete ? 'space-between' : 'flex-end',
    gap: theme.spacing(1.5),
    backgroundColor: isDark ? '#1c2027' : 'rgba(242, 244, 244, 0.6)',
  };
});

/**
 * Right-aligned group for Cancel and Save Changes actions.
 */
export const FooterActionsGroup = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  gap: theme.spacing(1.25),
}));

/**
 * Secondary tonal Cancel button matching Stitch footer specifications.
 */
export const CancelButton = styled(Button)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    borderRadius: 8,
    padding: theme.spacing(1, 2),
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.75rem',
    fontWeight: 600,
    textTransform: 'none',
    boxShadow: 'none',
    backgroundColor: isDark ? '#262a32' : '#e4e9ea',
    color: isDark ? '#f0f4f8' : '#2d3435',
    border: isDark ? '1px solid rgba(143, 160, 184, 0.14)' : 'none',
    '&:hover': {
      boxShadow: 'none',
      backgroundColor: isDark ? '#31353d' : '#dde4e5',
    },
  };
});

/**
 * High-contrast primary Save Changes button matching Ethos Clarity and Nocturnal Calm tokens.
 */
export const SaveButton = styled(Button)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    borderRadius: 8,
    padding: theme.spacing(1, 2.5),
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.75rem',
    fontWeight: 600,
    textTransform: 'none',
    boxShadow: 'none',
    backgroundColor: isDark ? '#8fa0b8' : '#2d3435',
    color: isDark ? '#11151c' : '#f6f7ff',
    '&:hover': {
      boxShadow: 'none',
      backgroundColor: isDark ? '#a3b3c9' : '#555f71',
    },
    '&.Mui-disabled': {
      opacity: 0.6,
      backgroundColor: isDark ? '#8fa0b8' : '#2d3435',
      color: isDark ? '#11151c' : '#f6f7ff',
    },
  };
});

/**
 * Optional destructive Delete button rendered exclusively when an onDelete handler is supplied.
 */
export const DeleteButton = styled(Button)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    borderRadius: 8,
    padding: theme.spacing(1, 1.5),
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.75rem',
    fontWeight: 600,
    textTransform: 'none',
    color: isDark ? '#ffb4ab' : '#9f403d',
    '&:hover': {
      backgroundColor: isDark ? 'rgba(255, 180, 171, 0.12)' : 'rgba(159, 64, 61, 0.1)',
    },
  };
});
