'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { getAllCountries, getStatesByCountry, getCitiesByState, addCountry, updateCountry, deleteCountry, addState, updateState, deleteState, addCity, updateCity, deleteCity } from '../../api/address.api';
import ProtectedRoute from '../../components/common/ProtectedRoute';

function ManageRegions() {
  const [countries, setCountries] = useState([]);
  const [states, setStates] = useState([]);
  const [cities, setCities] = useState([]);
  const [selectedCountryId, setSelectedCountryId] = useState('');
  const [selectedStateId, setSelectedStateId] = useState('');
  const [newCountryName, setNewCountryName] = useState('');
  const [newStateName, setNewStateName] = useState('');
  const [newCityName, setNewCityName] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const router = useRouter();

  const fetchRegions = async () => {
    setLoading(true);
    setError(null);
    try {
      const countriesResponse = await getAllCountries();
      setCountries(countriesResponse.data);
      if (selectedCountryId) {
        const statesResponse = await getStatesByCountry(selectedCountryId);
        setStates(statesResponse.data);
      }
      if (selectedStateId) {
        const citiesResponse = await getCitiesByState(selectedStateId);
        setCities(citiesResponse.data);
      }
    } catch (err) {
      setError(err.response?.data?.errorMessage || 'Failed to load regions.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchRegions();
  }, [selectedCountryId, selectedStateId]);


  const handleAddCountry = async (e) => {
    e.preventDefault();
    if (!newCountryName) return;
    setLoading(true);
    setError(null);
    try {
      await addCountry({ countryName: newCountryName });
      setNewCountryName('');
      fetchRegions();
    } catch (err) {
      setError(err.response?.data?.errorMessage || 'Failed to add country.');
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteCountry = async (id) => {
    if (window.confirm('Are you sure you want to delete this country?')) {
      setLoading(true);
      setError(null);
      try {
        await deleteCountry(id);
        fetchRegions();
      } catch (err) {
        setError(err.response?.data?.errorMessage || 'Failed to delete country.');
      } finally {
        setLoading(false);
      }
    }
  };

  const handleAddState = async (e) => {
    e.preventDefault();
    if (!newStateName || !selectedCountryId) return;
    setLoading(true);
    setError(null);
    try {
      await addState({ stateName: newStateName, countryId: parseInt(selectedCountryId) });
      setNewStateName('');
      fetchRegions();
    } catch (err) {
      setError(err.response?.data?.errorMessage || 'Failed to add state.');
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteState = async (id) => {
    if (window.confirm('Are you sure you want to delete this state?')) {
      setLoading(true);
      setError(null);
      try {
        await deleteState(id);
        fetchRegions();
      } catch (err) {
        setError(err.response?.data?.errorMessage || 'Failed to delete state.');
      } finally {
        setLoading(false);
      }
    }
  };

  const handleAddCity = async (e) => {
    e.preventDefault();
    if (!newCityName || !selectedStateId) return;
    setLoading(true);
    setError(null);
    try {
      await addCity({ cityName: newCityName, stateId: parseInt(selectedStateId) });
      setNewCityName('');
      fetchRegions();
    } catch (err) {
      setError(err.response?.data?.errorMessage || 'Failed to add city.');
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteCity = async (id) => {
    if (window.confirm('Are you sure you want to delete this city?')) {
      setLoading(true);
      setError(null);
      try {
        await deleteCity(id);
        fetchRegions();
      } catch (err) {
        setError(err.response?.data?.errorMessage || 'Failed to delete city.');
      } finally {
        setLoading(false);
      }
    }
  };

  if (loading) return <div className="text-center my-5">Loading regions...</div>;
  if (error) return <div className="alert alert-danger mt-4">{error}</div>;

  return (
    <ProtectedRoute roles={['Admin']}>
      <div className="card my-4">
        <div className="card-header">
          <h2>Region Management</h2>
        </div>
        <div className="card-body">
          {/* Countries Section */}
          <div className="mb-4 pb-4 border-bottom">
            <h4>Countries</h4>
            <form onSubmit={handleAddCountry} className="d-flex mb-3">
              <input type="text" className="form-control me-2" placeholder="New Country Name" value={newCountryName} onChange={(e) => setNewCountryName(e.target.value)} required />
              <button className="btn btn-success" type="submit" disabled={loading}>Add</button>
            </form>
            <ul className="list-group">
              {countries.map(country => (
                <li key={country.countryId} className="list-group-item d-flex justify-content-between align-items-center">
                  <span>{country.countryName}</span>
                  <div>
                    <button className="btn btn-danger btn-sm" onClick={() => handleDeleteCountry(country.countryId)}>Delete</button>
                  </div>
                </li>
              ))}
            </ul>
          </div>
          
          {/* States Section */}
          <div className="mb-4 pb-4 border-bottom">
            <h4>States</h4>
            <div className="d-flex mb-3">
              <select className="form-select me-2" value={selectedCountryId} onChange={(e) => setSelectedCountryId(e.target.value)}>
                <option value="">Select Country</option>
                {countries.map(country => (
                  <option key={country.countryId} value={country.countryId}>{country.countryName}</option>
                ))}
              </select>
              <form onSubmit={handleAddState} className="d-flex w-100">
                <input type="text" className="form-control me-2" placeholder="New State Name" value={newStateName} onChange={(e) => setNewStateName(e.target.value)} required />
                <button className="btn btn-success" type="submit" disabled={loading || !selectedCountryId}>Add</button>
              </form>
            </div>
            <ul className="list-group">
              {states.map(state => (
                <li key={state.stateId} className="list-group-item d-flex justify-content-between align-items-center">
                  <span>{state.stateName}</span>
                  <div>
                    <button className="btn btn-danger btn-sm" onClick={() => handleDeleteState(state.stateId)}>Delete</button>
                  </div>
                </li>
              ))}
            </ul>
          </div>

          {/* Cities Section */}
          <div className="mb-4 pb-4">
            <h4>Cities</h4>
            <div className="d-flex mb-3">
              <select className="form-select me-2" value={selectedStateId} onChange={(e) => setSelectedStateId(e.target.value)}>
                <option value="">Select State</option>
                {states.map(state => (
                  <option key={state.stateId} value={state.stateId}>{state.stateName}</option>
                ))}
              </select>
              <form onSubmit={handleAddCity} className="d-flex w-100">
                <input type="text" className="form-control me-2" placeholder="New City Name" value={newCityName} onChange={(e) => setNewCityName(e.target.value)} required />
                <button className="btn btn-success" type="submit" disabled={loading || !selectedStateId}>Add</button>
              </form>
            </div>
            <ul className="list-group">
              {cities.map(city => (
                <li key={city.cityId} className="list-group-item d-flex justify-content-between align-items-center">
                  <span>{city.cityName}</span>
                  <div>
                    <button className="btn btn-danger btn-sm" onClick={() => handleDeleteCity(city.cityId)}>Delete</button>
                  </div>
                </li>
              ))}
            </ul>
          </div>
        </div>
      </div>
    </ProtectedRoute>
  );
}

export default ManageRegions;