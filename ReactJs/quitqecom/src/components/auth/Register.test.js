import { render, screen, waitFor } from "@testing-library/react";
import Register from "./Register";
import { getAllCountries } from "../../api/address.api";
jest.mock("../../api/address.api");

// Mock AuthContext for Register (no user logged in)
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: null,
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: false,
  }),
  getAuthHeader: () => ({}),
}));

describe("Register Component", () => {
  it("renders register form", async () => {
    // Mock the API call to return an empty array for countries
    getAllCountries.mockResolvedValue({ data: [] });

    render(<Register />);

    // Use findByRole to wait for the component to finish loading and rendering
    const heading = await screen.findByRole('heading', { name: /create your account/i });
    expect(heading).toBeInTheDocument();

    // Use getByPlaceholderText to find the input fields
    const usernameInput = screen.getByPlaceholderText(/username/i);
    const passwordInput = screen.getByPlaceholderText(/password/i);

    expect(usernameInput).toBeInTheDocument();
    expect(passwordInput).toBeInTheDocument();
    
    // Test for the button separately
    const registerButton = screen.getByRole('button', { name: /register/i });
    expect(registerButton).toBeInTheDocument();
  });
});