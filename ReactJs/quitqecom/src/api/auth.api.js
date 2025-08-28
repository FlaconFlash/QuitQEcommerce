import axios from 'axios';

const BASE_URL = 'http://localhost:5173/api';

export const login = (loginData) => {
  // Uses POST /api/Authentication/login endpoint
  return axios.post(`${BASE_URL}/Authentication/login`, loginData);
};

export const registerUser = (userData) => {
  // Uses POST /api/Authentication/register/user endpoint
  return axios.post(`${BASE_URL}/Authentication/register/user`, userData);
};

export const registerSeller = (sellerData) => {
  // Uses POST /api/Authentication/register/seller endpoint
  return axios.post(`${BASE_URL}/Authentication/register/seller`, sellerData);
};