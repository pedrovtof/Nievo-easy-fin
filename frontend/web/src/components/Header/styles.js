import { styled } from '@mui/material/styles';
import { AppBar, Box, Chip, IconButton, Typography } from '@mui/material';
import { resolveHeaderThemeStyles } from './helpers';

/**
 * Sticky frosted glass application header container adapting smoothly between
 * Ethos Clarity (light) and Nocturnal Calm (dark) surfaces without elevation washout.
 */
export const HeaderContainer = styled(AppBar)(({ theme }) => {
  const tokens = resolveHeaderThemeStyles(theme);

  return {
    backgroundColor: tokens.backgroundColor,
    backdropFilter: tokens.backdropFilter,
    backgroundImage: tokens.backgroundImage,
    boxShadow: 'none',
    borderBottom: tokens.borderBottom,
    padding: theme.spacing(3, 4),
    display: 'flex',
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    position: 'sticky',
    top: 0,
    zIndex: 10,
    color: theme.palette.text.primary,
  };
});

/**
 * Left-aligned vertical stack containing the personalized greeting, status badge, and date subtitle.
 */
export const TitleBox = styled(Box)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(0.5),
}));

/**
 * High-contrast personalized greeting heading styled with theme primary text tokens.
 */
export const GreetingTitle = styled(Typography)(({ theme }) => {
  const tokens = resolveHeaderThemeStyles(theme);

  return {
    color: tokens.greetingColor,
  };
});

/**
 * Secondary financial overview date subtitle styled with theme secondary text tokens.
 */
export const GreetingSubtitle = styled(Typography)(({ theme }) => {
  const tokens = resolveHeaderThemeStyles(theme);

  return {
    color: tokens.subtitleColor,
  };
});

/**
 * Account status badge chip with elevated tonal contrast in dark mode and clean surface tint in light mode.
 */
export const StatusChip = styled(Chip)(({ theme }) => {
  const tokens = resolveHeaderThemeStyles(theme);

  return {
    backgroundColor: tokens.chipBackground,
    color: tokens.chipColor,
    border: tokens.chipBorder,
    fontWeight: 600,
    fontSize: '0.7rem',
    letterSpacing: 0.5,
    textTransform: 'uppercase',
  };
});

/**
 * Right-aligned container for header notifications, logout, and primary transaction CTA actions.
 */
export const ActionBox = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  gap: theme.spacing(2),
}));

/**
 * Theme-aware notification icon button with tonal hover feedback and anchor positioning for the status dot.
 */
export const NotificationIconButton = styled(IconButton)(({ theme }) => {
  const tokens = resolveHeaderThemeStyles(theme);

  return {
    position: 'relative',
    color: tokens.notificationIconColor,
    transition: 'background-color 0.2s ease, color 0.2s ease',
    '&:hover': {
      backgroundColor: tokens.notificationHoverBackground,
      color: theme.palette.text.primary,
    },
  };
});

/**
 * Unread notification indicator dot separated cleanly from the bell icon via a surface-matched ring.
 */
export const NotificationBadge = styled('span')(({ theme }) => {
  const tokens = resolveHeaderThemeStyles(theme);

  return {
    position: 'absolute',
    top: 8,
    right: 8,
    width: 8,
    height: 8,
    backgroundColor: theme.palette.error.main,
    borderRadius: '50%',
    boxShadow: `0 0 0 2px ${tokens.badgeRingColor}`,
  };
});
