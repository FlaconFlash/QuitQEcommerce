'use client';
import React, { useState, useEffect } from 'react';
import { searchProducts, deleteProduct } from '../../../api/product.api';
import { useAuth } from '../../../contexts/AuthContext';
import Link from 'next/link';
import SellerLayout from '../../../components/common/SellerLayout';

function SellerProductManagement() {
    const [products, setProducts] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const { user } = useAuth(); // Get seller's ID from authenticated user

    const fetchSellerProducts = async () => {
        if (!user?.id) {
            setError("Seller ID not found. Please log in as a seller.");
            setLoading(false);
            return;
        }

        setLoading(true);
        setError(null);

        try {
            const searchData = {
                sellerId: parseInt(user.id), // Filter products by logged-in seller's ID
                pageNumber: 1,
                pageSize: 100, // Fetch all seller products for simplicity for now
            };
            console.log('Sending search data:', searchData);
            const response = await searchProducts(searchData);
            setProducts(response.data.items);
        } catch (err) {
            console.error('Failed to fetch seller products:', err);
            if (err.response && err.response.status === 404) {
                setError("You have no products listed.");
                setProducts([]); // Clear any old products
            } else {
                setError(err.response?.data?.message || err.response?.data?.errorMessage || 'Failed to load your products.');
            }
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (user?.id) {
            fetchSellerProducts();
        }
    }, [user]);

    const handleDeleteProduct = async (productId) => {
        if (window.confirm('Are you sure you want to delete this product?')) {
            try {
                await deleteProduct(productId);
                alert('Product deleted successfully!');
                fetchSellerProducts(); // Refresh list
            } catch (err) {
                alert('Failed to delete product: ' + (err.response?.data?.errorMessage || 'Please try again.'));
            }
        }
    };

    if (loading) return <div className="text-center my-5">Loading products...</div>;
    if (error) return <div className="alert alert-danger">{error}</div>;
    if (products.length === 0) return <div className="alert alert-info">You have not listed any products yet. <Link href="/seller/products/add">Add one now!</Link></div>;

    return (
        <div className="card my-4">
            <div className="card-header d-flex justify-content-between align-items-center">
                <h2>My Products</h2>
                <Link href="/seller/products/add" className="btn btn-success">Add New Product</Link>
            </div>
            <ul className="list-group list-group-flush">
                {products.map(product => (
                    <li key={product.productId} className="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                            <h5>{product.productName}</h5>
                            <p className="mb-1">Price: ₹{product.price}</p>
                            <p className="mb-1">Stock: {product.stock}</p>
                            <p className="mb-1">Status: {product.productStatusName}</p>
                        </div>
                        <div>
                            <Link href={`/seller/products/edit/${product.productId}`} className="btn btn-warning btn-sm me-2">Edit</Link>
                            <button onClick={() => handleDeleteProduct(product.productId)} className="btn btn-danger btn-sm">Delete</button>
                        </div>
                    </li>
                ))}
            </ul>
        </div>
    );
}

export default function SellerProductsPage() {
    return (
        <SellerLayout pageTitle="Product Management">
            <SellerProductManagement />
        </SellerLayout>
    );
}