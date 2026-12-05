import { authApi, coreApi } from '../../services/api';

/**
 * Fetches the authenticated user's profile details from the Core API.
 *
 * @returns {Promise<Object>} Axios response containing GetUserDetailsResponse ({ email, name, phone, status }).
 */
export const getUserDetails = () => {
  return coreApi.get('/api/public/v1/User/details');
};

/**
 * Fetches combined user profile details from Core API and local preference defaults.
 *
 * @returns {Promise<Object>} Object containing profile and toggles state.
 */
export const getSettingsData = async () => {
  const detailsRes = await getUserDetails();
  const payload = detailsRes?.data?.data ?? detailsRes?.data ?? {};

  return {
    data: {
      profile: {
        fullName: payload.name || '',
        email: payload.email || '',
        phone: payload.phone ?? '',
        status: payload.status || 'ACTIVE',
        currency: 'BRL',
      },
      toggles: {
        darkMode: false,
        budgetWarnings: false,
      },
    },
  };
};

/**
 * Normalizes a phone input value into a nullable integer for PATCH /api/public/v1/User.
 *
 * @param {number|string|null|undefined} rawPhone - Raw phone value from the Settings form.
 * @returns {number|null} Parsed integer phone or null when empty.
 */
export const parsePatchUserPhone = (rawPhone) => {
  if (rawPhone === null || rawPhone === undefined) return null;
  const digits = String(rawPhone).replace(/\D/g, '').trim();
  if (!digits) return null;
  const parsed = Number.parseInt(digits, 10);
  return Number.isNaN(parsed) ? null : parsed;
};

/**
 * Updates the authenticated user's profile and budget alert preference on the Core API.
 *
 * @param {Object} payload - Payload containing { full_name, phone, budget_alert } or { profile, toggles }.
 * @returns {Promise<Object>} Axios response from PATCH /api/public/v1/User.
 */
export const patchUser = (payload = {}) => {
  const fullName =
    payload.full_name !== undefined
      ? payload.full_name
      : payload.profile?.fullName ?? '';
  const rawPhone =
    payload.phone !== undefined ? payload.phone : payload.profile?.phone;
  const budgetAlert =
    payload.budget_alert !== undefined
      ? Boolean(payload.budget_alert)
      : Boolean(payload.toggles?.budgetWarnings);

  return coreApi.patch('/api/public/v1/User', {
    full_name: String(fullName).trim(),
    phone: parsePatchUserPhone(rawPhone),
    budget_alert: budgetAlert,
  });
};

/**
 * Persists user profile and preference updates via PATCH /api/public/v1/User.
 *
 * @param {Object} data - Updated profile and toggles state.
 * @returns {Promise<Object>} Axios response from Core API.
 */
export const updateSettings = (data) => {
  return patchUser(data);
};

/**
 * Requests a password change on the Auth API.
 *
 * @param {string} email - User email address.
 * @param {string} oldPassword - Current password.
 * @param {string} newPassword - New password.
 * @returns {Promise<Object>} Axios response from Auth API.
 */
export const changePassword = (email, oldPassword, newPassword) => {
  return authApi.post('/auth/change-password', { email, oldPassword, newPassword });
};
