import axios from 'axios';
import { getAuthHeader } from '../contexts/AuthContext';

const BASE_URL = 'http://localhost:5173/api';

export const getAllCountries = () => {
  return axios.get(`${BASE_URL}/AddressLocation/countries`);
};

export const getStatesByCountry = (countryId) => {
  return axios.get(`${BASE_URL}/AddressLocation/states/${countryId}`);
};

export const getCitiesByState = (stateId) => {
  return axios.get(`${BASE_URL}/AddressLocation/cities/${stateId}`);
};

export const addAddress = (addressData) => {
  return axios.post(`${BASE_URL}/AddressLocation/address`, addressData, { headers: getAuthHeader() });
};

export const updateAddress = (addressData) => {
  return axios.put(`${BASE_URL}/AddressLocation/address`, addressData, { headers: getAuthHeader() });
};

export const deleteAddress = (addressId) => {
  return axios.delete(`${BASE_URL}/AddressLocation/address/${addressId}`, { headers: getAuthHeader() });
};

// NEW: Methods for managing master location data (Admin only)
export const addCountry = (countryDTO) => {
    return axios.post(`${BASE_URL}/AddressLocation/country`, countryDTO, { headers: getAuthHeader() });
};

export const updateCountry = (countryDTO) => {
    return axios.put(`${BASE_URL}/AddressLocation/country`, countryDTO, { headers: getAuthHeader() });
};

export const deleteCountry = (id) => {
    return axios.delete(`${BASE_URL}/AddressLocation/country/${id}`, { headers: getAuthHeader() });
};

export const addState = (stateDTO) => {
    return axios.post(`${BASE_URL}/AddressLocation/state`, stateDTO, { headers: getAuthHeader() });
};

export const updateState = (stateDTO) => {
    return axios.put(`${BASE_URL}/AddressLocation/state`, stateDTO, { headers: getAuthHeader() });
};

export const deleteState = (id) => {
    return axios.delete(`${BASE_URL}/AddressLocation/state/${id}`, { headers: getAuthHeader() });
};

export const addCity = (cityDTO) => {
    return axios.post(`${BASE_URL}/AddressLocation/city`, cityDTO, { headers: getAuthHeader() });
};

export const updateCity = (cityDTO) => {
    return axios.put(`${BASE_URL}/AddressLocation/city`, cityDTO, { headers: getAuthHeader() });
};

export const deleteCity = (id) => {
    return axios.delete(`${BASE_URL}/AddressLocation/city/${id}`, { headers: getAuthHeader() });
};