import { render, screen } from "@testing-library/react";
import ManageRegion from "./ManageRegion";

// Mock AuthContext for ManageRegion (admin user)
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 3, username: "admin" },
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: true,
  }),
}));

describe("ManageRegion Component", () => {
  it("renders manage region page", () => {
    render(<ManageRegion />);
    expect(screen.getByText(/region/i)).toBeInTheDocument();
  });
});
