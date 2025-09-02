// src/components/admin/ManageCategories.test.js
import { render, screen } from "@testing-library/react";
import ManageCategories from "./ManageCategories";

describe("ManageCategories Component", () => {
  it("renders Manage Categories heading", () => {
    render(<ManageCategories />);
    expect(screen.getByText(/manage categories/i)).toBeInTheDocument();
  });
});
