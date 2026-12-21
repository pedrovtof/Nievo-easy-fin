import React, { memo } from 'react';
import { Alert, Box, Button, MenuItem, TextField, Typography } from '@mui/material';
import FilterAltOutlinedIcon from '@mui/icons-material/FilterAltOutlined';
import RestartAltIcon from '@mui/icons-material/RestartAlt';
import { FilterBarSurface } from '../../styles';
import { BALANCE_PAGE_SIZE_OPTIONS, BALANCE_PRESET_KEYS } from '../../helpers';

/**
 * Filter bar controlling `GET /api/public/v1/payment/summary-balance` query parameters:
 * quick window presets (`7d`, `30d`, `90d`, `365d`), inclusive `from_date` / `to_date` pickers,
 * `page_size` selector, and client-side validation alerts matching backend rules.
 *
 * @param {Object} props - Component properties.
 * @param {Object} props.copy - Localized copy slice from `content.DASHBOARD.FILTERS`.
 * @param {Object} props.commonCopy - Localized copy slice from `content.COMMON`.
 * @param {Object} props.draftFilters - Current editable balance filter values.
 * @param {string} props.activePreset - Currently selected preset key or `"custom"`.
 * @param {string|null} props.validationError - Localized validation error message if invalid.
 * @param {boolean} props.loading - Disables submit while loading.
 * @param {(presetKey: string) => void} props.onSelectPreset - Quick preset selection callback.
 * @param {(field: string, value: string|number) => void} props.onFieldChange - Input change callback.
 * @param {(event: React.FormEvent) => void} props.onApply - Form submit callback.
 * @param {() => void} props.onReset - Restores default 30-day window.
 * @returns {JSX.Element} The rendered balance filters bar section.
 */
const BalanceFiltersBar = memo(({
  copy = {},
  commonCopy = {},
  draftFilters,
  activePreset,
  validationError,
  loading = false,
  onSelectPreset,
  onFieldChange,
  onApply,
  onReset,
}) => {
  const presetsCopy = copy.presets || {};
  const actionsCopy = commonCopy.actions || {};

  return (
    <FilterBarSurface
      component="section"
      role="region"
      aria-label={copy.balanceSectionTitle}
      data-testid="dashboard-balance-filters-section"
    >
      <Box
        display="flex"
        justifyContent="space-between"
        alignItems="center"
        flexWrap="wrap"
        gap={1.5}
      >
        <Box display="flex" alignItems="center" gap={1}>
          <FilterAltOutlinedIcon fontSize="small" color="primary" />
          <Typography
            variant="subtitle1"
            sx={{ fontFamily: '"Manrope", sans-serif', fontWeight: 700, color: 'text.primary' }}
          >
            {copy.balanceSectionTitle}
          </Typography>
        </Box>

        <Box display="flex" alignItems="center" gap={1} flexWrap="wrap">
          {BALANCE_PRESET_KEYS.map((presetKey) => {
            const selected = activePreset === presetKey;
            return (
              <Button
                key={presetKey}
                size="small"
                variant={selected ? 'contained' : 'contained'}
                color={selected ? 'primary' : 'secondary'}
                onClick={() => onSelectPreset(presetKey)}
                disabled={loading}
                aria-pressed={selected}
                data-testid={`balance-preset-${presetKey}`}
                sx={{
                  px: 1.75,
                  py: 0.6,
                  fontSize: '0.78rem',
                  fontWeight: 600,
                }}
              >
                {presetsCopy[presetKey] || presetKey}
              </Button>
            );
          })}
        </Box>
      </Box>

      <Box
        component="form"
        onSubmit={onApply}
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: '1fr',
            sm: 'repeat(2, minmax(0, 1fr))',
            md: 'repeat(3, minmax(0, 1fr)) auto',
          },
          gap: 2,
          alignItems: 'center',
        }}
      >
        <TextField
          label={copy.fromDateLabel}
          type="date"
          size="small"
          value={draftFilters.from_date}
          onChange={(event) => onFieldChange('from_date', event.target.value)}
          InputLabelProps={{ shrink: true }}
          inputProps={{ 'data-testid': 'balance-from-date-input' }}
          fullWidth
        />

        <TextField
          label={copy.toDateLabel}
          type="date"
          size="small"
          value={draftFilters.to_date}
          onChange={(event) => onFieldChange('to_date', event.target.value)}
          InputLabelProps={{ shrink: true }}
          inputProps={{ 'data-testid': 'balance-to-date-input' }}
          fullWidth
        />

        <TextField
          select
          label={copy.pageSizeLabel}
          size="small"
          value={draftFilters.page_size}
          onChange={(event) => onFieldChange('page_size', Number(event.target.value))}
          SelectProps={{
            inputProps: { 'data-testid': 'balance-page-size-select' },
          }}
          fullWidth
        >
          {BALANCE_PAGE_SIZE_OPTIONS.map((size) => (
            <MenuItem key={size} value={size}>
              {size}
            </MenuItem>
          ))}
        </TextField>

        <Box display="flex" alignItems="center" gap={1} justifyContent={{ xs: 'flex-end', md: 'flex-start' }}>
          <Button
            type="submit"
            variant="contained"
            color="primary"
            disabled={loading}
            data-testid="balance-apply-filters-button"
            sx={{ px: 2.5, py: 1, fontWeight: 600 }}
          >
            {actionsCopy.apply}
          </Button>
          <Button
            type="button"
            variant="contained"
            color="secondary"
            startIcon={<RestartAltIcon fontSize="small" />}
            onClick={onReset}
            disabled={loading}
            data-testid="balance-reset-filters-button"
            sx={{ px: 2, py: 1, fontWeight: 600 }}
          >
            {actionsCopy.reset}
          </Button>
        </Box>
      </Box>

      {validationError && (
        <Alert severity="warning" data-testid="balance-validation-error">
          {validationError}
        </Alert>
      )}
    </FilterBarSurface>
  );
});

BalanceFiltersBar.displayName = 'BalanceFiltersBar';

export default BalanceFiltersBar;
