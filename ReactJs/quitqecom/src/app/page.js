'use client';
import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { getCategories } from '@/api/category.api';
import { searchProducts } from '@/api/product.api';
import { useAuth } from '../contexts/AuthContext'; // Import useAuth hook
import { useRouter } from 'next/navigation'; // Import useRouter

// Custom component for a smaller, sleeker welcome message
const WelcomeMessage = ({ username }) => (
    // UPDATED: Reduced font size and margins for a more subtle greeting
    <div className="text-center my-3">
        <h1 className="h4 fw-bold">Welcome, {username}!</h1>
        <p className="text-muted">Explore our curated collection below.</p>
    </div>
);

export default function Home() {
    const { user, isAuthenticated, role } = useAuth(); // Use auth context to get user info
    const [categories, setCategories] = useState([]);
    const [featuredProducts, setFeaturedProducts] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const router = useRouter();

    useEffect(() => {
        // Redirect logic for authenticated users
        if (isAuthenticated) {
            if (role === 'Admin') {
                router.push('/admin/users');
                return;
            }
            if (role === 'Seller') {
                router.push('/seller/products');
                return;
            }
        }

        // Fetch public data if not authenticated or if user role is 'User'
        const fetchData = async () => {
            try {
                const productsResponse = await searchProducts({ pageNumber: 1, pageSize: 4 });
                setFeaturedProducts(productsResponse.data.items);
            } catch (err) {
                console.error('Failed to fetch home page data:', err);
                setError('Failed to load home page content. Please try again.');
            } finally {
                setLoading(false);
            }
        };

        if (!isAuthenticated || role === 'User' || role === 'Buyer') {
            fetchData();
        } else {
            setLoading(false);
        }
    }, [isAuthenticated, role, router]);

    if (loading) return <div className="text-center my-5">Loading homepage...</div>;
    if (error) return <div className="alert alert-danger">{error}</div>;

    // Do not render the main content if a redirect is pending
    if (isAuthenticated && (role === 'Admin' || role === 'Seller')) {
        return null;
    }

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
                <div className="d-flex flex-column align-items-center justify-content-center h-100" style={{ zIndex: 1, textShadow: '2px 2px 4px rgba(0,0,0,0.4)' }}>
                    <h1 className="display-1 fw-bold text-dark mb-2" style={{ fontSize: '4.5rem' }}>SUMMER SALE</h1>
                    <p className="lead fw-bold text-dark mb-4">Shop events at up to 80% off</p>
                    <Link href="/products" className="btn btn-light btn-lg mt-3">Shop Now</Link>
                </div>
            </section>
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