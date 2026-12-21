import React from 'react';
import { Box, Button, MenuItem, Select, Typography } from '@mui/material';
import ChevronLeftIcon from '@mui/icons-material/ChevronLeft';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';

/**
 * Reusable pagination control bar template for server-paginated analytics endpoints.
 * Copy-agnostic and theme-aware across Light and Dark modes.
 *
 * @param {Object} props - Template properties.
 * @param {number} [props.page=1] - Current one-based page number.
 * @param {number} [props.pageSize=10] - Current number of records per page.
 * @param {number} [props.totalRecords=0] - Total distinct records reported by the backend.
 * @param {number[]} [props.pageSizeOptions=[5, 10, 15, 25, 50]] - Supported page sizes (capped at 50 per API).
 * @param {(nextPage: number) => void} props.onPageChange - Invoked when the user navigates to another page.
 * @param {(nextSize: number) => void} [props.onPageSizeChange] - Optional callback when changing page size.
 * @param {Object} [props.labels={}] - Localized labels ({ showing, of, records, page, previous, next, rowsPerPage }).
 * @param {boolean} [props.disabled=false] - Disables pagination controls while loading.
 * @param {string} [props.testId='pagination-bar'] - Root `data-testid` identifier.
 * @returns {JSX.Element} The rendered pagination bar.
 */
export default function PaginationBarTemplate({
  page = 1,
  pageSize = 10,
  totalRecords = 0,
  pageSizeOptions = [5, 10, 15, 25, 50],
  onPageChange,
  onPageSizeChange,
  labels = {},
  disabled = false,
  testId = 'pagination-bar',
}) {
  const safePageSize = Math.max(1, Number(pageSize) || 10);
  const safeTotal = Math.max(0, Number(totalRecords) || 0);
  const totalPages = Math.max(1, Math.ceil(safeTotal / safePageSize));
  const safePage = Math.min(Math.max(1, Number(page) || 1), totalPages);
  const startItem = safeTotal === 0 ? 0 : (safePage - 1) * safePageSize + 1;
  const endItem = Math.min(safeTotal, safePage * safePageSize);

  return (
    <Box
      data-testid={testId}
      sx={(theme) => ({
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        flexWrap: 'wrap',
        gap: 2,
        pt: 2,
        mt: 0.5,
        borderTop: `1px solid ${
          theme.palette.mode === 'dark'
            ? theme.palette.analytics?.ghostBorder || 'rgba(143, 160, 184, 0.14)'
            : 'rgba(172, 179, 180, 0.18)'
        }`,
      })}
    >
      <Typography
        variant="caption"
        color="text.secondary"
        data-testid={`${testId}-summary`}
        sx={{ fontVariantNumeric: 'tabular-nums' }}
      >
        {`${labels.showing || ''} ${startItem}-${endItem} ${labels.of || ''} ${safeTotal} ${labels.records || ''}`.trim()}
      </Typography>

      <Box display="flex" alignItems="center" gap={1.5} flexWrap="wrap">
        {typeof onPageSizeChange === 'function' && (
          <Box display="flex" alignItems="center" gap={1}>
            <Typography variant="caption" color="text.secondary">
              {labels.rowsPerPage}
            </Typography>
            <Select
              size="small"
              value={safePageSize}
              disabled={disabled}
              onChange={(event) => onPageSizeChange(Number(event.target.value))}
              inputProps={{
                'aria-label': labels.rowsPerPage,
                'data-testid': `${testId}-page-size`,
              }}
              sx={{
                minWidth: 72,
                borderRadius: 2,
                fontSize: '0.8125rem',
                '& .MuiSelect-select': { py: 0.5, px: 1.5 },
              }}
            >
              {pageSizeOptions.map((option) => (
                <MenuItem key={option} value={option}>
                  {option}
                </MenuItem>
              ))}
            </Select>
          </Box>
        )}

        <Box display="flex" alignItems="center" gap={1}>
          <Button
            size="small"
            variant="outlined"
            color="primary"
            disabled={disabled || safePage <= 1}
            startIcon={<ChevronLeftIcon fontSize="small" />}
            onClick={() => onPageChange(safePage - 1)}
            data-testid={`${testId}-prev`}
          >
            {labels.previous}
          </Button>
          <Typography
            variant="caption"
            color="text.primary"
            fontWeight={600}
            data-testid={`${testId}-indicator`}
            sx={{ fontVariantNumeric: 'tabular-nums', px: 0.5 }}
          >
            {`${labels.page || ''} ${safePage} ${labels.of || ''} ${totalPages}`.trim()}
          </Typography>
          <Button
            size="small"
            variant="outlined"
            color="primary"
            disabled={disabled || safePage >= totalPages}
            endIcon={<ChevronRightIcon fontSize="small" />}
            onClick={() => onPageChange(safePage + 1)}
            data-testid={`${testId}-next`}
          >
            {labels.next}
          </Button>
        </Box>
      </Box>
    </Box>
  );
}
