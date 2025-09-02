import { render, screen, waitFor } from "@testing-library/react";
import Cart from "./Cart";

// Mock the API call for getCart
import { getCart } from "../../api/cart.api";
jest.mock("../../api/cart.api");

// Mock the AuthContext for Cart (logged-in user)
jest.mock("../../contexts/AuthContext", () => ({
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

describe("Cart Component", () => {
  it("renders empty cart message when cart is empty", async () => {
    // Mock the API call to return an empty cart.
    // We simulate a 404 response to match the component's logic.
    getCart.mockRejectedValue({ response: { status: 404 } });

    render(<Cart />);
    
    // Use findByText to wait for the asynchronous state update
    const emptyCartMessage = await screen.findByText(/your cart is empty/i);
    expect(emptyCartMessage).toBeInTheDocument();
  });
});