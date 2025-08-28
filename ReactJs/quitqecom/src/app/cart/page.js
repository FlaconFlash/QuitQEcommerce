'use client';
import React from 'react';
import Cart from '../../components/cart/Cart';
import ProtectedRoute from '../../components/common/ProtectedRoute';

export default function CartPage() {
  return <ProtectedRoute roles={['User', 'Buyer']}><Cart /></ProtectedRoute>;
}