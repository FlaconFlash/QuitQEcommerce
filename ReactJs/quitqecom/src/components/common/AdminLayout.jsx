'use client';
import React, { useState } from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import ProtectedRoute from './ProtectedRoute';

const navLinks = [
    { name: 'Users', href: '/admin/users', icon: 'M8 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6zm2-3a2 2 0 1 1-4 0 2 2 0 0 1 4 0zm4 8c0 1-1 1-1 1H3s-1 0-1-1 1-4 6-4 6 3 6 4zm-1-.004c-.001-.246-.154-.986-.832-1.664C11.516 10.68 10.289 10 8 10c-2.29 0-3.516.68-4.168 1.332-.678.678-.83 1.418-.832 1.664h10z' },
    { name: 'Sellers', href: '/admin/sellers', icon: 'M13.5 1a1.5 1.5 0 1 0 0 3 1.5 1.5 0 0 0 0-3zM11 2.5a2.5 2.5 0 1 1 .634 4.885A8.956 8.956 0 0 1 8 13.978 8.956 8.956 0 0 1 4.366 7.385 2.5 2.5 0 1 1 5.068 5.61A6.958 6.958 0 0 0 8 12.215a6.958 6.958 0 0 0 2.932-6.605zM8 0a8 8 0 1 0 0 16A8 8 0 0 0 8 0z' },
    { name: 'Categories', href: '/admin/categories', icon: 'M2.5 3A1.5 1.5 0 0 0 1 4.5v.793c.026.009.051.02.076.032L7.682 11.4l1.325 1.325 5.21-.065zm-.217 1a.5.5 0 0 1 .5-.5h13a.5.5 0 0 1 .5.5v.793c-.026.009-.051.02-.076.032L10.32 11.4l-1.325 1.325L3.13 6.697A.5.5 0 0 1 2.5 6.293zM11.66 12.5a.5.5 0 0 1 .5-.5h1.5a.5.5 0 0 1 .5.5v3a.5.5 0 0 1-.5.5h-1.5a.5.5 0 0 1-.5-.5v-3zM15 12.5a.5.5 0 0 1 .5-.5h.5a.5.5 0 0 1 .5.5v3a.5.5 0 0 1-.5.5h-.5a.5.5 0 0 1-.5-.5v-3z' },
    { name: 'Region Management', href: '/admin/addresses', icon: 'M12 11.5a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2a.5.5 0 0 1 .5-.5zm-4 0a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2a.5.5 0 0 1 .5-.5zm8 0a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2a.5.5 0 0 1 .5-.5zM5 12.5a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2a.5.5 0 0 1 .5-.5z' },
];

function AdminLayout({ children, pageTitle }) {
    const pathname = usePathname();
    const [isSidebarOpen, setIsSidebarOpen] = useState(false);

    return (
        <ProtectedRoute roles={['Admin']}>
            <div className="admin-layout-wrapper">
                <aside className={`admin-sidebar ${isSidebarOpen ? 'show' : ''}`}>
                    <div className="admin-sidebar-header">
                        <Link href="/admin/users" className="d-flex align-items-center text-white text-decoration-none">
                            <span className="fs-4 fw-bold">Admin Panel</span>
                        </Link>
                    </div>
                    <ul className="nav nav-pills flex-column mb-auto">
                        {navLinks.map((link) => (
                            <li key={link.name} className="nav-item">
                                <Link href={link.href} className={`nav-link text-white ${pathname === link.href ? 'active-link' : ''}`}>
                                    <svg className="bi me-2" width="16" height="16" fill="currentColor">
                                        <path d={link.icon}></path>
                                    </svg>
                                    {link.name}
                                </Link>
                            </li>
                        ))}
                    </ul>
                </aside>
                <main className="admin-main-content">
                    {/* NEW: Mobile Toggle Button */}
                    <button 
                        className="btn btn-primary d-md-none mb-3" 
                        onClick={() => setIsSidebarOpen(!isSidebarOpen)}
                    >
                        Toggle Menu
                    </button>
                    <h2 className="admin-page-title">{pageTitle}</h2>
                    <hr />
                    {children}
                </main>
            </div>
        </ProtectedRoute>
    );
}

export default AdminLayout;