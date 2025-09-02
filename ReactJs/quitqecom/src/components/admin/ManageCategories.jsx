'use client';

import React, { useState, useEffect } from 'react';
import { getCategories, addCategory, updateCategory, deleteCategory } from '../../api/category.api';
import { useAuth } from '../../contexts/AuthContext';

function ManageCategories() {
    const [categories, setCategories] = useState([]);
    const [newCategoryName, setNewCategoryName] = useState('');
    const [editingCategory, setEditingCategory] = useState(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    const fetchCategories = async () => {
        try {
            const response = await getCategories();
            setCategories(response.data);
        } catch (err) {
            setError('Failed to load categories.');
        }
    };

    useEffect(() => {
        fetchCategories();
    }, []);

    const handleAddCategory = async (e) => {
        e.preventDefault();
        if (!newCategoryName) return;
        setLoading(true);
        setError(null);
        try {
            await addCategory({ categoryName: newCategoryName, status: 1 });
            setNewCategoryName('');
            fetchCategories();
        } catch (err) {
            setError(err.response?.data?.errorMessage || 'Failed to add category.');
        } finally {
            setLoading(false);
        }
    };

    const handleUpdateCategory = async (categoryId, newName) => {
        setLoading(true);
        setError(null);
        try {
            await updateCategory({ categoryId, categoryName: newName, status: 1 });
            setEditingCategory(null);
            fetchCategories();
        } catch (err) {
            setError(err.response?.data?.errorMessage || 'Failed to update category.');
        } finally {
            setLoading(false);
        }
    };

    const handleDeleteCategory = async (categoryId) => {
        if (window.confirm('Are you sure you want to delete this category?')) {
            setLoading(true);
            setError(null);
            try {
                await deleteCategory(categoryId);
                fetchCategories();
            } catch (err) {
                setError(err.response?.data?.errorMessage || 'Failed to delete category.');
            } finally {
                setLoading(false);
            }
        }
    };

    if (error) return <div className="alert alert-danger mt-4">{error}</div>;

    return (
        <div className="card my-4">
            <div className="card-header">
                <h2>Manage Categories</h2>
            </div>
            <div className="card-body">
                <form onSubmit={handleAddCategory} className="mb-4">
                    <div className="input-group">
                        <input type="text" className="form-control" placeholder="New Category Name" value={newCategoryName} onChange={(e) => setNewCategoryName(e.target.value)} required />
                        <button className="btn btn-success" type="submit" disabled={loading}>Add</button>
                    </div>
                </form>
                <ul className="list-group">
                    {categories.map(category => (
                        <li key={category.categoryId} className="list-group-item d-flex justify-content-between align-items-center">
                            {editingCategory?.categoryId === category.categoryId ? (
                                <div className="input-group">
                                    <input type="text" className="form-control" value={editingCategory.categoryName} onChange={(e) => setEditingCategory({ ...editingCategory, categoryName: e.target.value })} />
                                    <button className="btn btn-success" onClick={() => handleUpdateCategory(editingCategory.categoryId, editingCategory.categoryName)}>Save</button>
                                    <button className="btn btn-secondary" onClick={() => setEditingCategory(null)}>Cancel</button>
                                </div>
                            ) : (
                                <>
                                    <span>{category.categoryName}</span>
                                    <div>
                                        <button className="btn btn-warning btn-sm me-2" onClick={() => setEditingCategory(category)}>Edit</button>
                                        <button className="btn btn-danger btn-sm" onClick={() => handleDeleteCategory(category.categoryId)}>Delete</button>
                                    </div>
                                </>
                            )}
                        </li>
                    ))}
                </ul>
            </div>
        </div>
    );
}

export default ManageCategories;