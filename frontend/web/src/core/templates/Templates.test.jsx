import React from 'react';
import { describe, expect, it, vi } from 'vitest';
import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '../test-utils/renderWithProviders';
import MetricSummaryGridTemplate from './MetricSummaryGridTemplate';
import AnalyticsPanelTemplate from './AnalyticsPanelTemplate';
import PaginationBarTemplate from './PaginationBarTemplate';

describe('Core UI Templates', () => {
  it('MetricSummaryGridTemplate renders parameterized card slots and returns null when empty', () => {
    const { container, rerender } = renderWithProviders(
      <MetricSummaryGridTemplate
        items={[
          { id: 'balance', label: 'Saldo', value: 'R$ 1.000,00' },
          { id: 'income', label: 'Entradas', value: '+R$ 1.500,00' },
        ]}
        ariaLabel="Resumo de métricas"
        testId="sample-grid"
        renderItem={(item) => (
          <div>
            <span>{item.label}</span>
            <strong>{item.value}</strong>
          </div>
        )}
      />,
      { mode: 'light', locale: 'pt-br' }
    );

    expect(screen.getByTestId('sample-grid')).toBeInTheDocument();
    expect(screen.getByTestId('sample-grid-item-0')).toHaveTextContent('Saldo');
    expect(screen.getByTestId('sample-grid-item-1')).toHaveTextContent('+R$ 1.500,00');

    rerender(<MetricSummaryGridTemplate items={[]} testId="sample-grid" />);
    expect(container.querySelector('[data-testid="sample-grid"]')).toBeNull();
  });

  it('AnalyticsPanelTemplate handles loading, error with retry, empty, and loaded states across dark and light modes', async () => {
    const user = userEvent.setup();
    const onRetry = vi.fn();

    const { rerender } = renderWithProviders(
      <AnalyticsPanelTemplate
        title="Painel Teste"
        subtitle="Subtítulo analítico"
        loading
        loadingLabel="Carregando painel..."
        testId="test-panel"
      />,
      { mode: 'dark', locale: 'pt-br' }
    );

    expect(screen.getByTestId('test-panel')).toBeInTheDocument();
    expect(screen.getByTestId('test-panel-loading')).toHaveTextContent('Carregando painel...');

    rerender(
      <AnalyticsPanelTemplate
        title="Painel Teste"
        error="Falha temporária na API"
        onRetry={onRetry}
        retryLabel="Tentar novamente"
        testId="test-panel"
      />
    );

    expect(screen.getByTestId('test-panel-error')).toHaveTextContent('Falha temporária na API');
    await user.click(screen.getByTestId('test-panel-retry'));
    expect(onRetry).toHaveBeenCalledTimes(1);

    rerender(
      <AnalyticsPanelTemplate
        title="Painel Teste"
        empty
        emptyMessage="Nenhum registro encontrado"
        testId="test-panel"
      />
    );

    expect(screen.getByTestId('test-panel-empty')).toHaveTextContent('Nenhum registro encontrado');

    rerender(
      <AnalyticsPanelTemplate
        title="Painel Teste"
        footer={<span>Rodapé ativo</span>}
        testId="test-panel"
      >
        <div>Conteúdo principal</div>
      </AnalyticsPanelTemplate>
    );

    expect(screen.getByText('Conteúdo principal')).toBeInTheDocument();
    expect(screen.getByTestId('test-panel-footer')).toHaveTextContent('Rodapé ativo');
  });

  it('PaginationBarTemplate enforces page bounds and invokes navigation callbacks', async () => {
    const user = userEvent.setup();
    const onPageChange = vi.fn();
    const onPageSizeChange = vi.fn();

    const { rerender } = renderWithProviders(
      <PaginationBarTemplate
        page={1}
        pageSize={10}
        totalRecords={25}
        onPageChange={onPageChange}
        onPageSizeChange={onPageSizeChange}
        labels={{
          showing: 'Exibindo',
          of: 'de',
          records: 'registros',
          page: 'Página',
          previous: 'Anterior',
          next: 'Próxima',
          rowsPerPage: 'Por página',
        }}
        testId="sample-pagination"
      />
    );

    expect(screen.getByTestId('sample-pagination-summary')).toHaveTextContent(
      'Exibindo 1-10 de 25 registros'
    );
    expect(screen.getByTestId('sample-pagination-prev')).toBeDisabled();
    expect(screen.getByTestId('sample-pagination-next')).toBeEnabled();

    await user.click(screen.getByTestId('sample-pagination-next'));
    expect(onPageChange).toHaveBeenCalledWith(2);

    rerender(
      <PaginationBarTemplate
        page={3}
        pageSize={10}
        totalRecords={25}
        onPageChange={onPageChange}
        labels={{
          showing: 'Exibindo',
          of: 'de',
          records: 'registros',
          page: 'Página',
          previous: 'Anterior',
          next: 'Próxima',
        }}
        testId="sample-pagination"
      />
    );

    expect(screen.getByTestId('sample-pagination-next')).toBeDisabled();
    expect(screen.getByTestId('sample-pagination-prev')).toBeEnabled();
    await user.click(screen.getByTestId('sample-pagination-prev'));
    expect(onPageChange).toHaveBeenCalledWith(2);
  });
});
