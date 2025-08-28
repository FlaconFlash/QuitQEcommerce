'use client';

import React from 'react';
// useAuth hook is imported but not used directly for redirection in this component anymore.
// It might be used by child components like ProductList if they need auth context.
import { useAuth } from '../../contexts/AuthContext'; 
import ProductList from '../../components/products/ProductList';

/**
 * ProductsPage component serves as the entry point for the public product catalog.
 * It renders the ProductList component.
 *
 * Previously, there was a redirection logic here for sellers to their dashboard.
 * This has been removed because the main /products page should display the general catalog
 * for all users, including sellers. Seller-specific product management is handled
 * via the /seller/products route, which is accessed from the Seller Dashboard.
 */
export default function ProductsPage() {
  // The useAuth hook is imported, but its role property is not used here for redirection.
  // This ensures that all users (including sellers) can view the general product catalog.
  // const { role } = useAuth(); 
  // const router = useRouter();

  // The useEffect for redirection has been removed from this component.
  // useEffect(() => {
  //   if (role === 'Seller') {
  //     router.push('/seller/dashboard');
  //   }
  // }, [role, router]);

  return <ProductList />;
}