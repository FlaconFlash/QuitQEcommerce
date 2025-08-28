import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';

const BASE_URL = 'http://localhost:5173/api';

export const addToCart = (cartItem) => {
  // Uses POST /api/Cart/add endpoint, which is authorized for User/Buyer roles.
  // The cartItem sent must contain a UserId that matches the logged-in user's token.
  return axios.post(`${BASE_URL}/Cart/add`, cartItem, { headers: getAuthHeader() });
};

export const getCart = () => {
  // Uses GET /api/Cart endpoint.
  return axios.get(`${BASE_URL}/Cart`, { headers: getAuthHeader() });
};

export const removeFromCart = (cartId) => {
  // Uses DELETE /api/Cart/remove/{cartId} endpoint.
  // The backend checks if the cart item belongs to the logged-in user.
  return axios.delete(`${BASE_URL}/Cart/remove/${cartId}`, { headers: getAuthHeader() });
};

export const updateCartQuantity = (updateData) => {
  // Uses PUT /api/Cart/update endpoint.
  // The backend checks if the cart item belongs to the logged-in user.
  return axios.put(`${BASE_URL}/Cart/update`, updateData, { headers: getAuthHeader() });
};

export const checkout = (checkoutData) => {
  // Uses POST /api/Cart/checkout endpoint.
  // The backend logic overwrites the UserId in the DTO with the UserId from the token for security.
  return axios.post(`${BASE_URL}/Cart/checkout`, checkoutData, { headers: getAuthHeader() });
};