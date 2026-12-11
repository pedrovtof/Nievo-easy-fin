import { styled } from '@mui/material/styles';
import { Box, Button, Dialog, IconButton, Typography } from '@mui/material';

/**
 * Styled MUI Dialog aligned with "The Silent Navigator" design system for removal confirmations.
 * Uses a fast translucent scrim instead of fullscreen backdrop-filter blur to prevent
 * GPU compositing stalls over the frosted Header, while isolating dialog paint/layout work
 * for both Light (Ethos Clarity) and Dark (Nocturnal Calm) themes without heavy opaque borders.
 */
export const StyledDeleteDialog = styled(Dialog)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    '& .MuiBackdrop-root': {
      backgroundColor: isDark ? 'rgba(15, 20, 26, 0.72)' : 'rgba(15, 23, 42, 0.45)',
    },
    '& .MuiDialog-paper': {
      width: '100%',
      maxWidth: 480,
      margin: theme.spacing(2),
      borderRadius: 16,
      overflow: 'hidden',
      contain: 'layout paint style',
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
 * Header container aligning the warning icon badge, editorial title, entity tag, and close button.
 */
export const DeleteModalHeader = styled(Box)(({ theme }) => ({
  padding: theme.spacing(3, 3, 2),
  display: 'flex',
  alignItems: 'flex-start',
  justifyContent: 'space-between',
  gap: theme.spacing(2),
}));

/**
 * Soft tonal badge holding the destructive action icon.
 */
export const WarningIconBadge = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    width: 44,
    height: 44,
    borderRadius: 12,
    flexShrink: 0,
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: isDark ? 'rgba(255, 180, 171, 0.14)' : '#ffdad6',
    color: isDark ? '#ffb4ab' : '#ba1a1a',
  };
});

/**
 * Primary dialog heading rendered in Manrope for editorial clarity.
 */
export const DeleteModalTitle = styled(Typography)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    fontFamily: '"Manrope", sans-serif',
    fontSize: '1.2rem',
    fontWeight: 700,
    lineHeight: 1.3,
    letterSpacing: '-0.02em',
    color: isDark ? '#dfe2ec' : '#2d3435',
  };
});

/**
 * Tonal pill identifying the type of entity targeted for removal.
 */
export const DeleteEntityTag = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    display: 'inline-flex',
    alignItems: 'center',
    marginTop: theme.spacing(0.75),
    padding: theme.spacing(0.25, 1.25),
    borderRadius: 9999,
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.6875rem',
    fontWeight: 600,
    letterSpacing: '0.03em',
    textTransform: 'uppercase',
    backgroundColor: isDark ? '#181D26' : '#f2f4f4',
    color: isDark ? '#c4c6cd' : '#596061',
  };
});

/**
 * Circular close button providing subtle tonal hover feedback.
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
 * Main modal body housing target item summary, API feedback alerts, and consequence notice.
 */
export const DeleteModalBody = styled(Box)(({ theme }) => ({
  padding: theme.spacing(0.5, 3, 2.5),
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(2),
}));

/**
 * Tonal card summarizing the specific entity record about to be removed or cancelled.
 */
export const TargetEntityBanner = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(1.75, 2),
    borderRadius: 12,
    backgroundColor: isDark ? '#181D26' : '#f2f4f4',
    display: 'flex',
    flexDirection: 'column',
    gap: theme.spacing(0.25),
  };
});

/**
 * Tonal explanation box rendered directly above the action buttons detailing cascade effects.
 */
export const ImpactNoticeBox = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(2),
    borderRadius: 12,
    display: 'flex',
    alignItems: 'flex-start',
    gap: theme.spacing(1.5),
    backgroundColor: isDark ? 'rgba(147, 0, 10, 0.24)' : 'rgba(255, 218, 214, 0.45)',
  };
});

/**
 * Tonal footer bar housing the CANCEL and CONFIRM action buttons.
 */
export const DeleteModalFooter = styled(Box)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    padding: theme.spacing(2.25, 3),
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'flex-end',
    gap: theme.spacing(1.25),
    backgroundColor: isDark ? '#1c2027' : 'rgba(242, 244, 244, 0.6)',
  };
});

/**
 * Secondary tonal CANCEL button matching the design system footer controls.
 */
export const CancelActionButton = styled(Button)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    borderRadius: 8,
    padding: theme.spacing(1, 2.25),
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.75rem',
    fontWeight: 700,
    letterSpacing: '0.04em',
    textTransform: 'uppercase',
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
 * High-contrast destructive CONFIRM button calibrated for Light and Dark modes.
 */
export const ConfirmActionButton = styled(Button)(({ theme }) => {
  const isDark = theme.palette.mode === 'dark';

  return {
    borderRadius: 8,
    padding: theme.spacing(1, 2.5),
    fontFamily: '"Inter", sans-serif',
    fontSize: '0.75rem',
    fontWeight: 700,
    letterSpacing: '0.04em',
    textTransform: 'uppercase',
    boxShadow: 'none',
    backgroundColor: isDark ? '#ffb4ab' : '#ba1a1a',
    color: isDark ? '#690005' : '#ffffff',
    '&:hover': {
      boxShadow: 'none',
      backgroundColor: isDark ? '#ffc9c2' : '#93000a',
    },
    '&.Mui-disabled': {
      opacity: 0.6,
      backgroundColor: isDark ? '#ffb4ab' : '#ba1a1a',
      color: isDark ? '#690005' : '#ffffff',
    },
  };
});
