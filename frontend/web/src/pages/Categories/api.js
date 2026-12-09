import { coreApi } from '../../services/api';

/**
 * Fetches the user's categories with their linked goal or parent hierarchy.
 *
 * @param {Object} params - Query parameters ({ page, page_size, active }).
 * @returns {Promise<Object>} Axios response containing paginated user categories.
 */
export const getUserCategories = (params = { page: 1, page_size: 30, active: true }) => {
  return coreApi.get('/api/public/v1/User/category', { params });
};

/**
 * Creates a new financial category linked exclusively to a goal or a parent category.
 *
 * @param {Object} data - Payload ({ name, description, goal, parent_category }).
 * @returns {Promise<Object>} Axios response confirming creation.
 */
export const createUserCategory = (data) => {
  return coreApi.post('/api/public/v1/User/category', data);
};

/**
 * Partially updates an existing user financial category while honoring XOR linkage rules.
 *
 * @param {Object} data - Partial payload ({ id, name?, description?, goal?, parent_category? }).
 * @returns {Promise<Object>} Axios response containing update confirmation code and message.
 */
export const updateUserCategory = (data) => {
  return coreApi.patch('/api/public/v1/User/category', data);
};

/**
 * Removes (inactivates) an active user category and cascades inactivation to child subcategories.
 *
 * @param {number|string} id - Identifier of the category to remove.
 * @returns {Promise<Object>} Axios response containing removal confirmation code and message.
 */
export const deleteUserCategory = (id) => {
  return coreApi.delete('/api/public/v1/User/category', {
    params: { id: Number(id) },
  });
};

/**
 * Fetches the user's active goals to populate the category linkage selector.
 *
 * @param {Object} params - Query parameters ({ page, page_size, active }).
 * @returns {Promise<Object>} Axios response containing user goals.
 */
export const getUserGoals = (params = { page: 1, page_size: 30, active: true }) => {
  return coreApi.get('/api/public/v1/User/goal', { params });
};
