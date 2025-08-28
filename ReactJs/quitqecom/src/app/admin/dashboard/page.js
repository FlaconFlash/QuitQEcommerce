'use client';
import React from 'react';
import ProtectedRoute from '../../../components/common/ProtectedRoute';
import Link from 'next/link';

function AdminDashboard() {
    return (
        <ProtectedRoute roles={['Admin']}>
            <div className="text-center my-5">
                <h1>Admin Dashboard</h1>
                <p className="lead">Full control over the platform.</p>
                <div className="mt-4">
                    <Link href="/admin/users" className="btn btn-primary me-2">Manage Users</Link>
                    <Link href="/admin/sellers" className="btn btn-primary me-2">Manage Sellers</Link>
                    <Link href="/admin/categories" className="btn btn-primary me-2">Manage Categories</Link>
                    <Link href="/admin/addresses" className="btn btn-primary">Region Management</Link>
                </div>
            </div>
        </ProtectedRoute>
    );
}

export default AdminDashboard;