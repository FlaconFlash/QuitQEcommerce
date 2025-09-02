'use client';
import React from 'react';
import AdminLayout from '../../../components/common/AdminLayout';
import ManageRegions from '@/components/admin/ManageRegion';

export default function AdminRegionsPage() {
    return (
        <AdminLayout pageTitle="Region Management">
            <ManageRegions />
        </AdminLayout>
    );
}