import { render, screen } from "@testing-library/react";
import ManageSellers from "./ManageSellers";

// Mock AuthContext for ManageSellers (admin user)
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 3, username: "admin" },
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: true,
  }),
}));

describe("ManageSellers Component", () => {
  it("renders manage sellers page", () => {
    render(<ManageSellers />);
    expect(screen.getByText(/sellers/i)).toBeInTheDocument();
  });
});
