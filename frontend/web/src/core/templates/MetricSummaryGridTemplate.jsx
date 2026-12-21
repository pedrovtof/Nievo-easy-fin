import React from 'react';
import { Box } from '@mui/material';

/**
 * Reusable responsive grid template for rendering parameterized metric summary cards
 * or dynamic card slots under The Silent Navigator tonal spacing rules.
 *
 * @param {Object} props - Template properties.
 * @param {Array<Object|React.ReactNode>} [props.items=[]] - Metric descriptors or React nodes to render.
 * @param {(item: Object, index: number) => React.ReactNode} [props.renderItem] - Custom card slot renderer.
 * @param {Object} [props.columns] - Responsive column counts by MUI breakpoint.
 * @param {number} [props.gap=3] - MUI theme spacing multiplier between cards.
 * @param {string} [props.ariaLabel='Summary metrics'] - Accessible region label.
 * @param {string} [props.testId='metric-summary-grid'] - Root `data-testid` identifier.
 * @returns {JSX.Element|null} The rendered grid region, or null when no items are provided.
 */
export default function MetricSummaryGridTemplate({
  items = [],
  renderItem,
  columns = { xs: 1, sm: 2, md: 3 },
  gap = 3,
  ariaLabel = 'Summary metrics',
  testId = 'metric-summary-grid',
}) {
  if (!Array.isArray(items) || items.length === 0) {
    return null;
  }

  return (
    <Box
      component="section"
      role="region"
      aria-label={ariaLabel}
      data-testid={testId}
      sx={{
        display: 'grid',
        gridTemplateColumns: {
          xs: `repeat(${columns.xs ?? 1}, minmax(0, 1fr))`,
          sm: `repeat(${columns.sm ?? columns.xs ?? 1}, minmax(0, 1fr))`,
          md: `repeat(${columns.md ?? columns.sm ?? 3}, minmax(0, 1fr))`,
        },
        gap,
      }}
    >
      {items.map((item, index) => {
        const key = item && typeof item === 'object' && item.id ? item.id : `metric-${index}`;
        return (
          <div key={key} data-testid={`${testId}-item-${index}`}>
            {typeof renderItem === 'function' ? renderItem(item, index) : item}
          </div>
        );
      })}
    </Box>
  );
}
