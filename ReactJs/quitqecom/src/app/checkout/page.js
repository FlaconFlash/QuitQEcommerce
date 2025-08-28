'use client';
import React from 'react';
import Checkout from '../../components/cart/Checkout';
import ProtectedRoute from '../../components/common/ProtectedRoute';

export default function CheckoutPage() {
  return <ProtectedRoute roles={['User', 'Buyer']}><Checkout /></ProtectedRoute>;
}