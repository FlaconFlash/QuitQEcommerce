import { render, screen, waitFor } from "@testing-library/react";
import Checkout from "./Checkout";

// Mock API calls.
import { getCart } from "../../api/cart.api";
import { getUserAddresses } from "../../api/user.api";
import { getAllCountries } from "../../api/address.api";
jest.mock("../../api/cart.api");
jest.mock("../../api/user.api");
jest.mock("../../api/address.api");

// Mock AuthContext with a logged-in user and the required getAuthHeader function.
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 1, username: "testuser" },
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: true,
  }),
  getAuthHeader: () => ({
    'Authorization': 'Bearer fake-token',
    'X-User-Id': '1'
  }),
}));

describe("Checkout Component", () => {
  it("renders checkout page with order summary and address options", async () => {
    // Define mock data for the API responses.
    const mockCart = {
      items: [{ cartId: 1, productName: "Laptop", quantity: 1, price: 1000 }],
      totalAmount: 1000,
    };
    const mockAddresses = [{ addressId: 1, streetName: "123 Test St", cityName: "Test City" }];
    const mockCountries = [{ countryId: 1, countryName: "Test Country" }];

    // Mock the API calls to return the mock data.
    getCart.mockResolvedValue({ data: mockCart });
    getUserAddresses.mockResolvedValue({ data: mockAddresses });
    getAllCountries.mockResolvedValue({ data: mockCountries });

    render(<Checkout />);

    // Use findByText to wait for the asynchronous API calls to finish and the component to render.
    // All queries after the initial render should be asynchronous (findBy...) if they depend on async state updates.
    const checkoutHeading = await screen.findByText(/Checkout/i);
    const orderSummaryHeading = await screen.findByText(/Order Summary/i);
    const totalAmount = await screen.findByText(/Total: ₹1000.00/i);

    // Assert that the key elements are present in the document.
    expect(checkoutHeading).toBeInTheDocument();
    expect(orderSummaryHeading).toBeInTheDocument();
    expect(totalAmount).toBeInTheDocument();
  });
});