'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { getCart, removeFromCart, updateCartQuantity } from '../../api/cart.api';
import { useAuth } from '../../contexts/AuthContext';
import Link from 'next/link';

function Cart() {
    const [cart, setCart] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const router = useRouter();
    const { user } = useAuth();

    const fetchCart = async () => {
        try {
            setLoading(true);
            const response = await getCart();
            setCart(response.data);
        } catch (err) {
            console.error('Failed to fetch cart:', err);
            setError(err.response?.data?.errorMessage || 'Failed to load cart.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (user) {
            fetchCart();
        }
    }, [user]);

    const handleUpdateQuantity = async (cartId, newQuantity) => {
        if (newQuantity < 1) return;
        try {
            await updateCartQuantity({ cartId, newQuantity });
            fetchCart(); // Refresh the cart
        } catch (err) {
            alert('Failed to update quantity. ' + (err.response?.data?.errorMessage || 'Please try again.'));
        }
    };

    const handleRemoveItem = async (cartId) => {
        if (window.confirm('Are you sure you want to remove this item?')) {
            try {
                await removeFromCart(cartId);
                fetchCart(); // Refresh the cart
            } catch (err) {
                alert('Failed to remove item. ' + (err.response?.data?.errorMessage || 'Please try again.'));
            }
        }
    };

    const handleCheckout = () => {
        router.push('/checkout');
    };

    if (loading) return <div className="text-center my-5">Loading cart...</div>;
    if (error) return <div className="alert alert-danger text-center my-5">{error}</div>;
    if (!cart || cart.items.length === 0) return <div className="alert alert-info text-center my-5">Your cart is empty. <Link href="/products">Shop now!</Link></div>;

    const subtotal = cart.items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    const totalItems = cart.items.reduce((sum, item) => sum + item.quantity, 0);

    return (
        <div className="container my-4">
            <div className="row">
                {/* Left Column: Cart Items List */}
                <div className="col-lg-8">
                    <div className="card">
                        <div className="card-header">
                            <h2 className="mb-0">Shopping Cart ({totalItems} items)</h2>
                        </div>
                        <ul className="list-group list-group-flush">
                            {cart.items.map(item => (
                                <li key={item.cartId} className="list-group-item d-flex align-items-center">
                                    <img 
                                        src={item.productThumbnail || 'https://placehold.co/100x100/E0F2F7/007bff?text=No+Image'}
                                        alt={item.productName} 
                                        className="me-3 rounded"
                                        style={{ width: '100px', height: '100px', objectFit: 'contain' }}
                                    />
                                    <div className="d-flex flex-column me-auto">
                                        <h5 className="mb-1">{item.productName}</h5>
                                        <p className="mb-1 text-muted">Price: ₹{item.price.toFixed(2)}</p>
                                        <p className="mb-0 text-success">Total: ₹{(item.price * item.quantity).toFixed(2)}</p>
                                    </div>
                                    <div className="d-flex align-items-center">
                                        <div className="input-group" style={{ width: '120px' }}>
                                            <button 
                                                className="btn btn-outline-secondary" 
                                                type="button" 
                                                onClick={() => handleUpdateQuantity(item.cartId, item.quantity - 1)}
                                                disabled={item.quantity <= 1}
                                            >-</button>
                                            <input
                                                type="text"
                                                className="form-control text-center"
                                                value={item.quantity}
                                                readOnly
                                            />
                                            <button 
                                                className="btn btn-outline-secondary" 
                                                type="button"
                                                onClick={() => handleUpdateQuantity(item.cartId, item.quantity + 1)}
                                            >+</button>
                                        </div>
                                        <button 
                                            onClick={() => handleRemoveItem(item.cartId)} 
                                            className="btn btn-danger btn-sm ms-3"
                                        >
                                            Remove
                                        </button>
                                    </div>
                                </li>
                            ))}
                        </ul>
                    </div>
                </div>

                {/* Right Column: Price Details */}
                <div className="col-lg-4">
                    <div className="card">
                        <div className="card-header">
                            <h4 className="mb-0">Price Details</h4>
                        </div>
                        <div className="card-body">
                            <div className="d-flex justify-content-between mb-2">
                                <span>Subtotal ({totalItems} items)</span>
                                <span>₹{subtotal.toFixed(2)}</span>
                            </div>
                            <hr />
                            <div className="d-flex justify-content-between align-items-center fw-bold">
                                <h4>Total Amount</h4>
                                <h4>₹{subtotal.toFixed(2)}</h4>
                            </div>
                            <div className="d-grid mt-3">
                                <button onClick={handleCheckout} className="btn btn-primary btn-lg">
                                    Proceed to Checkout
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}

export default Cart;