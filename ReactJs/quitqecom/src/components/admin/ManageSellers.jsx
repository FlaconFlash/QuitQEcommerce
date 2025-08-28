'use client';

import React, { useState, useEffect } from 'react';
import { useAuth } from '@/contexts/AuthContext';
import { getAllSellers, deleteSeller } from '@/api/seller.api';
import ProtectedRoute from '../common/ProtectedRoute';

function ManageSellers() {
  const [sellers, setSellers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const { user } = useAuth();

  const fetchSellers = async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await getAllSellers();
      setSellers(response.data);
    } catch (err) {
      console.error('Failed to fetch sellers:', err);
      setError(err.response?.data?.errorMessage || 'Failed to load sellers.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSellers();
  }, []);

  const handleDeleteSeller = async (sellerId) => {
    if (window.confirm('Are you sure you want to delete this seller?')) {
      try {
        await deleteSeller(sellerId);
        alert('Seller deleted successfully!');
        fetchSellers(); // Refresh the list
      } catch (err) {
        alert('Failed to delete seller: ' + (err.response?.data?.errorMessage || 'Please try again.'));
      }
    }
  };

  if (loading) return <div className="text-center my-5">Loading sellers...</div>;
  if (error) return <div className="alert alert-danger mt-4">{error}</div>;

  return (
    <ProtectedRoute roles={['Admin']}>
      <div className="card my-4">
        <div className="card-header">
          <h2>Manage Sellers</h2>
        </div>
        <div className="card-body">
          <ul className="list-group">
            {sellers.map(s => (
              <li key={s.sellerId} className="list-group-item d-flex justify-content-between align-items-center">
                <span><strong>{s.sellerName}</strong> ({s.email})</span>
                <button className="btn btn-danger btn-sm" onClick={() => handleDeleteSeller(s.sellerId)}>Delete</button>
              </li>
            ))}
          </ul>
        </div>
      </div>
    </ProtectedRoute>
  );
}

export default ManageSellers;