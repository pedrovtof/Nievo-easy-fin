import { coreApi } from '../../services/api';

/**
 * Fetches the public catalog of supported banking institutions.
 *
 * @param {Object} params - Pagination parameters ({ page, page_size }).
 * @returns {Promise<Object>} Axios response containing paginated banks.
 */
export const getCatalogBanks = (params = { page: 1, page_size: 20 }) => {
  return coreApi.get('/api/public/v1/Bank', { params });
};

/**
 * Fetches the bank accounts linked to the currently authenticated user.
 *
 * @returns {Promise<Object>} Axios response containing the user's linked bank accounts.
 */
export const getUserBanks = () => {
  return coreApi.get('/api/public/v1/User/banks');
};

/**
 * Links a new bank account from the catalog to the authenticated user's profile.
 *
 * @param {Object} data - Payload ({ nickname, bank_type, bank_name }).
 * @returns {Promise<Object>} Axios response confirming creation.
 */
export const createUserBank = (data) => {
  return coreApi.post('/api/public/v1/User/banks', data);
};

/**
 * Updates the nickname of a linked bank account for the authenticated user.
 *
 * @param {Object} data - Payload ({ bank_id, nickname }).
 * @returns {Promise<Object>} Axios response containing update confirmation code and message.
 */
export const updateUserBank = (data) => {
  return coreApi.put('/api/public/v1/User/banks', data);
};

/**
 * Removes (inactivates) an active user bank account by nickname, cascading inactivation
 * to linked cards and cancelling related payment transactions.
 *
 * @param {string} bankName - Nickname of the user bank account to remove.
 * @returns {Promise<Object>} Axios response containing removal confirmation code and message.
 */
export const deleteUserBank = (bankName) => {
  return coreApi.delete('/api/public/v1/User/banks', {
    params: { bank_name: bankName },
  });
};
