'use client';
import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { addProduct } from '../../../../api/product.api';
import { getCategories } from '../../../../api/category.api'; // Import the getCategories API call
import { useAuth } from '../../../../contexts/AuthContext';

function AddProduct() {
    const [formData, setFormData] = useState({
        productName: '',
        description: '',
        price: 0,
        stock: 0,
        thumbnailImage: '',
        categoryId: '', // Changed to empty string for the select input
        productStatus: 1, // Assuming 1 is 'Available' based on your backend
    });
    const [categories, setCategories] = useState([]); // State for fetched categories
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);
    const router = useRouter();
    const { user } = useAuth();

    // Fetch categories on component mount
    useEffect(() => {
        const fetchCategories = async () => {
            try {
                const response = await getCategories();
                setCategories(response.data);
                // Set the default category if available
                if (response.data.length > 0) {
                    setFormData(prev => ({ ...prev, categoryId: response.data[0].categoryId }));
                }
            } catch (err) {
                console.error('Failed to fetch categories:', err);
                setError('Failed to load categories.');
            }
        };
        fetchCategories();
    }, []);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({ ...prev, [name]: value }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);
        setError(null);
        try {
            const productData = {
                ...formData,
                sellerId: parseInt(user.id), // Auto-assign seller ID from logged-in user
                price: parseFloat(formData.price),
                stock: parseInt(formData.stock),
                categoryId: parseInt(formData.categoryId),
                productStatus: parseInt(formData.productStatus),
            };
            await addProduct(productData);
            alert('Product added successfully!');
            router.push('/seller/products');
        } catch (err) {
            console.error('Failed to add product:', err);
            setError(err.response?.data?.errorMessage || 'Failed to add product. Please try again.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="card p-4 mx-auto my-4" style={{ maxWidth: '600px' }}>
            <h2 className="card-title text-center">Add New Product</h2>
            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label className="form-label">Product Name</label>
                    <input type="text" name="productName" value={formData.productName} onChange={handleChange} className="form-control" required />
                </div>
                <div className="mb-3">
                    <label className="form-label">Description</label>
                    <textarea name="description" value={formData.description} onChange={handleChange} className="form-control" rows="3" required></textarea>
                </div>
                <div className="row">
                    <div className="col-md-6 mb-3">
                        <label className="form-label">Price</label>
                        <input type="number" name="price" value={formData.price} onChange={handleChange} className="form-control" step="0.01" required />
                    </div>
                    <div className="col-md-6 mb-3">
                        <label className="form-label">Stock</label>
                        <input type="number" name="stock" value={formData.stock} onChange={handleChange} className="form-control" required />
                    </div>
                </div>
                <div className="mb-3">
                    <label className="form-label">Thumbnail Image URL</label>
                    <input type="text" name="thumbnailImage" value={formData.thumbnailImage} onChange={handleChange} className="form-control" />
                </div>

                {/* UPDATED: Category dropdown */}
                <div className="mb-3">
                    <label className="form-label">Category</label>
                    <select
                        name="categoryId"
                        className="form-select"
                        value={formData.categoryId}
                        onChange={handleChange}
                        required
                    >
                        <option value="">Select a category</option>
                        {categories.map(category => (
                            <option key={category.categoryId} value={category.categoryId}>
                                {category.categoryName}
                            </option>
                        ))}
                    </select>
                </div>

                <div className="mb-3">
                    <label className="form-label">Product Status</label>
                    <select name="productStatus" value={formData.productStatus} onChange={handleChange} className="form-select">
                        <option value="1">Available (Status ID 1)</option>
                        <option value="2">Out of Stock (Status ID 2)</option>
                        <option value="3">Discontinued (Status ID 3)</option>
                    </select>
                </div>

                {error && <div className="alert alert-danger">{error}</div>}
                <div className="d-grid gap-2">
                    <button type="submit" className="btn btn-success" disabled={loading}>
                        {loading ? 'Adding...' : 'Add Product'}
                    </button>
                </div>
            </form>
        </div>
    );
}

export default AddProduct;