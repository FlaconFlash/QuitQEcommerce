// src/components/products/ProductDetails.jsx
'use client';
import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { getProductDetails } from '../../api/product.api';
import { addToCart } from '@/api/cart.api';
import { useAuth } from '../../contexts/AuthContext';

function ProductDetails({ productId }) {
    const [product, setProduct] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [quantity, setQuantity] = useState(1);
    const { isAuthenticated, user } = useAuth();
    const router = useRouter();

    // State to manage the currently displayed main image
    const [mainImage, setMainImage] = useState('');

    useEffect(() => {
        const fetchDetails = async () => {
            try {
                const response = await getProductDetails(productId);
                setProduct(response.data);
                // Set the initial main image to the product's thumbnail
                setMainImage(response.data.thumbnailImage);
            } catch (err) {
                console.error('Failed to fetch product details:', err);
                setError('Failed to load product details.');
            } finally {
                setLoading(false);
            }
        };
        fetchDetails();
    }, [productId]);

    const handleAddToCart = async () => {
        if (!isAuthenticated || (user?.role !== 'User' && user?.role !== 'Buyer')) {
            alert('You must be logged in as a User or Buyer to add items to your cart.');
            router.push('/login');
            return;
        }
        try {
            const cartItem = {
                userId: user.id,
                productId: product.productId,
                quantity,
            };
            await addToCart(cartItem);
            alert('Product added to cart successfully!');
            router.push('/cart');
        } catch (err) {
            console.error('Failed to add to cart:', err);
            alert('Failed to add product to cart. Please try again.');
        }
    };

    if (loading) return <div className="text-center my-5">Loading...</div>;
    if (error) return <div className="alert alert-danger text-center my-5">{error}</div>;
    if (!product) return <div className="alert alert-info text-center my-5">Product not found.</div>;

    return (
        <div className="card my-4">
            <div className="card-header">
                <h1>{product.productName}</h1>
            </div>
            <div className="card-body">
                <div className="row">
                    {/* Image Gallery Column (Left side) */}
                    <div className="col-md-5 d-flex">
                        {/* Thumbnails of all images */}
                        <div className="d-flex flex-column me-3 gap-2">
                            {/* Main thumbnail always at the top of the gallery */}
                            <img
                                src={product.thumbnailImage}
                                alt={product.productName}
                                className="img-thumbnail"
                                style={{ width: '80px', height: '80px', objectFit: 'contain', cursor: 'pointer', border: mainImage === product.thumbnailImage ? '2px solid #007bff' : '1px solid #ddd' }}
                                onClick={() => setMainImage(product.thumbnailImage)}
                            />
                            {/* Map over additional images to display them as clickable thumbnails */}
                            {product.productImages?.map((image, index) => (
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
                                <img src={mainImage} alt={product.productName} className="img-fluid" />
                            )}
                        </div>
                    </div>
                    {/* Product Details Column (Right side) */}
                    <div className="col-md-7">
                        <p><strong>Description:</strong> {product.description}</p>
                        <p><strong>Price:</strong> ₹{product.price}</p>
                        <p><strong>Seller:</strong> {product.sellerName}</p>
                        <p><strong>Category:</strong> {product.categoryName}</p>
                        <p><strong>Stock:</strong> {product.stock > 0 ? `In Stock (${product.stock})` : 'Out of Stock'}</p>
                        {/* Check both authentication and user role before showing the button */}
                        {isAuthenticated && (user?.role === 'User' || user?.role === 'Buyer') && product.stock > 0 && (
                            <div className="d-flex align-items-center mt-3">
                                <input
                                    type="number"
                                    className="form-control"
                                    value={quantity}
                                    onChange={(e) => setQuantity(parseInt(e.target.value) || 1)}
                                    min="1"
                                    max={product.stock}
                                    style={{ width: '80px' }}
                                />
                                <button className="btn btn-success ms-3" onClick={handleAddToCart}>
                                    Add to Cart
                                </button>
                            </div>
                        )}
                    </div>
                </div>
            </div>
        </div>
    );
}

export default ProductDetails;