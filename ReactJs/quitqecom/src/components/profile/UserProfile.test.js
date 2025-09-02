import { render, screen } from "@testing-library/react";
import UserProfile from "./UserProfile";

// Mock AuthContext for UserProfile (logged-in user)
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 1, username: "testuser" },
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: true,
  }),
}));

describe("UserProfile Component", () => {
  it("renders user profile", () => {
    render(<UserProfile />);
    expect(screen.getByText(/profile/i)).toBeInTheDocument();
  });
});
