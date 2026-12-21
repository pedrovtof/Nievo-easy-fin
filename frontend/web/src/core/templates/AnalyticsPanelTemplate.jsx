import React from 'react';
import { Alert, Box, Button, CircularProgress, Typography } from '@mui/material';
import RefreshIcon from '@mui/icons-material/Refresh';

/**
 * Reusable Stitch-aligned editorial analytics panel template supporting dual Light (Ethos Clarity)
 * and Dark (Nocturnal Calm) surfaces, optional header actions/toolbars, and standardized
 * loading, error (with retry), empty, and content states.
 *
 * @param {Object} props - Template properties.
 * @param {string} [props.title] - Panel heading text.
 * @param {string} [props.subtitle] - Supporting metadata caption.
 * @param {React.ReactNode} [props.headerAction] - Optional right-aligned header control slot.
 * @param {React.ReactNode} [props.toolbar] - Optional filter/control bar rendered below the header.
 * @param {boolean} [props.loading=false] - Whether panel data is currently loading.
 * @param {string} [props.loadingLabel=''] - Accessible loading status label.
 * @param {string|null} [props.error=null] - Error message when panel request failed.
 * @param {Function} [props.onRetry] - Optional callback triggered when clicking the retry CTA.
 * @param {string} [props.retryLabel=''] - Localized label for the retry button.
 * @param {boolean} [props.empty=false] - Whether the loaded dataset is empty.
 * @param {string} [props.emptyMessage=''] - Localized message displayed when empty.
 * @param {React.ReactNode} [props.footer] - Optional footer slot (e.g., pagination bar).
 * @param {React.ReactNode} [props.children] - Main visual content rendered when loaded and non-empty.
 * @param {string} [props.ariaLabel] - Accessible region label.
 * @param {string} [props.testId='analytics-panel'] - Root `data-testid` identifier.
 * @returns {JSX.Element} The rendered panel container.
 */
export default function AnalyticsPanelTemplate({
  title,
  subtitle,
  headerAction,
  toolbar,
  loading = false,
  loadingLabel = '',
  error = null,
  onRetry,
  retryLabel = '',
  empty = false,
  emptyMessage = '',
  footer,
  children,
  ariaLabel,
  testId = 'analytics-panel',
}) {
  return (
    <Box
      component="section"
      role="region"
      aria-label={ariaLabel || title}
      data-testid={testId}
      sx={(theme) => {
        const isDark = theme.palette.mode === 'dark';
        const analytics = theme.palette.analytics || {};
        return {
          display: 'flex',
          flexDirection: 'column',
          gap: 2.5,
          p: { xs: 2.5, md: 3 },
          borderRadius: 3,
          backgroundColor: isDark
            ? analytics.cardElevated || theme.palette.background.paper
            : theme.palette.background.paper,
          border: isDark
            ? `1px solid ${analytics.ghostBorder || 'rgba(143, 160, 184, 0.14)'}`
            : 'none',
          boxShadow: isDark
            ? 'none'
            : analytics.ambientShadow || '0px 24px 48px rgba(45, 52, 53, 0.06)',
          height: '100%',
        };
      }}
    >
      {(title || subtitle || headerAction) && (
        <Box
          display="flex"
          justifyContent="space-between"
          alignItems={{ xs: 'flex-start', sm: 'center' }}
          flexWrap="wrap"
          gap={2}
        >
          <Box minWidth={0}>
            {title && (
              <Typography
                variant="h6"
                sx={{
                  fontFamily: '"Manrope", sans-serif',
                  fontWeight: 700,
                  color: 'text.primary',
                  lineHeight: 1.25,
                }}
              >
                {title}
              </Typography>
            )}
            {subtitle && (
              <Typography variant="body2" color="text.secondary" sx={{ mt: 0.5 }}>
                {subtitle}
              </Typography>
            )}
          </Box>
          {headerAction && (
            <Box display="flex" alignItems="center" gap={1} flexWrap="wrap">
              {headerAction}
            </Box>
          )}
        </Box>
      )}

      {toolbar && <div data-testid={`${testId}-toolbar`}>{toolbar}</div>}

      {loading ? (
        <Box
          data-testid={`${testId}-loading`}
          role="status"
          aria-live="polite"
          display="flex"
          flexDirection="column"
          alignItems="center"
          justifyContent="center"
          gap={1.5}
          py={5}
        >
          <CircularProgress size={30} />
          {loadingLabel && (
            <Typography variant="body2" color="text.secondary">
              {loadingLabel}
            </Typography>
          )}
        </Box>
      ) : error ? (
        <Box data-testid={`${testId}-error`}>
          <Alert
            severity="error"
            action={
              typeof onRetry === 'function' ? (
                <Button
                  color="inherit"
                  size="small"
                  startIcon={<RefreshIcon fontSize="small" />}
                  onClick={onRetry}
                  data-testid={`${testId}-retry`}
                >
                  {retryLabel}
                </Button>
              ) : null
            }
          >
            {error}
          </Alert>
        </Box>
      ) : empty ? (
        <Box
          data-testid={`${testId}-empty`}
          sx={(theme) => ({
            p: 3.5,
            borderRadius: 2.5,
            textAlign: 'center',
            backgroundColor:
              theme.palette.mode === 'dark'
                ? theme.palette.analytics?.surfaceSubtle || theme.palette.surface?.main
                : theme.palette.analytics?.surfaceSubtle || theme.palette.surface?.main,
          })}
        >
          <Typography variant="body2" color="text.secondary">
            {emptyMessage}
          </Typography>
        </Box>
      ) : (
        <Box sx={{ flex: 1, display: 'flex', flexDirection: 'column', gap: 2 }}>
          {children}
        </Box>
      )}

      {footer && <div data-testid={`${testId}-footer`}>{footer}</div>}
    </Box>
  );
}
