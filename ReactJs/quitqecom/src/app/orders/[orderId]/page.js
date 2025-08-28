'use client';
import React, { useState, useEffect } from 'react';
import { useParams } from 'next/navigation';
import { getOrderDetails, updateOrderStatus } from '@/api/order.api';
import { useAuth } from '@/contexts/AuthContext';
import Link from 'next/link';

function OrderDetailsPage() {
    const params = useParams();
    const { orderId } = params;
    const [order, setOrder] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const { user } = useAuth();

    const fetchOrderDetails = async () => {
        try {
            const response = await getOrderDetails(orderId);
            setOrder(response.data);
        } catch (err) {
            console.error('Failed to fetch order details:', err);
            setError(err.response?.data?.errorMessage || 'Failed to load order details.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (orderId) {
            fetchOrderDetails();
        }
    }, [orderId]);

    const handleUpdateStatus = async (e) => {
        const newStatusId = parseInt(e.target.value);
        if (window.confirm('Are you sure you want to update the status?')) {
            try {
                const updateData = { orderId: parseInt(orderId), newStatusId };
                await updateOrderStatus(updateData);
                alert('Order status updated successfully!');
                fetchOrderDetails(); // Refresh the order details
            } catch (err) {
                alert('Failed to update order status: ' + (err.response?.data?.errorMessage || 'Please try again.'));
            }
        }
    };

    if (loading) return <div className="text-center my-5">Loading order details...</div>;
    if (error) return <div className="alert alert-danger">{error}</div>;
    if (!order) return <div className="alert alert-info">Order not found.</div>;

    const canUpdateStatus = user?.role === 'Seller' || user?.role === 'Admin';
    const canCancel = (order.orderStatusName === 'Pending' || order.orderStatusName === 'Processing') && (user?.role === 'User' || user?.role === 'Buyer' || user?.role === 'Admin');

    return (
        <div className="card my-4">
            <div className="card-header">
                <h2>Order #{order.orderId}</h2>
            </div>
            <div className="card-body">
                <p><strong>Status:</strong> {order.orderStatusName}</p>
                <p><strong>Total Amount:</strong> ₹{order.totalAmount.toFixed(2)}</p>
                <p><strong>Order Date:</strong> {new Date(order.orderDate).toLocaleString()}</p>
                <p><strong>Shipping Address:</strong> {order.shippingAddressDetails}</p>

                <h5 className="mt-4">Order Items</h5>
                <ul className="list-group">
                    {order.items.map((item, index) => (
                        <li key={index} className="list-group-item d-flex justify-content-between">
                            <span>{item.productName} (x{item.quantity})</span>
                            <span>₹{item.price.toFixed(2)}</span>
                        </li>
                    ))}
                </ul>

                {canUpdateStatus && (
                    <div className="mt-4">
                        <label className="me-2">Update Status:</label>
                        <select
                            className="form-select d-inline-block w-auto"
                            onChange={handleUpdateStatus}
                            value={order.orderStatusName}
                        >
                            <option value="1">Pending</option>
                            <option value="2">Processing</option>
                            <option value="3">Shipped</option>
                            <option value="4">Delivered</option>
                            <option value="5">Cancelled</option>
                            <option value="6">Returned</option>
                        </select>
                    </div>
                )}
                
                {canCancel && (
                    <div className="mt-4">
                        {/* Assuming a cancelOrder API call would be made here. */}
                        <button onClick={() => alert('This button will trigger the cancel API')} className="btn btn-danger">Cancel Order</button>
                    </div>
                )}
                

                <div className="mt-4">
                    <Link href="/orders" className="btn btn-secondary">Back to Order History</Link>
                </div>
            </div>
        </div>
    );
}

export default OrderDetailsPage;