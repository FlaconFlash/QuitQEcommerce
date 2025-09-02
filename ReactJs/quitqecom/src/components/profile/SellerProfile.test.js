import { render, screen, waitFor } from "@testing-library/react";
import SellerProfile from "./SellerProfile";

// Mock the API calls made by the component.
import { getSellerProfile } from "../../api/seller.api";
jest.mock("../../api/seller.api");

// Mock the AuthContext with a logged-in user
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 2, username: "selleruser" },
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: true,
  }),
  // Required for API calls using getAuthHeader
  getAuthHeader: () => ({
    'Authorization': 'Bearer fake-token',
    'X-User-Id': '2',
  }),
}));

describe("SellerProfile Component", () => {
  it("renders seller profile details after loading", async () => {
    // 1. Define the mock data for a successful API response.
    const mockProfile = {
      sellerId: 2,
      username: "selleruser",
      shopName: "Test Shop",
      email: "seller@test.com",
      phone: "123-456-7890",
    };

    // 2. Mock the API call to return the mock data.
    getSellerProfile.mockResolvedValue({ data: mockProfile });

    // 3. Render the component with the required sellerId prop.
    render(<SellerProfile sellerId="2" />);

    // 4. Use `findByText` to wait for the component to load the profile data
    // and render the text "Seller Profile".
    const profileHeading = await screen.findByText("Seller Profile");
    const shopNameText = screen.getByText("Shop Name:");

    // 5. Assert that the elements are in the document.
    expect(profileHeading).toBeInTheDocument();
    expect(shopNameText).toBeInTheDocument();
  });
});