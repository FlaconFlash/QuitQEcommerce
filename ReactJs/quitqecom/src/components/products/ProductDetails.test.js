import { render, screen, waitFor } from "@testing-library/react";
import ProductDetails from "./ProductDetails";
import { getProductDetails } from "../../api/product.api";

// Mock the API calls made by the component.
jest.mock("../../api/product.api", () => ({
  ...jest.requireActual("../../api/product.api"), // Keep original non-mocked exports
  getProductDetails: jest.fn(),
}));

// Mock AuthContext with a logged-in user
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 1, username: "testuser" },
    login: jest.fn(),
    logout: jest.fn(),
    isAuthenticated: true,
  }),
  // This is needed for API calls that use getAuthHeader
  getAuthHeader: () => ({
    'Authorization': 'Bearer fake-token',
    'X-User-Id': '1',
  }),
}));

describe("ProductDetails Component", () => {
  it("renders product details after loading", async () => {
    // 1. Define the mock data for a successful API response.
    const mockProduct = {
      productId: 1,
      productName: "Test Product",
      description: "A detailed description of the test product.",
      price: 99.99,
      stock: 10,
      sellerName: "Test Seller",
      categoryName: "Electronics",
      productImages: [],
    };

    // 2. Mock the API call to return the mock data.
    getProductDetails.mockResolvedValue({ data: mockProduct });

    // 3. Render the component with the required productId prop.
    render(<ProductDetails productId="1" />);

    // 4. Use `findByText` to wait for the "Loading..." message to disappear
    //    and the actual product name to appear.
    const productNameElement = await screen.findByText("Test Product");
    const productPriceElement = screen.getByText("₹99.99");

    // 5. Assert that the elements are in the document.
    expect(productNameElement).toBeInTheDocument();
    expect(productPriceElement).toBeInTheDocument();
  });
});