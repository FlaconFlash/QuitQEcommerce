'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { getCart, checkout } from '../../api/cart.api';
import { getUserAddresses } from '../../api/user.api';
import { addAddress, getAllCountries, getStatesByCountry, getCitiesByState } from '../../api/address.api';
import { useAuth } from '../../contexts/AuthContext';

function Checkout() {
    const [cart, setCart] = useState(null);
    const [addresses, setAddresses] = useState([]);
    const [selectedAddressId, setSelectedAddressId] = useState('');
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const router = useRouter();
    const { user } = useAuth();
    const [showNewAddressForm, setShowNewAddressForm] = useState(false);
    const [newAddressFormData, setNewAddressFormData] = useState({
        streetName: '',
        pincode: '',
        cityId: '',
    });
    const [countries, setCountries] = useState([]);
    const [states, setStates] = useState([]);
    const [cities, setCities] = useState([]);
    const [selectedCountryId, setSelectedCountryId] = useState('');
    const [selectedStateId, setSelectedStateId] = useState('');

    const fetchCheckoutData = async () => {
        setLoading(true);
        setError(null);
        try {
            if (!user?.id) {
                throw new Error('User not authenticated.');
            }
            
            const cartResponse = await getCart();
            setCart(cartResponse.data);

            const addressesResponse = await getUserAddresses(parseInt(user.id));
            setAddresses(addressesResponse.data);

            if (addressesResponse.data.length > 0) {
                setSelectedAddressId(addressesResponse.data[0].addressId);
            }
            
            const countriesResponse = await getAllCountries();
            setCountries(countriesResponse.data);
        } catch (err) {
            console.error('Failed to load checkout data:', err);
            setError(err.message || 'Failed to load checkout data.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        if (user?.id) {
            fetchCheckoutData();
        }
    }, [user]);

    useEffect(() => {
        const fetchStates = async () => {
            if (selectedCountryId) {
                const statesResponse = await getStatesByCountry(selectedCountryId);
                setStates(statesResponse.data);
            }
        };
        fetchStates();
    }, [selectedCountryId]);

    useEffect(() => {
        const fetchCities = async () => {
            if (selectedStateId) {
                const citiesResponse = await getCitiesByState(selectedStateId);
                setCities(citiesResponse.data);
            }
        };
        fetchCities();
    }, [selectedStateId]);

    const handleCheckout = async () => {
        if (!selectedAddressId) {
            setError('Please select a shipping address.');
            return;
        }
        setLoading(true);
        setError(null);
        try {
            await checkout({ userId: parseInt(user.id), shippingAddressId: parseInt(selectedAddressId) });
            alert('Checkout successful! Your order has been placed.');
            router.push('/orders');
        } catch (err) {
            console.error('Checkout failed:', err);
            setError(err.response?.data?.errorMessage || 'An unexpected error occurred during checkout.');
        } finally {
            setLoading(false);
        }
    };
    
    const handleNewAddressFormChange = (e) => {
        const { name, value } = e.target;
        setNewAddressFormData(prev => ({ ...prev, [name]: value }));
    };

    const handleAddAddress = async (e) => {
        e.preventDefault();
        try {
            if (!newAddressFormData.streetName || !newAddressFormData.pincode || !newAddressFormData.cityId) {
                setError('Please fill in all address details.');
                return;
            }
            
            const newAddress = {
                ...newAddressFormData,
                cityId: parseInt(newAddressFormData.cityId),
                addressStatus: 1
            };
            
            const addedAddressResponse = await addAddress(newAddress);
            const addedAddress = addedAddressResponse.data;
            
            setAddresses(prev => [...prev, addedAddress]);
            setSelectedAddressId(addedAddress.addressId);
            setShowNewAddressForm(false);
            
        } catch (err) {
            setError(err.response?.data?.errorMessage || 'Failed to add new address.');
        }
    };

    if (loading) return <div className="text-center my-5">Loading checkout data...</div>;
    if (error) return <div className="alert alert-danger mt-4">{error}</div>;

    return (
        <div className="card p-4 mx-auto" style={{ maxWidth: '600px' }}>
            <h2 className="card-title text-center">Checkout</h2>
            <div className="card-body">
                {cart && (
                    <div className="mb-4">
                        <h4>Order Summary</h4>
                        <ul className="list-group">
                            {cart.items.map(item => (
                                <li key={item.cartId} className="list-group-item">
                                    {item.productName} (Qty: {item.quantity}) - ₹{item.price.toFixed(2)}
                                </li>
                            ))}
                        </ul>
                        <h5 className="mt-2 text-end">Total: ₹{cart.totalAmount.toFixed(2)}</h5>
                    </div>
                )}

                <div className="mb-4">
                    <div className="d-flex justify-content-between align-items-center mb-2">
                        <h4>Shipping Address</h4>
                        <button className="btn btn-sm btn-primary" onClick={() => setShowNewAddressForm(!showNewAddressForm)}>
                            {showNewAddressForm ? 'Cancel' : 'Add New Address'}
                        </button>
                    </div>
                    
                    {showNewAddressForm ? (
                        <form onSubmit={handleAddAddress}>
                            <div className="mb-3">
                                <select className="form-select" value={selectedCountryId} onChange={(e) => setSelectedCountryId(e.target.value)} required>
                                    <option value="">Select a country</option>
                                    {countries.map(country => (
                                        <option key={country.countryId} value={country.countryId}>{country.countryName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <select className="form-select" value={selectedStateId} onChange={(e) => setSelectedStateId(e.target.value)} required>
                                    <option value="">Select a state</option>
                                    {states.map(state => (
                                        <option key={state.stateId} value={state.stateId}>{state.stateName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <select name="cityId" className="form-select" value={newAddressFormData.cityId} onChange={handleNewAddressFormChange} required>
                                    <option value="">Select a city</option>
                                    {cities.map(city => (
                                        <option key={city.cityId} value={city.cityId}>{city.cityName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <input type="text" name="streetName" className="form-control" placeholder="Street Address" value={newAddressFormData.streetName} onChange={handleNewAddressFormChange} required />
                            </div>
                            <div className="mb-3">
                                <input type="text" name="pincode" className="form-control" placeholder="Pincode" value={newAddressFormData.pincode} onChange={handleNewAddressFormChange} required />
                            </div>
                            <div className="d-grid">
                                <button type="submit" className="btn btn-success">Save Address</button>
                            </div>
                        </form>
                    ) : (
                        addresses.length > 0 ? (
                            <select className="form-select" value={selectedAddressId} onChange={(e) => setSelectedAddressId(e.target.value)}>
                                {addresses.map(addr => (
                                    <option key={addr.addressId} value={addr.addressId}>
                                        {addr.streetName}, {addr.cityName}, {addr.stateName} - {addr.zipcode}
                                    </option>
                                ))}
                            </select>
                        ) : (
                            <div className="alert alert-warning">No addresses found for your profile. Please add one.</div>
                        )
                    )}
                </div>

                <div className="d-grid gap-2">
                    <button className="btn btn-success" onClick={handleCheckout} disabled={loading || !selectedAddressId}>
                        {loading ? 'Processing...' : 'Place Order'}
                    </button>
                </div>
            </div>
        </div>
    );
}

export default Checkout;