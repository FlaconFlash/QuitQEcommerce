import { render, screen, waitFor } from "@testing-library/react";
import ProductList from "./ProductList";

// Mock the API calls for the component
import { searchProducts } from "../../api/product.api";
import { getCategories } from "../../api/category.api";
jest.mock("../../api/product.api");
jest.mock("../../api/category.api");

// Mock AuthContext with a logged-in user
jest.mock("@/contexts/AuthContext", () => ({
  useAuth: () => ({
    user: { id: 1, username: "testuser" },
    isAuthenticated: true,
  }),
  // Adding getAuthHeader to be a complete mock
  getAuthHeader: () => ({
    'Authorization': 'Bearer fake-token',
    'X-User-Id': '1',
  }),
}));

describe("ProductList Component", () => {
  it("renders the product catalog after data is fetched", async () => {
    // Define mock data for API responses
    const mockProducts = {
      items: [{ productId: 1, productName: "Laptop", price: 1200 }],
      pageNumber: 1,
      pageSize: 8,
      totalCount: 1,
    };
    const mockCategories = [{ categoryId: 1, categoryName: "Electronics" }];

    // Mock the API calls to return the mock data
    searchProducts.mockResolvedValue({ data: mockProducts });
    getCategories.mockResolvedValue({ data: mockCategories });

    render(<ProductList />);

    // Wait for the "Product Catalog" heading to appear after the loading state is gone
    const heading = await screen.findByText(/Product Catalog/i);
    expect(heading).toBeInTheDocument();

    // Verify that the mocked product is rendered
    const productName = await screen.findByText("Laptop");
    expect(productName).toBeInTheDocument();
  });
});