'use client';
import React from 'react';
import AdminLayout from '../../../components/common/AdminLayout';
import ManageCategories from '../../../components/admin/ManageCategories';

export default function AdminCategoriesPage() {
    return (
        <AdminLayout pageTitle="Manage Categories">
            <ManageCategories />
        </AdminLayout>
    );
}