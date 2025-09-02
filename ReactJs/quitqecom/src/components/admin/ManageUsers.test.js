import { render, screen } from "@testing-library/react";
import ManageUsers from "./ManageUsers";

// Mock AuthContext for ManageUsers (admin user)
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 3, username: "admin" },
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: true,
  }),
}));

describe("ManageUsers Component", () => {
  it("renders manage users page", () => {
    render(<ManageUsers />);
    expect(screen.getByText(/users/i)).toBeInTheDocument();
  });
});
