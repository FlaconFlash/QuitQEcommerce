'use client';
import React from 'react';
import { useParams } from 'next/navigation';
import UserProfile from '../../components/profile/UserProfile';
import ProtectedRoute from '../../components/common/ProtectedRoute';

export default function UserProfilePage() {
  const params = useParams();
  const { userId } = params;
  return <ProtectedRoute roles={['User', 'Admin']}><UserProfile userId={userId} /></ProtectedRoute>;
}