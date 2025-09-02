'use client';
import React, { useState, useEffect } from 'react';
import { getOrdersByUserId, cancelOrder } from '@/api/order.api';
import { useAuth } from '@/contexts/AuthContext';
import Link from 'next/link';
import ProtectedRoute from '@/components/common/ProtectedRoute';

function OrderHistory() {
    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const { user, isAuthenticated } = useAuth();

    const fetchOrders = async () => {
        try {
            if (!user?.id) return;
            const response = await getOrdersByUserId(parseInt(user.id));
            setOrders(response.data);
        } catch (err) {
            console.error('Failed to fetch orders:', err);
            if (err.response && err.response.status === 404) {
                setOrders([]);
            } else {
                setError(err.response?.data?.errorMessage || 'Failed to load order history.');
            }
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (isAuthenticated && user?.id) {
            fetchOrders();
        }
    }, [isAuthenticated, user]);

    const handleCancelOrder = async (orderId) => {
        if (window.confirm('Are you sure you want to cancel this order?')) {
            try {
                await cancelOrder(orderId);
                alert('Order cancelled successfully!');
                fetchOrders();
            } catch (err) {
                alert('Failed to cancel order: ' + (err.response?.data?.errorMessage || 'Please try again.'));
            }
        }
    };

    if (loading) return <div className="text-center my-5">Loading orders...</div>;
    if (error) return <div className="alert alert-danger">{error}</div>;
    if (orders.length === 0) return <div className="alert alert-info">You have no orders yet.</div>;

    return (
        <div className="card my-4">
            <div className="card-header">
                <h2>Order History</h2>
            </div>
            <ul className="list-group list-group-flush">
                {orders.map(order => (
                    <li key={order.orderId} className="list-group-item">
                        <h5 className="mb-1">Order #{order.orderId}</h5>
                        <p className="mb-1"><strong>Status:</strong> {order.orderStatusName}</p>
                        <p className="mb-1"><strong>Total:</strong> ₹{order.totalAmount.toFixed(2)}</p>
                        <p className="mb-1"><strong>Order Date:</strong> {new Date(order.orderDate).toLocaleDateString()}</p>
                        <div className="mt-2">
                            <Link href={`/orders/${order.orderId}`} className="btn btn-info btn-sm me-2">View Details</Link>
                            {(order.orderStatusName === 'Pending' || order.orderStatusName === 'Processing') && (
                                <button onClick={() => handleCancelOrder(order.orderId)} className="btn btn-danger btn-sm">Cancel Order</button>
                            )}
                        </div>
                    </li>
                ))}
            </ul>
        </div>
    );
}

export default function OrdersPage() {
    return <ProtectedRoute roles={['User', 'Buyer', 'Admin']}><OrderHistory /></ProtectedRoute>;
}