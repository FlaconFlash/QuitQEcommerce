'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { getSellerProfile, updateSellerProfile } from '../../api/seller.api';
import { useAuth } from '../../contexts/AuthContext';

function SellerProfile({ sellerId }) {
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [isEditing, setIsEditing] = useState(false);
  const router = useRouter();
  const { user } = useAuth();

  useEffect(() => {
    const fetchProfile = async () => {
      try {
        const response = await getSellerProfile(sellerId);
        setProfile(response.data);
      } catch (err) {
        console.error('Failed to fetch seller profile:', err);
        setError('Failed to load seller profile. ' + (err.response?.data?.errorMessage || ''));
      } finally {
        setLoading(false);
      }
    };
    if (sellerId) {
      fetchProfile();
    }
  }, [sellerId]);

  const handleUpdate = async (e) => {
    e.preventDefault();
    try {
      const updatedData = { ...profile };
      await updateSellerProfile(updatedData);
      alert('Profile updated successfully!');
      setIsEditing(false);
    } catch (err) {
      console.error('Update failed:', err);
      setError('Failed to update profile. ' + (err.response?.data?.errorMessage || ''));
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setProfile(prev => ({ ...prev, [name]: value }));
  };

  if (loading) return <div className="text-center my-5">Loading profile...</div>;
  if (error) return <div className="alert alert-danger text-center my-5">{error}</div>;
  if (!profile) return <div className="alert alert-info text-center my-5">Profile not found.</div>;

  return (
    <div className="card p-4 mx-auto" style={{ maxWidth: '600px' }}>
      <h2 className="card-title text-center">Seller Profile</h2>
      {isEditing ? (
        <form onSubmit={handleUpdate}>
          <div className="mb-3">
            <label className="form-label">Shop Name</label>
            <input type="text" name="shopName" value={profile.shopName} onChange={handleChange} className="form-control" />
          </div>
          <div className="mb-3">
            <label className="form-label">Phone</label>
            <input type="tel" name="phone" value={profile.phone} onChange={handleChange} className="form-control" />
          </div>
          <button type="submit" className="btn btn-primary me-2">Save Changes</button>
          <button type="button" className="btn btn-secondary" onClick={() => setIsEditing(false)}>Cancel</button>
        </form>
      ) : (
        <div>
          <p><strong>Username:</strong> {profile.username}</p>
          <p><strong>Shop Name:</strong> {profile.shopName}</p>
          <p><strong>Email:</strong> {profile.email}</p>
          <p><strong>Phone:</strong> {profile.phone}</p>
          <button onClick={() => setIsEditing(true)} className="btn btn-primary">Edit Profile</button>
        </div>
      )}
    </div>
  );
}

export default SellerProfile;