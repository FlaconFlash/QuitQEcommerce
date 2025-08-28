'use client';
import React, { useState, useEffect } from 'react';
import { getOrdersBySellerId, updateOrderStatus } from '../../../api/order.api';
import { useAuth } from '../../../contexts/AuthContext';
import ProtectedRoute from '../../../components/common/ProtectedRoute';

function SellerOrderManagement() {
    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const { user } = useAuth(); // Seller's ID will be `user.id`

    const fetchSellerOrders = async () => {
        if (!user?.id) {
            setError("Seller ID not found. Please log in as a seller.");
            setLoading(false);
            return;
        }
        setLoading(true);
        setError(null);
        try {
            const response = await getOrdersBySellerId(parseInt(user.id));
            setOrders(response.data);
        } catch (err) {
            console.error('Failed to fetch seller orders:', err);
            if (err.response && err.response.status === 404) {
                setError("No orders found for your products.");
                setOrders([]);
            } else {
                setError(err.response?.data?.errorMessage || 'Failed to load seller orders.');
            }
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (user?.id) {
            fetchSellerOrders();
        }
    }, [user]);

    const handleUpdateStatus = async (orderId, newStatusId) => {
        try {
            const updateData = { orderId, newStatusId };
            await updateOrderStatus(updateData);
            alert('Order status updated successfully!');
            fetchSellerOrders(); // Refresh orders
        } catch (err) {
            alert('Failed to update order status: ' + (err.response?.data?.errorMessage || 'Please try again.'));
        }
    };

    if (loading) return <div className="text-center my-5">Loading orders...</div>;
    if (error) return <div className="alert alert-danger">{error}</div>;
    if (orders.length === 0) return <div className="alert alert-info">No orders found for your products.</div>;

    return (
        <ProtectedRoute roles={['Seller', 'Admin']}>
            <div className="card my-4">
                <div className="card-header">
                    <h2>Orders for My Products</h2>
                </div>
                <ul className="list-group list-group-flush">
                    {orders.map(order => (
                        <li key={order.orderId} className="list-group-item">
                            <h5>Order #{order.orderId}</h5>
                            <p><strong>Current Status:</strong> {order.orderStatusName}</p>
                            <p><strong>Total Amount:</strong> ₹{order.totalAmount.toFixed(2)}</p>
                            <p><strong>Items:</strong></p>
                            <ul>
                                {order.items.map(item => (
                                    <li key={item.productId}>{item.productName} (Qty: {item.quantity}) - Seller ID: {item.sellerId}</li>
                                ))}
                            </ul>
                            <div className="mt-2">
                                <label className="me-2">Update Status:</label>
                                <select
                                    className="form-select d-inline-block w-auto me-2"
                                    onChange={(e) => handleUpdateStatus(order.orderId, parseInt(e.target.value))}
                                    value={order.orderStatus} // Bind select value to the numeric status ID
                                    disabled={!user?.id || order.items.every(item => item.sellerId !== parseInt(user.id))}
                                >
                                    <option value="1">Pending</option>
                                    <option value="2">Processing</option>
                                    <option value="3">Shipped</option>
                                    <option value="4">Delivered</option>
                                    <option value="5">Cancelled</option>
                                    <option value="6">Returned</option>
                                </select>
                            </div>
                        </li>
                    ))}
                </ul>
            </div>
        </ProtectedRoute>
    );
}

export default SellerOrderManagement;