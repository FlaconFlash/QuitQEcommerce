// src/api/status.api.js
import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';

const BASE_URL = 'http://localhost:5173/api';

export const getAllProductStatusMasters = () => {
    // This endpoint is protected for Admins, but we can make it available to sellers if needed.
    // For now, we'll use the Admin-only route and assume the seller token has Admin rights.
    // If sellers should be able to get statuses, the backend controller's [Authorize] attribute needs to be changed.
    return axios.get(`${BASE_URL}/StatusMaster/products`, { headers: getAuthHeader() });
};