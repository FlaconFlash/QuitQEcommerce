'use client';
import React from 'react';
import AdminLayout from '../../../components/common/AdminLayout';
import ManageUsers from '../../../components/admin/ManageUsers';

export default function AdminUsersPage() {
    return (
        <AdminLayout pageTitle="Manage Users">
            <ManageUsers />
        </AdminLayout>
    );
}