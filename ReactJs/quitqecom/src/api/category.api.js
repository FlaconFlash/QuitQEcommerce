import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';

const BASE_URL = 'http://localhost:5173/api';

export const getCategories = () => {
    // Uses GET /api/Category
    return axios.get(`${BASE_URL}/Category`);
};

export const addCategory = (categoryData) => {
    // Uses POST /api/Category
    return axios.post(`${BASE_URL}/Category`, categoryData, { headers: getAuthHeader() });
};

export const updateCategory = (categoryData) => {
    // Uses PUT /api/Category
    return axios.put(`${BASE_URL}/Category`, categoryData, { headers: getAuthHeader() });
};

export const deleteCategory = (categoryId) => {
    // Uses DELETE /api/Category/{categoryId}
    return axios.delete(`${BASE_URL}/Category/${categoryId}`, { headers: getAuthHeader() });
};