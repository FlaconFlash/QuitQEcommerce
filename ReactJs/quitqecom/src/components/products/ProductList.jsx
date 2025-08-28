'use client';
import React, { useState, useEffect } from 'react';
import { searchProducts } from '../../api/product.api';
import { getCategories } from '../../api/category.api';
import Link from 'next/link';

function ProductList() {
    const [products, setProducts] = useState([]);
    const [categories, setCategories] = useState([]);
    const [loading, setLoading] = useState(true);
    // UPDATED: pageSize changed to 8 for a clean 4-column grid layout
    const [pagination, setPagination] = useState({ pageNumber: 1, pageSize: 8, totalCount: 0 });
    const [searchTerm, setSearchTerm] = useState('');
    const [selectedCategory, setSelectedCategory] = useState(null);
    const [minPrice, setMinPrice] = useState('');
    const [maxPrice, setMaxPrice] = useState('');
    const [error, setError] = useState('');

    const fetchCategories = async () => {
        try {
            const response = await getCategories();
            setCategories(response.data);
        } catch (err) {
            console.error("Failed to fetch categories:", err);
        }
    };

    const fetchProducts = async (page = 1) => {
        setLoading(true);
        setError('');
        try {
            const searchData = {
                searchTerm,
                pageNumber: page,
                pageSize: pagination.pageSize,
                categoryId: selectedCategory,
                minPrice: minPrice ? parseFloat(minPrice) : null,
                maxPrice: maxPrice ? parseFloat(maxPrice) : null,
            };
            const response = await searchProducts(searchData);
            setProducts(response.data.items);
            setPagination({ ...pagination, pageNumber: response.data.pageNumber, totalCount: response.data.totalCount });
        } catch (err) {
            console.error("Failed to fetch products:", err);
            setError("Failed to load products. Please try again.");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchCategories();
        fetchProducts();
    }, []);

    const handleSearch = (e) => {
        e.preventDefault();
        fetchProducts();
    };

    const handleFilterChange = () => {
        fetchProducts();
    };

    const totalPages = Math.ceil(pagination.totalCount / pagination.pageSize);

    return (
        <div className="container">
            <h1 className="my-4 text-center">Product Catalog</h1>

            <div className="row">
                {/* Filter Sidebar */}
                <div className="col-md-2">
                    <div className="card p-3 mb-4">
                        <h5>Filters</h5>
                        <hr />
                        <div className="mb-3">
                            <h6 className="fw-bold">Categories</h6>
                            <div className="list-group">
                                <button
                                    type="button"
                                    className={`list-group-item list-group-item-action ${!selectedCategory ? 'active' : ''}`}
                                    onClick={() => { setSelectedCategory(null); handleFilterChange(); }}
                                >
                                    All Categories
                                </button>
                                {categories.map(cat => (
                                    <button
                                        key={cat.categoryId}
                                        type="button"
                                        className={`list-group-item list-group-item-action ${selectedCategory === cat.categoryId ? 'active' : ''}`}
                                        onClick={() => { setSelectedCategory(cat.categoryId); handleFilterChange(); }}
                                    >
                                        {cat.categoryName}
                                    </button>
                                ))}
                            </div>
                        </div>
                        <div className="mb-3">
                            <h6 className="fw-bold">Price</h6>
                            <div className="d-flex align-items-center">
                                <input
                                    type="number"
                                    className="form-control me-2"
                                    placeholder="Min"
                                    value={minPrice}
                                    onChange={(e) => setMinPrice(e.target.value)}
                                    onBlur={handleFilterChange}
                                />
                                to
                                <input
                                    type="number"
                                    className="form-control ms-2"
                                    placeholder="Max"
                                    value={maxPrice}
                                    onChange={(e) => setMaxPrice(e.target.value)}
                                    onBlur={handleFilterChange}
                                />
                            </div>
                        </div>
                    </div>
                </div>

                {/* Main Content Area */}
                <div className="col-md-10">
                    <form onSubmit={handleSearch} className="d-flex mb-4">
                        <input
                            type="text"
                            className="form-control me-2"
                            placeholder="Search products..."
                            value={searchTerm}
                            onChange={(e) => setSearchTerm(e.target.value)}
                        />
                        <button type="submit" className="btn btn-primary">Search</button>
                    </form>
                    {loading && <div className="text-center">Loading...</div>}
                    {error && <div className="alert alert-danger">{error}</div>}
                    {!loading && products.length === 0 && <div className="text-center">No products found.</div>}
                    <div className="row">
                        {products.map(product => (
                            // UPDATED: Changed from col-md-4 to col-md-3 for a 4-column layout on larger screens
                            <div key={product.productId} className="col-6 col-md-3 mb-4">
                                <div className="card h-100 text-center">
                                    {product.thumbnailImage && (
                                        <img
                                            src={product.thumbnailImage}
                                            className="card-img-top"
                                            alt={product.productName}
                                            style={{ height: '200px', objectFit: 'contain', padding: '10px' }}
                                        />
                                    )}
                                    <div className="card-body">
                                        <h5 className="card-title">{product.productName}</h5>
                                        <p className="card-text"><strong>Price:</strong> ₹{product.price}</p>
                                        <Link href={`/products/${product.productId}`} className="btn btn-info mt-auto">View Details</Link>
                                    </div>
                                </div>
                            </div>
                        ))}
                    </div>
                    {/* Pagination */}
                    <nav className="d-flex justify-content-center">
                        <ul className="pagination">
                            <li className={`page-item ${pagination.pageNumber === 1 ? 'disabled' : ''}`}>
                                <button className="page-link" onClick={() => fetchProducts(pagination.pageNumber - 1)}>Previous</button>
                            </li>
                            {Array.from({ length: totalPages }, (_, i) => (
                                <li key={i} className={`page-item ${pagination.pageNumber === i + 1 ? 'active' : ''}`}>
                                    <button className="page-link" onClick={() => fetchProducts(i + 1)}>{i + 1}</button>
                                </li>
                            ))}
                            <li className={`page-item ${pagination.pageNumber === totalPages ? 'disabled' : ''}`}>
                                <button className="page-link" onClick={() => fetchProducts(pagination.pageNumber + 1)}>Next</button>
                            </li>
                        </ul>
                    </nav>
                </div>
            </div>
        </div>
    );
}

export default ProductList;