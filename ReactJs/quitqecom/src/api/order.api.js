import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';

const BASE_URL = 'http://localhost:5173/api';

export const getOrderDetails = (orderId) => {
  return axios.get(`${BASE_URL}/Order/${orderId}`, { headers: getAuthHeader() });
};

export const getOrdersByUserId = (userId) => {
  return axios.get(`${BASE_URL}/Order/user/${userId}`, { headers: getAuthHeader() });
};

// NEW: API call for the new backend endpoint
export const getOrdersBySellerId = (sellerId) => {
    return axios.get(`${BASE_URL}/Order/seller-products/${sellerId}`, { headers: getAuthHeader() });
};

export const updateOrderStatus = (updateData) => {
  return axios.put(`${BASE_URL}/Order/status`, updateData, { headers: getAuthHeader() });
};

export const cancelOrder = (orderId) => {
  return axios.delete(`${BASE_URL}/Order/cancel/${orderId}`, { headers: getAuthHeader() });
};