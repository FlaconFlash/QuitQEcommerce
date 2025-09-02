'use client';
import React from 'react';
import AdminLayout from '../../../components/common/AdminLayout';
import ManageSellers from '../../../components/admin/ManageSellers';

export default function AdminSellersPage() {
    return (
        <AdminLayout pageTitle="Manage Sellers">
            <ManageSellers />
        </AdminLayout>
    );
}