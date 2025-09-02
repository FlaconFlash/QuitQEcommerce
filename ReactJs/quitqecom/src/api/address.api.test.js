import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import {
  getAllCountries,
  getStatesByCountry,
  getCitiesByState,
  addAddress,
  updateAddress,
  deleteAddress,
  addCountry,
  updateCountry,
  deleteCountry,
  addState,
  updateState,
  deleteState,
  addCity,
  updateCity,
  deleteCity
} from "./address.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/AddressLocation";

describe("Address API", () => {
  afterEach(() => mock.reset());

  it("should fetch all countries", async () => {
    const mockData = [{ id: 1, name: "India" }];
    mock.onGet(`${BASE_URL}/countries`).reply(200, mockData);

    const res = await getAllCountries();
    expect(res.data).toEqual(mockData);
  });

  it("should fetch states by country", async () => {
    const mockData = [{ id: 101, name: "Tamil Nadu" }];
    mock.onGet(`${BASE_URL}/states/1`).reply(200, mockData);

    const res = await getStatesByCountry(1);
    expect(res.data).toEqual(mockData);
  });

  it("should fetch cities by state", async () => {
    const mockData = [{ id: 1001, name: "Chennai" }];
    mock.onGet(`${BASE_URL}/cities/101`).reply(200, mockData);

    const res = await getCitiesByState(101);
    expect(res.data).toEqual(mockData);
  });

  it("should add address", async () => {
    const mockData = { success: true };
    mock.onPost(`${BASE_URL}/address`).reply(200, mockData);

    const res = await addAddress({ street: "Test Street" });
    expect(res.data.success).toBe(true);
  });

  it("should update address", async () => {
    const mockData = { updated: true };
    mock.onPut(`${BASE_URL}/address`).reply(200, mockData);

    const res = await updateAddress({ id: 1, street: "Updated Street" });
    expect(res.data.updated).toBe(true);
  });

  it("should delete address", async () => {
    mock.onDelete(`${BASE_URL}/address/1`).reply(200, { deleted: true });

    const res = await deleteAddress(1);
    expect(res.data.deleted).toBe(true);
  });
});
