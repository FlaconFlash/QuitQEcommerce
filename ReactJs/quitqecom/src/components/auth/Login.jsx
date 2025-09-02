'use client';
import React, { useState } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '../../contexts/AuthContext';

function Login() {
    const [formData, setFormData] = useState({ username: '', password: '' });
    const [errorMessage, setErrorMessage] = useState('');
    const { login } = useAuth();
    const router = useRouter();

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prevData => ({ ...prevData, [name]: value }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setErrorMessage('');

        const result = await login(formData);

        if (result.success) {
            alert(`Login successful! Welcome ${result.user.username}`);
            // Use the redirectPath from the login result
            router.push(result.redirectPath);
        } else {
            setErrorMessage(result.error);
        }
    };

    return (
        <div className="center-content-wrapper">
            <div className="login-container">
                <h2 className="login-title">Good to see you again!</h2>
                <form onSubmit={handleSubmit}>
                    <div className="mb-3">
                        <input
                            type="text"
                            name="username"
                            value={formData.username}
                            onChange={handleChange}
                            className="form-control-modern"
                            placeholder="Your username"
                            required
                        />
                    </div>
                    <div className="mb-4">
                        <input
                            type="password"
                            name="password"
                            value={formData.password}
                            onChange={handleChange}
                            className="form-control-modern"
                            placeholder="Your password"
                            required
                        />
                    </div>
                    {errorMessage && <div className="alert alert-danger mb-3">{errorMessage}</div>}
                    <div className="d-grid gap-2">
                        <button type="submit" className="btn btn-modern-primary">
                            Sign in
                        </button>
                    </div>
                </form>
                <div className="login-links">
                    <Link href="/register">Don't have an account?</Link>
                </div>
            </div>
        </div>
    );
}

export default Login;