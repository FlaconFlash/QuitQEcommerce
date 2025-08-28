'use client';
import React from 'react';
import ProtectedRoute from '../../../components/common/ProtectedRoute';
import Link from 'next/link';
import { useAuth } from '../../../contexts/AuthContext'; // Import the useAuth hook

function SellerDashboard() {
    const { user } = useAuth(); // Get user details from the AuthContext

    return (
        <ProtectedRoute roles={['Seller', 'Admin']}>
            <div className="container my-5">
                <div className="card p-4 text-center">
                    <h1 className="card-title">Welcome, {user?.username}!</h1>
                    <p className="lead">Your Seller Dashboard - Manage your business operations.</p>
                    <hr />
                    <div className="d-flex justify-content-center mt-4">
                        <Link href="/seller/products" className="btn btn-primary me-3" style={{ width: '200px' }}>
                            Product Management
                        </Link>
                        <Link href="/seller/orders" className="btn btn-info" style={{ width: '200px' }}>
                            Order Management
                        </Link>
                    </div>
                </div>
            </div>
        </ProtectedRoute>
    );
}

export default SellerDashboard;