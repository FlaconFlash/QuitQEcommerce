'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { getCategories } from '@/api/category.api';
import { searchProducts } from '@/api/product.api';
import { useAuth } from '../contexts/AuthContext'; // Import useAuth hook

// Custom component for a smaller, sleeker welcome message
const WelcomeMessage = ({ username }) => (
    // UPDATED: Reduced font size and margins for a more subtle greeting
    <div className="text-center my-3">
        <h1 className="h4 fw-bold">Welcome, {username}!</h1>
        <p className="text-muted">Explore our curated collection below.</p>
    </div>
);

// Removed the CategoryCard component as the section will be deleted
// const CategoryCard = ({ category, imageUrl }) => (
//     <Link href={`/products?categoryId=${category.categoryId}`} className="category-card-with-image text-center text-decoration-none h-100 p-3">
//         <div className="rounded-circle overflow-hidden d-inline-block p-1 bg-light shadow-sm mb-3" style={{ width: '100px', height: '100px' }}>
//             <img src={imageUrl} alt={category.categoryName} className="img-fluid" style={{ objectFit: 'cover', width: '100%', height: '100%' }} />
//         </div>
//         <h5 className="card-title text-dark">{category.categoryName}</h5>
//     </Link>
// );

export default function Home() {
    const { user, isAuthenticated } = useAuth(); // Use auth context to get user info
    const [categories, setCategories] = useState([]);
    const [featuredProducts, setFeaturedProducts] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    // Placeholder image URLs for categories (no longer needed, but kept for context)
    // const categoryImages = {
    //     'Electronics': 'https://placehold.co/100x100/A0E7E5/000000?text=E',
    //     'Clothing': 'https://placehold.co/100x100/FFC9A0/000000?text=C',
    //     'Books': 'https://placehold.co/100x100/FFD8D8/000000?text=B',
    //     'Home Appliances': 'https://placehold.co/100x100/E5D9F2/000000?text=H',
    //     'Groceries': 'https://placehold.co/100x100/FAD2E1/000000?text=G',
    //     'Other': 'https://placehold.co/100x100/D4E0F9/000000?text=O',
    // };

    useEffect(() => {
        const fetchData = async () => {
            try {
                // Fetch categories
                // const categoriesResponse = await getCategories();
                // setCategories(categoriesResponse.data);

                // Fetch featured products (e.g., first 4 products)
                const productsResponse = await searchProducts({ pageNumber: 1, pageSize: 4 });
                setFeaturedProducts(productsResponse.data.items);

            } catch (err) {
                console.error('Failed to fetch home page data:', err);
                setError('Failed to load home page content. Please try again.');
            } finally {
                setLoading(false);
            }
        };

        fetchData();
    }, []);

    if (loading) return <div className="text-center my-5">Loading homepage...</div>;
    if (error) return <div className="alert alert-danger">{error}</div>;

    return (
        <div className="home-page">
            {isAuthenticated && <WelcomeMessage username={user.username} />}

            {/* Hero Section */}
            <section className="hero-section text-center py-5 mb-5 rounded-lg shadow-sm" style={{ 
                backgroundImage: 'url(https://placehold.co/1200x400/E0F2F7/007bff?text=SUMMER+SALE)',
                backgroundSize: 'cover',
                backgroundPosition: 'center',
                color: 'white',
                minHeight: '350px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                position: 'relative', 
                overflow: 'hidden', 
                borderRadius: '15px'
            }}>
                {/* CORRECTED: The hero section text needs to be properly centered and styled */}
                <div className="d-flex flex-column align-items-center justify-content-center h-100" style={{ zIndex: 1, textShadow: '2px 2px 4px rgba(0,0,0,0.4)' }}>
                    <h1 className="display-1 fw-bold text-dark mb-2" style={{ fontSize: '4.5rem' }}>SUMMER SALE</h1>
                    <p className="lead fw-bold text-dark mb-4">Shop events at up to 80% off</p>
                    <Link href="/products" className="btn btn-light btn-lg mt-3">Shop Now</Link>
                </div>
            </section>

            {/* REMOVED: The entire "Shop by Category" section */}

            {/* Featured Daily Deals Section */}
            <section className="featured-products-section mb-5">
                <h2 className="text-center mb-4">Featured Daily Deals</h2>
                <div className="row g-4">
                    {featuredProducts.length > 0 ? (
                        featuredProducts.map(product => (
                            <div key={product.productId} className="col-md-3">
                                <Link href={`/products/${product.productId}`} className="card product-card text-decoration-none h-100">
                                    <img src={product.thumbnailImage || `https://placehold.co/300x200/cccccc/333333?text=No+Image`} 
                                         className="card-img-top" alt={product.productName} 
                                         onError={(e) => { e.target.onerror = null; e.target.src = `https://placehold.co/300x200/cccccc/333333?text=No+Image`; }}
                                    />
                                    <div className="card-body">
                                        <h5 className="card-title">{product.productName}</h5>
                                        <p className="card-text">₹{product.price.toFixed(2)}</p>
                                        <p className="card-text text-muted">{product.categoryName}</p>
                                    </div>
                                </Link>
                            </div>
                        ))
                    ) : (
                        <div className="col-12 text-center">No featured products found.</div>
                    )}
                </div>
            </section>
        </div>
    );
}