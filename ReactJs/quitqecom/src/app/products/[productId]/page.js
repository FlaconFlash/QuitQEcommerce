'use client';
import React from 'react';
import { useParams } from 'next/navigation';
import ProductDetails from '@/components/products/ProductDetails';

export default function ProductDetailsPage() {
    const params = useParams();
    const { productId } = params;
    return <ProductDetails productId={productId} />;
}