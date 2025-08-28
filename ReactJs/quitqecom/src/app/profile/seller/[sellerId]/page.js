'use client';
import React from 'react';
import { useParams } from 'next/navigation';

import SellerProfile from '../../../../components/profile/SellerProfile';

import ProtectedRoute from '../../../../components/common/ProtectedRoute';

export default function SellerProfilePage() {
  const params = useParams();
  const { sellerId } = params;
  return <ProtectedRoute roles={['Seller', 'Admin']}><SellerProfile sellerId={sellerId} /></ProtectedRoute>;
}