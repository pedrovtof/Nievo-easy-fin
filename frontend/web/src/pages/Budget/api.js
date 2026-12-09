import { coreApi } from '../../services/api';

/**
 * Fetches paginated user financial goals and budgets.
 *
 * @param {Object} params - Query parameters ({ page, page_size, active }).
 * @returns {Promise<Object>} Axios response containing user goals.
 */
export const getUserGoals = (params = { page: 1, page_size: 20, active: true }) => {
  return coreApi.get('/api/public/v1/User/goal', { params });
};

/**
 * Creates a new financial goal or spending limit for the authenticated user.
 *
 * @param {Object} data - Payload ({ name, description, amount, is_percent, expire_at }).
 * @returns {Promise<Object>} Axios response confirming creation.
 */
export const createUserGoal = (data) => {
  return coreApi.post('/api/public/v1/User/goal', data);
};

/**
 * Partially updates an existing user financial goal.
 *
 * @param {Object} data - Partial payload ({ id, name?, description?, amount?, is_percent?, expire_at? }).
 * @returns {Promise<Object>} Axios response containing update confirmation code and message.
 */
export const updateUserGoal = (data) => {
  return coreApi.patch('/api/public/v1/User/goal', data);
};

/**
 * Removes (inactivates) an active financial goal and cascades inactivation to linked categories.
 *
 * @param {number|string} id - Identifier of the financial goal to remove.
 * @returns {Promise<Object>} Axios response containing removal confirmation code and message.
 */
export const deleteUserGoal = (id) => {
  return coreApi.delete('/api/public/v1/User/goal', {
    params: { id: Number(id) },
  });
};
