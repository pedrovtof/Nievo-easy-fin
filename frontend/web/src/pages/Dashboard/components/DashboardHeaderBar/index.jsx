import React, { memo } from 'react';
import { Box, Button, Chip, IconButton, Tooltip, Typography } from '@mui/material';
import DarkModeOutlinedIcon from '@mui/icons-material/DarkModeOutlined';
import LightModeOutlinedIcon from '@mui/icons-material/LightModeOutlined';
import RefreshIcon from '@mui/icons-material/Refresh';
import TranslateIcon from '@mui/icons-material/Translate';
import { formatDisplayDate } from '../../helpers';

/**
 * Editorial header bar for the Analytics Dashboard exposing page heading, active balance window badge,
 * bilingual locale switcher (`pt-br` / `en-us`), light/dark theme toggle, and manual refresh trigger.
 *
 * @param {Object} props - Component properties.
 * @param {Object} props.copy - Localized copy slice from `content.DASHBOARD.HEADER`.
 * @param {Object} props.commonCopy - Localized copy slice from `content.COMMON`.
 * @param {string} props.locale - Active locale (`pt-br` or `en-us`).
 * @param {readonly string[]} props.supportedLocales - Available locale codes.
 * @param {(nextLocale: string) => void} props.onChangeLocale - Locale switch callback.
 * @param {'light'|'dark'} props.themeMode - Active theme mode.
 * @param {() => void} props.onToggleTheme - Dual theme toggle callback.
 * @param {string} props.fromDate - Active start date (`YYYY-MM-DD`).
 * @param {string} props.toDate - Active end date (`YYYY-MM-DD`).
 * @param {boolean} props.refreshing - Disables refresh button while endpoints load.
 * @param {() => void} props.onRefresh - Reloads both analytics endpoints.
 * @returns {JSX.Element} The rendered dashboard header section.
 */
const DashboardHeaderBar = memo(({
  copy = {},
  commonCopy = {},
  locale,
  supportedLocales = ['pt-br', 'en-us'],
  onChangeLocale,
  themeMode = 'light',
  onToggleTheme,
  fromDate,
  toDate,
  refreshing = false,
  onRefresh,
}) => {
  const isDark = themeMode === 'dark';
  const themeCopy = commonCopy.theme || {};
  const localesCopy = commonCopy.locales || {};
  const actionsCopy = commonCopy.actions || {};

  const periodLabel =
    fromDate && toDate
      ? `${copy.periodBadgePrefix || ''}: ${formatDisplayDate(fromDate, locale)} – ${formatDisplayDate(toDate, locale)}`
      : '';

  return (
    <Box
      component="section"
      data-testid="dashboard-header-section"
      sx={{
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: { xs: 'flex-start', md: 'flex-end' },
        flexWrap: 'wrap',
        gap: 2.5,
      }}
    >
      <Box maxWidth={680}>
        <Box display="flex" alignItems="center" gap={1.5} flexWrap="wrap" mb={0.75}>
          <Typography
            variant="h3"
            sx={{
              fontFamily: '"Manrope", sans-serif',
              fontWeight: 700,
              color: 'text.primary',
              letterSpacing: '-0.02em',
            }}
          >
            {copy.title}
          </Typography>
          {periodLabel && (
            <Chip
              size="small"
              label={periodLabel}
              data-testid="dashboard-period-badge"
              sx={(theme) => ({
                bgcolor:
                  theme.palette.mode === 'dark'
                    ? theme.palette.analytics?.essentialSoft || 'rgba(66, 153, 225, 0.16)'
                    : theme.palette.analytics?.essentialSoft || 'rgba(0, 99, 158, 0.12)',
                color:
                  theme.palette.mode === 'dark'
                    ? theme.palette.analytics?.essential || '#4299e1'
                    : theme.palette.analytics?.essential || '#00639e',
                fontWeight: 600,
              })}
            />
          )}
        </Box>
        <Typography variant="body1" color="text.secondary">
          {copy.subtitle}
        </Typography>
      </Box>

      <Box display="flex" alignItems="center" gap={1.25} flexWrap="wrap">
        <Box
          role="group"
          aria-label={commonCopy.localeLabel}
          sx={(theme) => ({
            display: 'inline-flex',
            alignItems: 'center',
            gap: 0.5,
            p: 0.5,
            borderRadius: 3,
            bgcolor: theme.palette.surface?.high,
          })}
        >
          <TranslateIcon sx={{ fontSize: 16, ml: 0.75, mr: 0.25, color: 'text.secondary' }} />
          {supportedLocales.map((loc) => {
            const active = locale === loc;
            return (
              <Button
                key={loc}
                size="small"
                variant={active ? 'contained' : 'text'}
                color="primary"
                onClick={() => onChangeLocale(loc)}
                aria-pressed={active}
                data-testid={`locale-switch-${loc}`}
                sx={{
                  minWidth: 56,
                  px: 1.25,
                  py: 0.4,
                  fontSize: '0.75rem',
                  fontWeight: 700,
                  borderRadius: 2.5,
                  color: active ? undefined : 'text.secondary',
                }}
              >
                {localesCopy[loc] || loc.toUpperCase()}
              </Button>
            );
          })}
        </Box>

        <Tooltip title={isDark ? themeCopy.switchToLight : themeCopy.switchToDark}>
          <Button
            size="small"
            variant="contained"
            color="secondary"
            onClick={onToggleTheme}
            startIcon={
              isDark ? (
                <LightModeOutlinedIcon fontSize="small" />
              ) : (
                <DarkModeOutlinedIcon fontSize="small" />
              )
            }
            aria-label={isDark ? themeCopy.switchToLight : themeCopy.switchToDark}
            data-testid="dashboard-theme-toggle"
            sx={{ px: 1.75, py: 0.85, fontWeight: 600 }}
          >
            {isDark ? themeCopy.darkLabel : themeCopy.lightLabel}
          </Button>
        </Tooltip>

        <Tooltip title={copy.refreshAria || actionsCopy.refresh}>
          <span>
            <IconButton
              onClick={onRefresh}
              disabled={refreshing}
              aria-label={copy.refreshAria || actionsCopy.refresh}
              data-testid="dashboard-refresh-button"
              sx={(theme) => ({
                bgcolor: theme.palette.surface?.high,
                color: theme.palette.text.primary,
                '&:hover': { bgcolor: theme.palette.surface?.highest },
              })}
            >
              <RefreshIcon fontSize="small" />
            </IconButton>
          </span>
        </Tooltip>
      </Box>
    </Box>
  );
});

DashboardHeaderBar.displayName = 'DashboardHeaderBar';

export default DashboardHeaderBar;
