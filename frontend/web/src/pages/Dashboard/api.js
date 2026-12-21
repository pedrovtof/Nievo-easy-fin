import { analyticsApi } from '../../services/api';

/**
 * Fetches the authenticated user's paginated daily payment summary balance
 * from NievoEasyFin.Analytics.
 *
 * @param {Object} params - Strict query parameters ({ page, page_size, from_date, to_date }).
 * @returns {Promise<Object>} Axios response wrapping `ResponseApiSucess` + `ResponsePaginationBase`.
 */
export const getPaymentSummaryBalance = (params) => {
  return analyticsApi.get('/api/public/v1/payment/summary-balance', { params });
};

/**
 * Fetches the authenticated user's paginated monthly payment summary grouped by active goals
 * from NievoEasyFin.Analytics.
 *
 * @param {Object} params - Strict query parameters ({ page, page_size, start_period, end_period, transaction_status_id?, transaction_situation_id? }).
 * @returns {Promise<Object>} Axios response wrapping `ResponseApiSucess` + `ResponsePaginationBase`.
 */
export const getPaymentSummaryGoals = (params) => {
  return analyticsApi.get('/api/public/v1/payment/summary-goals', { params });
};
