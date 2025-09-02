'use client';
import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { registerUser, registerSeller } from '../../api/auth.api';
import { getAllCountries, getStatesByCountry, getCitiesByState, addAddress } from '../../api/address.api';
import { useAuth } from '../../contexts/AuthContext';
import Link from 'next/link';

// New component for password validation feedback
const PasswordValidation = ({ password }) => {
    const minLength = 8;
    const hasCapital = /[A-Z]/.test(password);
    const hasNumber = /[0-9]/.test(password);
    const hasSpecialChar = /[!@#$%^&*(),.?":{}|<>]/.test(password);

    const rules = [
        { met: password.length >= minLength, text: `At least ${minLength} characters` },
        { met: hasCapital, text: 'At least one uppercase letter' },
        { met: hasNumber, text: 'At least one number' },
        { met: hasSpecialChar, text: 'At least one special character' },
    ];

    return (
        <div className="mt-2 text-start">
            <ul className="list-unstyled">
                {rules.map((rule, index) => (
                    <li key={index} className={rule.met ? 'text-success' : 'text-danger'}>
                        {rule.met ? '✔' : '✖'} {rule.text}
                    </li>
                ))}
            </ul>
        </div>
    );
};

function Register() {
    const [formData, setFormData] = useState({
        name: '',
        username: '',
        password: '',
        email: '',
        phone: '',
        gender: '',
        role: 'User'
    });
    const [addressFormData, setAddressFormData] = useState({
        street: '',
        pincode: '',
        cityId: '',
        addressStatus: 1,
        doorNumber: '',
        buildingName: '',
    });
    const [sellerFormData, setSellerFormData] = useState({
        shopName: '',
        shopDescription: ''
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
    
    // State for password validation
    const [isPasswordValid, setIsPasswordValid] = useState(false);

    useEffect(() => {
        // Validation logic for the password
        const password = formData.password;
        const minLength = 8;
        const hasCapital = /[A-Z]/.test(password);
        const hasNumber = /[0-9]/.test(password);
        const hasSpecialChar = /[!@#$%^&*(),.?":{}|<>]/.test(password);
        
        if (password.length >= minLength && hasCapital && hasNumber && hasSpecialChar) {
            setIsPasswordValid(true);
        } else {
            setIsPasswordValid(false);
        }
    }, [formData.password]);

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
        
        // Final check before submission
        if (!isPasswordValid) {
            setErrorMessage('Please ensure your password meets all the requirements.');
            setLoading(false);
            return;
        }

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
        <div className="center-content-wrapper">
            <div className="register-container">
                <h2 className="register-title text-center mb-4">Create Your Account</h2>
                <form onSubmit={handleSubmit}>
                    <div className="row mb-4">
                        {/* Personal Details Section */}
                        <div className="col-md-6 pe-md-4">
                            <h5 className="text-secondary mb-3">Personal Details</h5>
                            <div className="mb-3">
                                <label className="form-label-modern">Role</label>
                                <select name="role" value={formData.role} onChange={handleChange} className="form-select form-control-modern">
                                    <option value="User">User</option>
                                    <option value="Seller">Seller</option>
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Full Name</label>
                                <input type="text" name="name" value={formData.name} onChange={handleChange} className="form-control form-control-modern" placeholder="Full Name" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Username</label>
                                <input type="text" name="username" value={formData.username} onChange={handleChange} className="form-control form-control-modern" placeholder="Username" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Email</label>
                                <input type="email" name="email" value={formData.email} onChange={handleChange} className="form-control form-control-modern" placeholder="Email" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Phone</label>
                                <input type="tel" name="phone" value={formData.phone} onChange={handleChange} className="form-control form-control-modern" placeholder="Phone" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Password</label>
                                <input type="password" name="password" value={formData.password} onChange={handleChange} className="form-control form-control-modern" placeholder="Password" required />
                                {formData.password && <PasswordValidation password={formData.password} />}
                            </div>
                            {formData.role === 'User' && (
                                <div className="mb-3">
                                    <label className="form-label-modern">Gender</label>
                                    <input type="text" name="gender" value={formData.gender} onChange={handleChange} className="form-control form-control-modern" placeholder="Gender" required />
                                </div>
                            )}
                            {formData.role === 'Seller' && (
                                <>
                                    <div className="mb-3">
                                        <label className="form-label-modern">Shop Name</label>
                                        <input type="text" name="shopName" value={sellerFormData.shopName} onChange={handleSellerChange} className="form-control form-control-modern" placeholder="Shop Name" required />
                                    </div>
                                    <div className="mb-3">
                                        <label className="form-label-modern">Shop Description</label>
                                        <input type="text" name="shopDescription" value={sellerFormData.shopDescription} onChange={handleSellerChange} className="form-control form-control-modern" placeholder="Shop Description" required />
                                    </div>
                                </>
                            )}
                        </div>
                        {/* Address Details Section */}
                        <div className="col-md-6 ps-md-4">
                            <h5 className="text-secondary mb-3">Address Details</h5>
                            <div className="mb-3">
                                <label className="form-label-modern">Country</label>
                                <select className="form-select form-control-modern" value={selectedCountryId} onChange={(e) => setSelectedCountryId(e.target.value)} required>
                                    <option value="">Select a country</option>
                                    {countries.map(country => (
                                        <option key={country.countryId} value={country.countryId}>{country.countryName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">State</label>
                                <select className="form-select form-control-modern" value={selectedStateId} onChange={(e) => setSelectedStateId(e.target.value)} required>
                                    <option value="">Select a state</option>
                                    {states.map(state => (
                                        <option key={state.stateId} value={state.stateId}>{state.stateName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">City</label>
                                <select name="cityId" className="form-select form-control-modern" value={addressFormData.cityId} onChange={handleAddressChange} required>
                                    <option value="">Select a city</option>
                                    {cities.map(city => (
                                        <option key={city.cityId} value={city.cityId}>{city.cityName}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Door Number</label>
                                <input type="text" name="doorNumber" value={addressFormData.doorNumber} onChange={handleAddressChange} className="form-control form-control-modern" placeholder="Door Number" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Building Name</label>
                                <input type="text" name="buildingName" value={addressFormData.buildingName} onChange={handleAddressChange} className="form-control form-control-modern" placeholder="Building Name" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Street Address</label>
                                <input type="text" name="street" value={addressFormData.street} onChange={handleAddressChange} className="form-control form-control-modern" placeholder="Street Address" required />
                            </div>
                            <div className="mb-3">
                                <label className="form-label-modern">Pincode</label>
                                <input type="text" name="pincode" value={addressFormData.pincode} onChange={handleAddressChange} className="form-control form-control-modern" placeholder="Pincode" required />
                            </div>
                        </div>
                    </div>
                    {/* Submit Button Section */}
                    <div className="mt-4 pt-3 border-top">
                        {errorMessage && <div className="alert alert-danger">{errorMessage}</div>}
                        <div className="d-grid">
                            <button type="submit" className="btn btn-modern-primary" disabled={loading || !isPasswordValid}>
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