'use client';
import React, { useState } from 'react';
import Link from 'next/link';
import { useAuth } from '../../contexts/AuthContext';
import { useRouter } from 'next/navigation';

function Navbar() {
    const { user, isAuthenticated, role, logout } = useAuth();
    const [searchTerm, setSearchTerm] = useState('');
    const router = useRouter();

    const handleSearch = (e) => {
        e.preventDefault();
        if (searchTerm.trim()) {
            router.push(`/products?search=${encodeURIComponent(searchTerm.trim())}`);
            setSearchTerm('');
        }
    };

    const homeLink = (isAuthenticated && role === 'Admin') ? '/admin/users' : '/';

    return (
        <nav className="navbar navbar-expand-lg navbar-dark bg-dark">
            <div className="container-fluid">
                <Link href={homeLink} className="navbar-brand fw-bold fs-4">QuitQEcom</Link>
                <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
                    <span className="navbar-toggler-icon"></span>
                </button>
                <div className="collapse navbar-collapse" id="navbarNav">
                    <ul className="navbar-nav me-auto mb-2 mb-lg-0">
                        {!(isAuthenticated && (role === 'Admin' || role === 'Seller')) && (
                            <li className="nav-item">
                                <Link href="/products" className="nav-link">Products</Link>
                            </li>
                        )}
                        {isAuthenticated && (role === 'User' || role === 'Buyer') && (
                            <li className="nav-item">
                                <Link href="/cart" className="nav-link">Cart</Link>
                            </li>
                        )}
                        {isAuthenticated && (role === 'User' || role === 'Buyer') && (
                            <li className="nav-item">
                                <Link href="/orders" className="nav-link">Orders</Link>
                            </li>
                        )}
                    </ul>
                    {!(isAuthenticated && (role === 'Admin' || role === 'Seller')) && (
                        <form className="d-flex me-3" onSubmit={handleSearch}>
                            <input
                                className="form-control me-2"
                                type="search"
                                placeholder="Search products"
                                aria-label="Search"
                                value={searchTerm}
                                onChange={(e) => setSearchTerm(e.target.value)}
                            />
                            <button className="btn btn-outline-light" type="submit">Search</button>
                        </form>
                    )}
                    <ul className="navbar-nav">
                        {!isAuthenticated ? (
                            <>
                                <li className="nav-item">
                                    <Link href="/login" className="btn btn-outline-light me-2">Login</Link>
                                </li>
                                <li className="nav-item">
                                    <Link href="/register" className="btn btn-light">Register</Link>
                                </li>
                            </>
                        ) : (
                            <>
                                {isAuthenticated && role === 'Admin' && (
                                    <li className="nav-item">
                                        <Link href="/admin/users" className="nav-link">Admin Dashboard</Link>
                                    </li>
                                )}
                                {isAuthenticated && role === 'Seller' && (
                                    <li className="nav-item">
                                        <Link href="/seller/products" className="nav-link">Seller Dashboard</Link>
                                    </li>
                                )}
                                <li className="nav-item d-flex align-items-center text-white me-2">
                                    <span>Welcome, {user.username}</span>
                                </li>
                                <li className="nav-item">
                                    <button onClick={logout} className="btn btn-outline-light">Logout</button>
                                </li>
                            </>
                        )}
                    </ul>
                </div>
            </div>
        </nav>
    );
}

export default Navbar;