import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';
const BASE_URL = 'http://localhost:5173/api';

export const searchProducts = (searchData) => {
    // `searchProducts` endpoint `/api/Product/search` nu irukanum
    console.log('API CALL: POST', `${BASE_URL}/Product/search`);
    return axios.post(`${BASE_URL}/Product/search`, searchData);
};
export const getProductDetails = (productId) => {
    // `getProductDetails` endpoint `/api/Product/{productId}` nu irukanum
    console.log('API CALL: GET', `${BASE_URL}/Product/${productId}`);
    return axios.get(`${BASE_URL}/Product/${productId}`);
};
export const addProduct = (productData) => {
    // `addProduct` endpoint `/api/Product` nu irukanum
    console.log('API CALL: POST', `${BASE_URL}/Product`);
    return axios.post(`${BASE_URL}/Product`, productData, { headers: getAuthHeader() });
};
export const updateProduct = (productData) => {
    // `updateProduct` endpoint `/api/Product` nu irukanum
    console.log('API CALL: PUT', `${BASE_URL}/Product`);
    return axios.put(`${BASE_URL}/Product`, productData, { headers: getAuthHeader() });
};
export const deleteProduct = (productId) => {
    // `deleteProduct` endpoint `/api/Product/{productId}` nu irukanum
    console.log('API CALL: DELETE', `${BASE_URL}/Product/${productId}`);
    return axios.delete(`${BASE_URL}/Product/${productId}`, { headers: getAuthHeader() });
};

// NEW: API call for public access to product statuses
export const getAllProductStatusMastersPublic = () => {
    return axios.get(`${BASE_URL}/StatusMaster/products/public`);
};

// NEW: API call to add product images
export const addProductImage = (imageData) => {
    return axios.post(`${BASE_URL}/Product/images`, imageData, { headers: getAuthHeader() });
};
// NEW: API call to remove product images
export const removeProductImage = (imageSino) => {
    return axios.delete(`${BASE_URL}/Product/images/${imageSino}`, { headers: getAuthHeader() });
};