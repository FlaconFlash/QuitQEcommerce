// src\components\auth\Register.jsx
'use client';
import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { registerUser, registerSeller } from '../../api/auth.api';
import { getAllCountries, getStatesByCountry, getCitiesByState, addAddress } from '../../api/address.api';
import { useAuth } from '../../contexts/AuthContext';

function Register() {
    const [formData, setFormData] = useState({
        name: '',
        username: '',
        password: '',
        email: '',
        phone: '',
        gender: '', // Added gender field as per RegisterUserRequestDTO.cs
        role: 'User'
    });
    const [addressFormData, setAddressFormData] = useState({
        street: '',
        pincode: '',
        cityId: '',
        addressStatus: 1, // Active status
        doorNumber: '',
        buildingName: '',
    });
    const [sellerFormData, setSellerFormData] = useState({
        shopName: '',
        shopDescription: '' // Added shopDescription as per RegisterSellerRequestDTO.cs
    });
    const [countries, setCountries] = useState([]);
    const [states, setStates] = useState([]);
    const [cities, setCities] = useState([]);
    const [selectedCountryId, setSelectedCountryId] = useState('');
    const [selectedStateId, setSelectedStateId] = useState('');
    const [loading, setLoading] = useState(false);
    const [errorMessage, setErrorMessage] = useState('');
    const router = useRouter();
    const { user } = useAuth();

    // Fetch countries on component load
    useEffect(() => {
        const fetchCountries = async () => {
            try {
                const response = await getAllCountries();
                setCountries(response.data);
            } catch (err) {
                console.error('Failed to fetch countries:', err);
            }
        };
        fetchCountries();
    }, []);

    // Fetch states when a country is selected and reset other fields
    useEffect(() => {
        const fetchStates = async () => {
            const countryId = parseInt(selectedCountryId, 10);
            if (countryId > 0) {
                setStates([]);
                setCities([]);
                setSelectedStateId('');
                setAddressFormData(prev => ({ ...prev, cityId: '' }));
                try {
                    const response = await getStatesByCountry(countryId);
                    setStates(response.data);
                } catch (err) {
                    console.error('Failed to fetch states:', err);
                }
            } else {
                setStates([]);
                setCities([]);
                setSelectedStateId('');
                setAddressFormData(prev => ({ ...prev, cityId: '' }));
            }
        };
        fetchStates();
    }, [selectedCountryId]);

    // Fetch cities when a state is selected and reset city field
    useEffect(() => {
        const fetchCities = async () => {
            const stateId = parseInt(selectedStateId, 10);
            if (stateId > 0) {
                setAddressFormData(prev => ({ ...prev, cityId: '' }));
                try {
                    const response = await getCitiesByState(stateId);
                    setCities(response.data);
                } catch (err) {
                    console.error('Failed to fetch cities:', err);
                }
            } else {
                setCities([]);
                setAddressFormData(prev => ({ ...prev, cityId: '' }));
            }
        };
        fetchCities();
    }, [selectedStateId]);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prevData => ({ ...prevData, [name]: value }));
    };

    const handleAddressChange = (e) => {
        const { name, value } = e.target;
        setAddressFormData(prevData => ({ ...prevData, [name]: value }));
    };

    const handleSellerChange = (e) => {
        const { name, value } = e.target;
        setSellerFormData(prevData => ({ ...prevData, [name]: value }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);
        setErrorMessage('');
        try {
            // Step 1: Client-side address validation and data mapping
            const parsedCityId = parseInt(addressFormData.cityId, 10);

            if (!addressFormData.street || !addressFormData.pincode || isNaN(parsedCityId) || parsedCityId <= 0 || !addressFormData.doorNumber || !addressFormData.buildingName) {
                setErrorMessage('Invalid address data. Please fill out all fields correctly.');
                setLoading(false);
                return;
            }

            const newAddressData = {
                streetName: addressFormData.street,
                zipcode: addressFormData.pincode,
                cityId: parsedCityId,
                status: addressFormData.addressStatus,
                doorNumber: addressFormData.doorNumber,
                buildingName: addressFormData.buildingName,
            };

            // CORRECTED LINE: using the correct function name 'addAddress'
            const addressResponse = await addAddress(newAddressData);
            const newAddressId = addressResponse.data.addressId;

            // Step 2: Prepare user/seller registration data with the new address ID
            let userRegisterData = {
                username: formData.username,
                email: formData.email,
                password: formData.password,
                addressId: newAddressId,
                phoneNumber: formData.phone,
            };

            if (formData.role === 'User') {
                userRegisterData = {
                    ...userRegisterData,
                    gender: formData.gender, // Required for User as per RegisterUserRequestDTO.cs
                };
                await registerUser(userRegisterData);
            } else {
                userRegisterData = {
                    ...userRegisterData,
                    sellerName: sellerFormData.shopName, // Renamed to match the DTO
                    shopDescription: sellerFormData.shopDescription, // Added as per the DTO
                };
                await registerSeller(userRegisterData);
            }

            alert('Registration successful! Please login.');
            router.push('/login');
        } catch (err) {
            console.error('Registration failed:', err);
            setErrorMessage(err.response?.data?.errorMessage || 'Registration failed. Please try again.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="container my-5">
            <div className="card p-4 mx-auto" style={{ maxWidth: '900px' }}>
                <h2 className="card-title text-center mb-4">Register</h2>
                <form onSubmit={handleSubmit}>
                    <div className="row">
                        {/* Personal Details Section */}
                        <div className="col-md-6 border-end">
                            <h5 className="mb-3">Personal Details</h5>
                            <div className="mb-3">
                                <label className="form-label">Role</label>
                                <select name="role" value={formData.role} onChange={handleChange} className="form-select">
                                    <option value="User">User</option>
                                    <option value="Seller">Seller</option>
                                </select>
                            </div>
                            <div className="row">
                                <div className="col-md-6 mb-3">
                                    <label className="form-label">Full Name</label>
                                    <input type="text" name="name" value={formData.name} onChange={handleChange} className="form-control" required />
                                </div>
                                <div className="col-md-6 mb-3">
                                    <label className="form-label">Username</label>
                                    <input type="text" name="username" value={formData.username} onChange={handleChange} className="form-control" required />
                                </div>
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Email</label>
                                <input type="email" name="email" value={formData.email} onChange={handleChange} className="form-control" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Phone</label>
                                <input type="tel" name="phone" value={formData.phone} onChange={handleChange} className="form-control" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Password</label>
                                <input type="password" name="password" value={formData.password} onChange={handleChange} className="form-control" required />
                            </div>
                            {formData.role === 'User' && (
                                <div className="mb-3">
                                    <label className="form-label">Gender</label>
                                    <input type="text" name="gender" value={formData.gender} onChange={handleChange} className="form-control" required />
                                </div>
                            )}
                            {formData.role === 'Seller' && (
                                <>
                                    <div className="mb-3">
                                        <label className="form-label">Shop Name</label>
                                        <input type="text" name="shopName" value={sellerFormData.shopName} onChange={handleSellerChange} className="form-control" required />
                                    </div>
                                    <div className="mb-3">
                                        <label className="form-label">Shop Description</label>
                                        <input type="text" name="shopDescription" value={sellerFormData.shopDescription} onChange={handleSellerChange} className="form-control" required />
                                    </div>
                                </>
                            )}
                        </div>
                        {/* Address Details Section */}
                        <div className="col-md-6">
                            <h5 className="mb-3">Address Details</h5>
                            <div className="mb-3">
                                <label className="form-label">Country</label>
                                <select className="form-select" value={selectedCountryId} onChange={(e) => setSelectedCountryId(e.target.value)} required>
                                    <option value="">Select a country</option>
                                    {countries.map(country => (
                                        <option key={country.countryId} value={country.countryId}>{country.countryName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label">State</label>
                                <select className="form-select" value={selectedStateId} onChange={(e) => setSelectedStateId(e.target.value)} required>
                                    <option value="">Select a state</option>
                                    {states.map(state => (
                                        <option key={state.stateId} value={state.stateId}>{state.stateName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label">City</label>
                                <select name="cityId" className="form-select" value={addressFormData.cityId} onChange={handleAddressChange} required>
                                    <option value="">Select a city</option>
                                    {cities.map(city => (
                                        <option key={city.cityId} value={city.cityId}>{city.cityName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Door Number</label>
                                <input type="text" name="doorNumber" value={addressFormData.doorNumber} onChange={handleAddressChange} className="form-control" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Building Name</label>
                                <input type="text" name="buildingName" value={addressFormData.buildingName} onChange={handleAddressChange} className="form-control" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Street Address</label>
                                <input type="text" name="street" value={addressFormData.street} onChange={handleAddressChange} className="form-control" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Pincode</label>
                                <input type="text" name="pincode" value={addressFormData.pincode} onChange={handleAddressChange} className="form-control" required />
                            </div>
                        </div>
                    </div>
                    {/* Submit Button Section */}
                    <div className="mt-4 pt-3 border-top">
                        {errorMessage && <div className="alert alert-danger">{errorMessage}</div>}
                        <div className="d-grid">
                            <button type="submit" className="btn btn-success" disabled={loading}>
                                {loading ? 'Registering...' : 'Register'}
                            </button>
                        </div>
                    </div>
                </form>
            </div>
        </div>
    );
}

export default Register;