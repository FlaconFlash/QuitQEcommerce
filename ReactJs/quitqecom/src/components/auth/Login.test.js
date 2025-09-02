import { render, screen } from "@testing-library/react";
import Login from "./Login";

// Mock AuthContext for Login (no user logged in)
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: null,
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: false,
  }),
  // Adding getAuthHeader to complete the mock, as other components might use it.
  getAuthHeader: () => ({}),
}));

describe("Login Component", () => {
  it("renders login form", () => {
    render(<Login />);
    // Use getByPlaceholderText instead of getByLabelText
    expect(screen.getByPlaceholderText(/your username/i)).toBeInTheDocument();
    expect(screen.getByPlaceholderText(/your password/i)).toBeInTheDocument();
  });
});