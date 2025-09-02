'use client';
import React, { useState, useEffect, useRef } from 'react';
import { useRouter } from 'next/navigation';
import { getProductDetails } from '../../api/product.api';
import { addToCart } from '@/api/cart.api';
import { useAuth } from '../../contexts/AuthContext';
import styles from './ProductDetails.module.css'; // We will create this CSS file

function ProductDetails({ productId }) {
    const [product, setProduct] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [quantity, setQuantity] = useState(1);
    const { isAuthenticated, user } = useAuth();
    const router = useRouter();
    
    // State to manage the active image index
    const [activeImageIndex, setActiveImageIndex] = useState(0);
    
    const defaultImage = 'https://placehold.co/600x400/E0F2F7/007bff?text=No+Image';

    // Refs for gesture detection
    const imageContainerRef = useRef(null);
    const [startX, setStartX] = useState(0);
    const [isSwiping, setIsSwiping] = useState(false);

    useEffect(() => {
        const fetchDetails = async () => {
            try {
                const response = await getProductDetails(productId);
                setProduct(response.data);
                // Reset active image index on product change
                setActiveImageIndex(0);
            } catch (err) {
                console.error('Failed to fetch product details:', err);
                setError('Failed to load product details.');
            } finally {
                setLoading(false);
            }
        };
        fetchDetails();
    }, [productId]);

    const handleNextImage = () => {
        if (!product) return;
        const totalImages = (product.productImages?.length || 0) + 1;
        setActiveImageIndex((prevIndex) => (prevIndex + 1) % totalImages);
    };

    const handlePrevImage = () => {
        if (!product) return;
        const totalImages = (product.productImages?.length || 0) + 1;
        setActiveImageIndex((prevIndex) => (prevIndex - 1 + totalImages) % totalImages);
    };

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

    // Determine the main image to display
    let mainImageUrl = defaultImage;
    if (product) {
        if (activeImageIndex === 0) {
            mainImageUrl = product.thumbnailImage || defaultImage;
        } else if (product.productImages && product.productImages.length >= activeImageIndex) {
            mainImageUrl = product.productImages[activeImageIndex - 1]?.imageUrl || defaultImage;
        }
    }

    // Gesture Handlers
    const handleGestureStart = (e) => {
        setIsSwiping(true);
        setStartX(e.clientX || e.touches[0].clientX);
    };

    const handleGestureMove = (e) => {
        if (!isSwiping) return;
        const currentX = e.clientX || e.touches[0].clientX;
        const deltaX = startX - currentX;
        // Optional: add a visual drag effect here if desired
    };

    const handleGestureEnd = (e) => {
        if (!isSwiping) return;
        const endX = e.clientX || e.changedTouches[0].clientX;
        const deltaX = startX - endX;
        const swipeThreshold = 50;

        if (Math.abs(deltaX) > swipeThreshold) {
            if (deltaX > 0) {
                handleNextImage(); // Swipe left
            } else {
                handlePrevImage(); // Swipe right
            }
        }
        setIsSwiping(false);
    };


    if (loading) return <div className="text-center my-5">Loading...</div>;
    if (error) return <div className="alert alert-danger text-center my-5">{error}</div>;
    if (!product) return <div className="alert alert-info text-center my-5">Product not found.</div>;

    return (
        <div className="d-flex justify-content-center">
            <div className="card my-4 p-4" style={{ maxWidth: '900px' }}>
                <div className="row">
                    {/* Left Column: Image Gallery */}
                    <div className="col-md-6">
                        <div className="row">
                            {/* Main Image with Gesture Handlers */}
                            <div 
                                className={`col-12 mb-3 ${styles.imageContainer}`}
                                onMouseDown={handleGestureStart}
                                onMouseMove={handleGestureMove}
                                onMouseUp={handleGestureEnd}
                                onMouseLeave={() => isSwiping && setIsSwiping(false)} // End swipe if mouse leaves
                                onTouchStart={handleGestureStart}
                                onTouchMove={handleGestureMove}
                                onTouchEnd={handleGestureEnd}
                                ref={imageContainerRef}
                            >
                                <img 
                                    src={mainImageUrl} 
                                    alt={product.productName} 
                                    className={`img-fluid rounded ${styles.productImage}`}
                                />
                            </div>
                            {/* Thumbnails */}
                            <div className="col-12 d-flex flex-wrap gap-2">
                                {/* Main thumbnail as a clickable thumbnail */}
                                <img
                                    src={product.thumbnailImage || defaultImage}
                                    alt="Product Thumbnail"
                                    className={`img-thumbnail p-1 ${activeImageIndex === 0 ? 'border-primary border-2' : ''}`}
                                    style={{ width: '80px', height: '80px', objectFit: 'contain', cursor: 'pointer' }}
                                    onClick={() => setActiveImageIndex(0)}
                                />
                                {/* Additional images */}
                                {product.productImages?.map((image, index) => (
                                    <img
                                        key={image.sino}
                                        src={image.imageUrl}
                                        alt={`Product Image ${index + 1}`}
                                        className={`img-thumbnail p-1 ${activeImageIndex === index + 1 ? 'border-primary border-2' : ''}`}
                                        style={{ width: '80px', height: '80px', objectFit: 'contain', cursor: 'pointer' }}
                                        onClick={() => setActiveImageIndex(index + 1)}
                                    />
                                ))}
                            </div>
                        </div>
                    </div>

                    {/* Right Column: Product Details and Add to Cart */}
                    <div className="col-md-6 d-flex flex-column gap-3">
                        <div>
                            <h1 className="fw-bold">{product.productName}</h1>
                            <h2 className="text-primary">₹{product.price.toFixed(2)}</h2>
                            
                            <p>{product.description}</p>
                            
                            <hr />

                            <p><strong>Seller:</strong> {product.sellerName}</p>
                            <p><strong>Category:</strong> {product.categoryName}</p>
                            <p><strong>Stock:</strong> {product.stock > 0 ? `In Stock (${product.stock})` : 'Out of Stock'}</p>
                        </div>

                        {/* Add to Cart Section */}
                        {isAuthenticated && (user?.role === 'User' || user?.role === 'Buyer') && product.stock > 0 && (
                            <div>
                                <div className="d-flex align-items-center mb-3">
                                    <label htmlFor="quantity-input" className="form-label me-3">Quantity:</label>
                                    <div className="input-group" style={{ width: '150px' }}>
                                        <button 
                                            className="btn btn-outline-secondary" 
                                            type="button" 
                                            onClick={() => setQuantity(prev => Math.max(1, prev - 1))}
                                            disabled={quantity <= 1}
                                        >-</button>
                                        <input
                                            id="quantity-input"
                                            type="number"
                                            className="form-control text-center"
                                            value={quantity}
                                            onChange={(e) => setQuantity(parseInt(e.target.value) || 1)}
                                            min="1"
                                            max={product.stock}
                                        />
                                        <button 
                                            className="btn btn-outline-secondary" 
                                            type="button" 
                                            onClick={() => setQuantity(prev => Math.min(product.stock, prev + 1))}
                                            disabled={quantity >= product.stock}
                                        >+</button>
                                    </div>
                                </div>
                                <button className="btn btn-primary btn-lg w-100" onClick={handleAddToCart}>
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