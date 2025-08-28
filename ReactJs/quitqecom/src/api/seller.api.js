// src/api/seller.api.js
import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';

const BASE_URL = 'http://localhost:5173/api';

export const getSellerProfile = (sellerId) => {
  return axios.get(`${BASE_URL}/Seller/${sellerId}`, { headers: getAuthHeader() });
};

export const updateSellerProfile = (sellerData) => {
  return axios.put(`${BASE_URL}/Seller`, sellerData, { headers: getAuthHeader() });
};

export const deleteSeller = (sellerId) => {
  return axios.delete(`${BASE_URL}/Seller/${sellerId}`, { headers: getAuthHeader() });
};

// NEW: API call to get all sellers for the admin dashboard
export const getAllSellers = () => {
    return axios.get(`${BASE_URL}/Seller/all`, { headers: getAuthHeader() });
};