'use client';
import React, { createContext, useState, useEffect, useContext } from 'react';
import { login } from '../api/auth.api';

const AuthContext = createContext(null);

export const getAuthHeader = () => {
    const token = sessionStorage.getItem('token');
    const userId = sessionStorage.getItem('id');
    return token ? { 'Authorization': `Bearer ${token}`, 'X-User-Id': userId } : {};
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
            const { token, username, role, refId } = response.data;
            if (refId) {
                sessionStorage.setItem('token', token);
                sessionStorage.setItem('username', username);
                sessionStorage.setItem('role', role);
                sessionStorage.setItem('id', refId);
                setUser({ username, id: refId, role });
                setRole(role);
                
                let redirectPath;
                switch (role) {
                    case 'Admin':
                        redirectPath = '/admin/users';
                        break;
                    case 'Seller':
                        redirectPath = '/seller/products';
                        break;
                    default:
                        redirectPath = '/products';
                        break;
                }
                return { success: true, user: { username, id: refId, role }, redirectPath };
            } else {
                console.error("User ID is missing from the login response.");
                return { success: false, error: "Authentication failed. User ID not provided." };
            }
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