'use client';

import React, { useState, useEffect } from 'react';
import { useAuth } from '@/contexts/AuthContext';
import { getAllUsers, deleteUser } from '@/api/user.api';
import ProtectedRoute from '../common/ProtectedRoute';

function ManageUsers() {
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const { user } = useAuth();

    const fetchUsers = async () => {
        setLoading(true);
        setError(null);
        try {
            const response = await getAllUsers();
            setUsers(response.data);
        } catch (err) {
            console.error('Failed to fetch users:', err);
            setError(err.response?.data?.errorMessage || 'Failed to load users.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchUsers();
    }, []);

    const handleDeleteUser = async (userId) => {
        if (window.confirm('Are you sure you want to delete this user?')) {
            try {
                await deleteUser(userId);
                alert('User deleted successfully!');
                fetchUsers(); // Refresh the list
            } catch (err) {
                alert('Failed to delete user: ' + (err.response?.data?.errorMessage || 'Please try again.'));
            }
        }
    };

    if (loading) return <div className="text-center my-5">Loading users...</div>;
    if (error) return <div className="alert alert-danger mt-4">{error}</div>;

    return (
        <div className="card my-4">
            <div className="card-header">
                <h2>Manage Users</h2>
            </div>
            <div className="card-body">
                <ul className="list-group">
                    {users.map(u => (
                        <li key={u.userId} className="list-group-item d-flex justify-content-between align-items-center">
                            <span><strong>{u.userName}</strong> ({u.email})</span>
                            <button className="btn btn-danger btn-sm" onClick={() => handleDeleteUser(u.userId)}>Delete</button>
                        </li>
                    ))}
                </ul>
            </div>
        </div>
    );
}

export default ManageUsers;