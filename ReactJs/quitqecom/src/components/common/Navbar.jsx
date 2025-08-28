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
  
  return (
    <nav className="navbar navbar-expand-lg navbar-light bg-light">
      <div className="container-fluid">
        <Link href="/" className="navbar-brand">QuitQEcom</Link>
        <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
          <span className="navbar-toggler-icon"></span>
        </button>
        <div className="collapse navbar-collapse" id="navbarNav">
          <ul className="navbar-nav me-auto mb-2 mb-lg-0">
            <li className="nav-item">
              <Link href="/" className="nav-link">Home</Link>
            </li>
            <li className="nav-item">
              <Link href="/products" className="nav-link">Products</Link>
            </li>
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
            {/* Seller Dashboard Link */}
            {isAuthenticated && role === 'Seller' && (
              <li className="nav-item">
                <Link href="/seller/dashboard" className="nav-link">Seller Dashboard</Link>
              </li>
            )}
            {/* Admin Dashboard Link */}
            {isAuthenticated && role === 'Admin' && (
              <li className="nav-item">
                <Link href="/admin/dashboard" className="nav-link">Admin Dashboard</Link>
              </li>
            )}
          </ul>
          {/* Search Form */}
          <form className="d-flex" onSubmit={handleSearch}>
            <input
              className="form-control me-2"
              type="search"
              placeholder="Search products"
              aria-label="Search"
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
            />
            <button className="btn btn-outline-success" type="submit">Search</button>
          </form>
          <ul className="navbar-nav">
            {!isAuthenticated ? (
              <>
                <li className="nav-item">
                  <Link href="/login" className="nav-link">Login</Link>
                </li>
                <li className="nav-item">
                  <Link href="/register" className="nav-link">Register</Link>
                </li>
              </>
            ) : (
              <>
                <li className="nav-item">
                  {/* REMOVED: Welcome message from Navbar */}
                </li>
                {role === 'Seller' && <li className="nav-item"><Link href={`/profile/seller/${user.id}`} className="nav-link">My Profile</Link></li>}
                {role === 'User' && <li className="nav-item"><Link href={`/profile/user/${user.id}`} className="nav-link">My Profile</Link></li>}
                <li className="nav-item">
                  <a className="nav-link" onClick={logout} style={{ cursor: 'pointer' }}>Logout</a>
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