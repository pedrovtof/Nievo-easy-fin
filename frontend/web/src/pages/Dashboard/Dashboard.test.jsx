import React from 'react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fireEvent, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '../../core/test-utils/renderWithProviders';
import Dashboard from './index';
import * as dashboardApi from './api';

vi.mock('./api', () => ({
  getPaymentSummaryBalance: vi.fn(),
  getPaymentSummaryGoals: vi.fn(),
}));

const MOCK_BALANCE_RESPONSE = {
  status: 200,
  data: {
    success: true,
    code: [372],
    data: {
      page: 1,
      page_size: 15,
      records: 20,
      items: [
        {
          from_period: '2026-05-17',
          to_period: '2026-06-15',
          total_income: 5400.0,
          total_outcome: 481.25,
          total: 4918.75,
          details: [
            { '2026-06-15': { income: 0, outcome: 195.75, total: -195.75 } },
            { '2026-06-05': { income: 5400.0, outcome: 285.5, total: 5114.5 } },
          ],
        },
      ],
    },
  },
};

const MOCK_GOALS_RESPONSE = {
  status: 200,
  data: {
    success: true,
    code: [388],
    data: {
      page: 1,
      page_size: 6,
      records: 8,
      items: [
        {
          from_period: '2026-04',
          to_period: '2026-06',
          details: [
            {
              goal_name: 'Lazer Mensal',
              is_percent: false,
              goal_amount: 300,
              '2026-06': [
                { category_name: 'Jogos', transaction_amount_sum: -240.0 },
                { category_name: 'Streaming', transaction_amount_sum: -120.0 },
              ],
            },
            {
              goal_name: 'Reserva Percentual',
              is_percent: true,
              goal_amount: 20,
              '2026-06': [
                { category_name: 'Salário', transaction_amount_sum: 5400.0 },
              ],
            },
          ],
        },
      ],
    },
  },
};

const EMPTY_BALANCE_RESPONSE = {
  status: 200,
  data: {
    success: true,
    code: [372],
    data: { page: 1, page_size: 15, records: 0, items: [] },
  },
};

const EMPTY_GOALS_RESPONSE = {
  status: 200,
  data: {
    success: true,
    code: [388],
    data: { page: 1, page_size: 6, records: 0, items: [] },
  },
};

describe('Analytics Dashboard Page (summary-balance & summary-goals)', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    dashboardApi.getPaymentSummaryBalance.mockResolvedValue(MOCK_BALANCE_RESPONSE);
    dashboardApi.getPaymentSummaryGoals.mockResolvedValue(MOCK_GOALS_RESPONSE);
  });

  it('renders all sections, BRL KPIs, charts, daily breakdown, and goals cards in pt-br and light mode by default', async () => {
    renderWithProviders(<Dashboard />);

    const root = screen.getByTestId('dashboard-page-root');
    expect(root).toHaveAttribute('data-theme-mode', 'light');
    expect(document.documentElement.getAttribute('data-theme')).toBe('light');
    expect(document.documentElement.lang).toBe('pt-br');

    await waitFor(() => {
      expect(screen.getByTestId('kpi-value-net-balance')).toHaveTextContent('R$ 4.918,75');
    });

    expect(screen.getByTestId('dashboard-header-section')).toHaveTextContent(
      'Painel Analítico Financeiro'
    );
    expect(screen.getByTestId('dashboard-balance-filters-section')).toBeInTheDocument();
    expect(screen.getByTestId('dashboard-kpi-section')).toBeInTheDocument();
    expect(screen.getByTestId('kpi-value-total-income')).toHaveTextContent('+R$ 5.400,00');
    expect(screen.getByTestId('kpi-value-total-outcome')).toHaveTextContent('-R$ 481,25');

    expect(screen.getByTestId('dashboard-evolution-section')).toBeInTheDocument();
    expect(screen.getByTestId('evolution-axis-labels')).toBeInTheDocument();

    expect(screen.getByTestId('dashboard-allocation-section')).toBeInTheDocument();
    expect(screen.getByTestId('allocation-total-volume')).toHaveTextContent('R$ 5.760,00');

    expect(screen.getByTestId('dashboard-daily-section')).toBeInTheDocument();
    expect(screen.getByTestId('daily-row-2026-06-15')).toHaveTextContent('-R$ 195,75');
    expect(screen.getByTestId('daily-row-2026-06-05')).toHaveTextContent('+R$ 5.400,00');

    expect(screen.getByTestId('dashboard-goals-section')).toBeInTheDocument();
    expect(screen.getByTestId('goal-card-Lazer Mensal-0')).toHaveTextContent('Lazer Mensal');
    expect(screen.getByTestId('goal-over-limit-badge-Lazer Mensal-0')).toHaveTextContent(
      'ACIMA DO LIMITE'
    );
    expect(screen.getByTestId('goal-card-Reserva Percentual-1')).toHaveTextContent('20%');
  });

  it('switches dynamically between pt-br and en-us copy and toggles between light and dark themes', async () => {
    const user = userEvent.setup();
    renderWithProviders(<Dashboard />);

    await waitFor(() => {
      expect(screen.getByTestId('kpi-value-net-balance')).toBeInTheDocument();
    });

    await user.click(screen.getByTestId('locale-switch-en-us'));

    expect(document.documentElement.lang).toBe('en-us');
    expect(screen.getByTestId('dashboard-header-section')).toHaveTextContent(
      'Financial Analytics Dashboard'
    );
    expect(screen.getByTestId('dashboard-kpi-section')).toHaveTextContent('Net Balance');
    expect(screen.getByTestId('dashboard-goals-section')).toHaveTextContent('OVER LIMIT');

    await user.click(screen.getByTestId('dashboard-theme-toggle'));

    expect(screen.getByTestId('dashboard-page-root')).toHaveAttribute('data-theme-mode', 'dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');

    await user.click(screen.getByTestId('locale-switch-pt-br'));
    expect(screen.getByTestId('dashboard-header-section')).toHaveTextContent(
      'Painel Analítico Financeiro'
    );
  });

  it('renders cleanly when initialized directly in dark mode and en-us locale', async () => {
    renderWithProviders(<Dashboard />, { mode: 'dark', locale: 'en-us' });

    expect(screen.getByTestId('dashboard-page-root')).toHaveAttribute('data-theme-mode', 'dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    await waitFor(() => {
      expect(screen.getByTestId('dashboard-header-section')).toHaveTextContent(
        'Financial Analytics Dashboard'
      );
    });
  });

  it('applies balance presets, validates invalid date windows, and paginates daily balance records', async () => {
    const user = userEvent.setup();
    renderWithProviders(<Dashboard />);

    await waitFor(() => {
      expect(dashboardApi.getPaymentSummaryBalance).toHaveBeenCalledTimes(1);
    });

    await user.click(screen.getByTestId('balance-preset-7d'));
    await waitFor(() => {
      expect(dashboardApi.getPaymentSummaryBalance).toHaveBeenCalledTimes(2);
    });

    // Trigger client-side validation error (from_date > to_date)
    fireEvent.change(screen.getByTestId('balance-from-date-input'), {
      target: { value: '2026-07-01' },
    });
    fireEvent.change(screen.getByTestId('balance-to-date-input'), {
      target: { value: '2026-06-01' },
    });
    await user.click(screen.getByTestId('balance-apply-filters-button'));

    expect(screen.getByTestId('balance-validation-error')).toHaveTextContent(
      'A data inicial não pode ser posterior à data final.'
    );
    expect(dashboardApi.getPaymentSummaryBalance).toHaveBeenCalledTimes(2);

    // Trigger > 1 year validation error
    fireEvent.change(screen.getByTestId('balance-from-date-input'), {
      target: { value: '2024-01-01' },
    });
    fireEvent.change(screen.getByTestId('balance-to-date-input'), {
      target: { value: '2026-06-01' },
    });
    await user.click(screen.getByTestId('balance-apply-filters-button'));
    expect(screen.getByTestId('balance-validation-error')).toHaveTextContent('1 ano');

    // Paginate to page 2
    await user.click(screen.getByTestId('balance-pagination-next'));
    await waitFor(() => {
      expect(dashboardApi.getPaymentSummaryBalance).toHaveBeenCalledTimes(3);
    });
    expect(dashboardApi.getPaymentSummaryBalance.mock.calls[2][0].page).toBe(2);
  });

  it('applies goals status/situation filters, validates period bounds, and paginates goals', async () => {
    const user = userEvent.setup();
    renderWithProviders(<Dashboard />);

    await waitFor(() => {
      expect(dashboardApi.getPaymentSummaryGoals).toHaveBeenCalledTimes(1);
    });

    // Invalid > 12 months range
    fireEvent.change(screen.getByTestId('goals-start-period-input'), {
      target: { value: '2025-05' },
    });
    fireEvent.change(screen.getByTestId('goals-end-period-input'), {
      target: { value: '2026-06' },
    });
    await user.click(screen.getByTestId('goals-apply-filters-button'));

    expect(screen.getByTestId('goals-validation-error')).toHaveTextContent('12 meses');
    expect(dashboardApi.getPaymentSummaryGoals).toHaveBeenCalledTimes(1);

    // Valid period + optional status & situation filters
    const now = new Date();
    const currentMonth = `${now.getUTCFullYear()}-${String(now.getUTCMonth() + 1).padStart(2, '0')}`;
    fireEvent.change(screen.getByTestId('goals-start-period-input'), {
      target: { value: currentMonth },
    });
    fireEvent.change(screen.getByTestId('goals-end-period-input'), {
      target: { value: currentMonth },
    });

    const goalsSection = screen.getByTestId('dashboard-goals-section');
    const comboboxes = within(goalsSection).getAllByRole('combobox');
    // Select status = 1 (Efetivado)
    await user.click(comboboxes[0]);
    await user.click(await screen.findByRole('option', { name: 'Efetivado' }));
    // Select situation = 2 (Saída)
    await user.click(comboboxes[1]);
    await user.click(await screen.findByRole('option', { name: 'Saída' }));

    await user.click(screen.getByTestId('goals-apply-filters-button'));

    await waitFor(() => {
      expect(dashboardApi.getPaymentSummaryGoals).toHaveBeenCalledTimes(2);
    });

    expect(dashboardApi.getPaymentSummaryGoals.mock.calls[1][0]).toMatchObject({
      page: 1,
      start_period: currentMonth,
      end_period: currentMonth,
      transaction_status_id: 1,
      transaction_situation_id: 2,
    });

    // Paginate goals to page 2
    await user.click(screen.getByTestId('goals-pagination-next'));
    await waitFor(() => {
      expect(dashboardApi.getPaymentSummaryGoals).toHaveBeenCalledTimes(3);
    });
    expect(dashboardApi.getPaymentSummaryGoals.mock.calls[2][0].page).toBe(2);
  });

  it('displays dedicated empty states when summary-balance and summary-goals return no records', async () => {
    dashboardApi.getPaymentSummaryBalance.mockResolvedValueOnce(EMPTY_BALANCE_RESPONSE);
    dashboardApi.getPaymentSummaryGoals.mockResolvedValueOnce(EMPTY_GOALS_RESPONSE);

    renderWithProviders(<Dashboard />);

    await waitFor(() => {
      expect(screen.getByTestId('dashboard-daily-section-empty')).toBeInTheDocument();
      expect(screen.getByTestId('dashboard-goals-section-empty')).toBeInTheDocument();
    });

    expect(screen.getByTestId('dashboard-evolution-section-empty')).toBeInTheDocument();
    expect(screen.getByTestId('dashboard-allocation-section-empty')).toBeInTheDocument();
  });

  it('isolates endpoint failures and recovers cleanly via the Retry button', async () => {
    const user = userEvent.setup();
    dashboardApi.getPaymentSummaryBalance
      .mockRejectedValueOnce({
        response: { data: { error: true, messages: ['Analytics replica unavailable'] } },
      })
      .mockResolvedValueOnce(MOCK_BALANCE_RESPONSE);

    renderWithProviders(<Dashboard />);

    await waitFor(() => {
      expect(screen.getByTestId('dashboard-daily-section-error')).toHaveTextContent(
        'Analytics replica unavailable'
      );
    });

    // Goals section remains healthy even while balance failed
    expect(screen.getByTestId('goal-card-Lazer Mensal-0')).toBeInTheDocument();

    await user.click(screen.getByTestId('dashboard-daily-section-retry'));

    await waitFor(() => {
      expect(screen.getByTestId('daily-row-2026-06-15')).toBeInTheDocument();
    });
    expect(dashboardApi.getPaymentSummaryBalance).toHaveBeenCalledTimes(2);
  });
});
