'use client';
import React from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import ProtectedRoute from './ProtectedRoute';

const navLinks = [
    { name: 'My Products', href: '/seller/products' },
    { name: 'Orders', href: '/seller/orders' },
];

function SellerLayout({ children, pageTitle }) {
    const pathname = usePathname();
    return (
        <ProtectedRoute roles={['Seller']}>
            <div className="admin-layout-wrapper">
                <aside className="admin-sidebar">
                    <div className="admin-sidebar-header">
                        <Link href="/seller/products" className="d-flex align-items-center text-white text-decoration-none">
                            <span className="fs-4 fw-bold">Seller Panel</span>
                        </Link>
                    </div>
                    <ul className="nav nav-pills flex-column mb-auto">
                        {navLinks.map((link) => (
                            <li key={link.name} className="nav-item">
                                <Link href={link.href} className={`nav-link text-white ${pathname === link.href ? 'active-link' : ''}`}>
                                    {link.name}
                                </Link>
                            </li>
                        ))}
                    </ul>
                </aside>
                <main className="admin-main-content">
                    <h2 className="admin-page-title">{pageTitle}</h2>
                    <hr />
                    {children}
                </main>
            </div>
        </ProtectedRoute>
    );
}

export default SellerLayout;