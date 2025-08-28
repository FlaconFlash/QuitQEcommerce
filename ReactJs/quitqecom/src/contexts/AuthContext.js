'use client';
import React, { createContext, useState, useEffect, useContext } from 'react';
import { login } from '../api/auth.api';

const AuthContext = createContext(null);

export const getAuthHeader = () => {
  const token = sessionStorage.getItem('token');
  return token ? { 'Authorization': `Bearer ${token}` } : {};
};

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [role, setRole] = useState(null);

  useEffect(() => {
    const storedRole = sessionStorage.getItem('role');
    const storedUsername = sessionStorage.getItem('username');
    const storedId = sessionStorage.getItem('id');

    if (storedUsername && storedRole && storedId) {
      setUser({ username: storedUsername, id: storedId, role: storedRole });
      setRole(storedRole);
    }
  }, []);

  const handleLogin = async (credentials) => {
    try {
      const response = await login(credentials);
      // Login successful response from the backend
      const { token, username, role, refId } = response.data;

      if (refId) {
        sessionStorage.setItem('token', token);
        sessionStorage.setItem('username', username);
        sessionStorage.setItem('role', role);
        sessionStorage.setItem('id', refId); // Store refId as id
        setUser({ username, id: refId, role });
        setRole(role);
      } else {
        console.error("User ID is missing from the login response.");
        return { success: false, error: "Authentication failed. User ID not provided." };
      }
      return { success: true, user: { username, id: refId, role } };
    } catch (err) {
      console.error("Login failed:", err);
      return { success: false, error: err.response?.data?.errorMessage || 'Invalid credentials' };
    }
  };

  const handleLogout = () => {
    sessionStorage.clear();
    setUser(null);
    setRole(null);
  };

  const isAuthenticated = !!user;

  return (
    <AuthContext.Provider value={{ user, role, isAuthenticated, login: handleLogin, logout: handleLogout }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);