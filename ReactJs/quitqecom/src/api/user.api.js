import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';

const BASE_URL = 'http://localhost:5173/api';

export const getUserProfile = (userId) => {
  return axios.get(`${BASE_URL}/User/${userId}`, { headers: getAuthHeader() });
};

export const updateUserProfile = (userData) => {
  return axios.put(`${BASE_URL}/User`, userData, { headers: getAuthHeader() });
};

export const deleteUser = (userId) => {
  return axios.delete(`${BASE_URL}/User/${userId}`, { headers: getAuthHeader() });
};

export const getAllUsers = () => {
    return axios.get(`${BASE_URL}/User/all`, { headers: getAuthHeader() });
};

// NEW: API call to get a user's addresses
export const getUserAddresses = (userId) => {
    return axios.get(`${BASE_URL}/User/${userId}/addresses`, { headers: getAuthHeader() });
};