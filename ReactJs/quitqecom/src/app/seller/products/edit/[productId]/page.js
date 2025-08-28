'use client';
import React, { useState, useEffect } from 'react';
import { useRouter, useParams } from 'next/navigation';
import { getProductDetails, updateProduct, addProductImage, removeProductImage } from '../../../../../api/product.api';
import { getCategories } from '../../../../../api/category.api';
import { getAllProductStatusMastersPublic } from '../../../../../api/product.api';
import { useAuth } from '../../../../../contexts/AuthContext';
import ProtectedRoute from '../../../../../components/common/ProtectedRoute';

function EditProductPage() {
    const params = useParams();
    const { productId } = params;
    const [formData, setFormData] = useState(null);
    const [categories, setCategories] = useState([]);
    const [productStatuses, setProductStatuses] = useState([]);
    const [newImageUrl, setNewImageUrl] = useState('');
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const router = useRouter();
    const { user } = useAuth();
    
    // State to manage the currently displayed main image for the preview
    const [mainImage, setMainImage] = useState('');

    // Use a state variable to explicitly trigger re-fetching of data
    const [refreshCounter, setRefreshCounter] = useState(0);

    const fetchProductDetailsAndRelatedData = async () => {
        setLoading(true);
        setError(null);
        try {
            const productResponse = await getProductDetails(productId);
            if (user.role === 'Seller' && productResponse.data.sellerId !== parseInt(user.id)) {
                setError('You are not authorized to edit this product.');
                setLoading(false);
                return;
            }
            // Set the form data from the API response
            setFormData(productResponse.data);
            // Set the initial main image to the product's thumbnail
            setMainImage(productResponse.data.thumbnailImage);

            const categoriesResponse = await getCategories();
            setCategories(categoriesResponse.data);
            const statusesResponse = await getAllProductStatusMastersPublic();
            setProductStatuses(statusesResponse.data);
        } catch (err) {
            console.error('Failed to fetch data:', err);
            setError(err.response?.data?.errorMessage || 'Failed to load product details or categories.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (productId && user?.id) {
            fetchProductDetailsAndRelatedData();
        }
    }, [productId, user, refreshCounter]);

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
                productId: parseInt(productId),
                price: parseFloat(formData.price),
                stock: parseInt(formData.stock),
                categoryId: parseInt(formData.categoryId),
                productStatus: parseInt(formData.productStatus),
            };
            await updateProduct(productData);
            alert('Product updated successfully!');
            router.push('/seller/products');
        } catch (err) {
            console.error('Failed to update product:', err);
            setError(err.response?.data?.errorMessage || 'Failed to update product. Please try again.');
        } finally {
            setLoading(false);
        }
    };

    const handleAddImage = async () => {
        if (!newImageUrl) {
            alert('Please enter a valid image URL.');
            return;
        }
        try {
            const imageData = { productId: parseInt(productId), imageUrl: newImageUrl };
            await addProductImage(imageData);
            setNewImageUrl('');
            // Increment the counter to force a re-fetch and re-render
            setRefreshCounter(prev => prev + 1);
            alert('Image added successfully!');
        } catch (err) {
            console.error('Failed to add image:', err);
            alert('Failed to add image: ' + (err.response?.data?.errorMessage || 'Please try again.'));
        }
    };

    const handleRemoveImage = async (imageSino) => {
        if (window.confirm('Are you sure you want to remove this image?')) {
            try {
                await removeProductImage(imageSino);
                alert('Image removed successfully!');
                // Increment the counter to force a re-fetch and re-render
                setRefreshCounter(prev => prev + 1);
            } catch (err) {
                alert('Failed to remove image: ' + (err.response?.data?.errorMessage || 'Please try again.'));
            }
        }
    };

    if (loading) return <div className="text-center my-5">Loading product for editing...</div>;
    if (error) return <div className="alert alert-danger">{error}</div>;
    if (!formData) return <div className="alert alert-info">Product not found.</div>;

    return (
        <ProtectedRoute roles={['Seller', 'Admin']}>
            <div className="container my-4">
                <h1 className="text-center my-4">Edit Product</h1>
                <div className="row">
                    {/* Left Column for Images */}
                    <div className="col-md-5 d-flex">
                        {/* Thumbnails of all images */}
                        <div className="d-flex flex-column me-3 gap-2">
                            {/* Display the main thumbnail image as a small preview */}
                            {formData.thumbnailImage && (
                                <img
                                    src={formData.thumbnailImage}
                                    alt="Product Thumbnail"
                                    className="img-thumbnail"
                                    style={{ width: '80px', height: '80px', objectFit: 'contain', cursor: 'pointer', border: mainImage === formData.thumbnailImage ? '2px solid #007bff' : '1px solid #ddd' }}
                                    onClick={() => setMainImage(formData.thumbnailImage)}
                                />
                            )}
                            {/* Map over additional images to display them as clickable thumbnails */}
                            {formData.ProductImages && formData.ProductImages.length > 0 && formData.ProductImages.map((image, index) => (
                                <img
                                    key={image.sino}
                                    src={image.imageUrl}
                                    alt={`Product Image ${index + 1}`}
                                    className="img-thumbnail"
                                    style={{ width: '80px', height: '80px', objectFit: 'contain', cursor: 'pointer', border: mainImage === image.imageUrl ? '2px solid #007bff' : '1px solid #ddd' }}
                                    onClick={() => setMainImage(image.imageUrl)}
                                />
                            ))}
                        </div>
                        {/* Main large image display */}
                        <div className="flex-grow-1">
                            {mainImage && (
                                <img src={mainImage} alt={formData.productName} className="img-fluid" />
                            )}
                        </div>
                    </div>

                    {/* Right Column for Product Details Form */}
                    <div className="col-md-7">
                        <div className="card p-4">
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
                                    <input type="text" name="thumbnailImage" value={formData.thumbnailImage} onChange={handleChange} className="form-control" placeholder="Thumbnail Image URL" />
                                </div>

                                <div className="mb-3">
                                    <label className="form-label">Category</label>
                                    <select name="categoryId" className="form-select" value={formData.categoryId} onChange={handleChange} required>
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
                                        <option value="">Select a status</option>
                                        {productStatuses.map(status => (
                                            <option key={status.statusId} value={status.statusId}>
                                                {status.statusName}
                                            </option>
                                        ))}
                                    </select>
                                </div>
                                
                                <h5 className="mt-4">Add New Image</h5>
                                <div className="input-group mb-3">
                                    <input
                                        type="text"
                                        className="form-control"
                                        placeholder="New Image URL"
                                        value={newImageUrl}
                                        onChange={(e) => setNewImageUrl(e.target.value)}
                                    />
                                    <button className="btn btn-primary" type="button" onClick={handleAddImage} disabled={!newImageUrl}>
                                        Add
                                    </button>
                                </div>

                                {error && <div className="alert alert-danger">{error}</div>}
                                <div className="d-grid gap-2 mt-4">
                                    <button type="submit" className="btn btn-success" disabled={loading}>
                                        {loading ? 'Updating...' : 'Update Product'}
                                    </button>
                                </div>
                            </form>
                        </div>
                    </div>
                </div>
            </div>
        </ProtectedRoute>
    );
}

export default EditProductPage;