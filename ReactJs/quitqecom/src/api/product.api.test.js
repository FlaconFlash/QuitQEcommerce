import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import {
  searchProducts,
  getProductDetails,
  addProduct,
  updateProduct,
  deleteProduct,
  getAllProductStatusMastersPublic,
  addProductImage,
  removeProductImage
} from "./product.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/Product";

describe("Product API", () => {
  afterEach(() => mock.reset());

  it("should search products", async () => {
    const mockData = { items: [{ id: 1, name: "Laptop" }] };
    mock.onPost(`${BASE_URL}/search`).reply(200, mockData);

    const res = await searchProducts({ query: "Laptop" });
    expect(res.data.items[0].name).toBe("Laptop");
  });

  it("should fetch product details", async () => {
    const mockData = { id: 1, name: "Phone" };
    mock.onGet(`${BASE_URL}/1`).reply(200, mockData);

    const res = await getProductDetails(1);
    expect(res.data.name).toBe("Phone");
  });

  it("should add product", async () => {
    mock.onPost(BASE_URL).reply(200, { created: true });

    const res = await addProduct({ name: "Tablet" });
    expect(res.data.created).toBe(true);
  });

  it("should update product", async () => {
    mock.onPut(BASE_URL).reply(200, { updated: true });

    const res = await updateProduct({ id: 1, name: "Updated Phone" });
    expect(res.data.updated).toBe(true);
  });

  it("should delete product", async () => {
    mock.onDelete(`${BASE_URL}/1`).reply(200, { deleted: true });

    const res = await deleteProduct(1);
    expect(res.data.deleted).toBe(true);
  });

  it("should get public product statuses", async () => {
    const mockData = [{ id: 1, status: "Available" }];
    mock.onGet("http://localhost:5173/api/StatusMaster/products/public").reply(200, mockData);

    const res = await getAllProductStatusMastersPublic();
    expect(res.data[0].status).toBe("Available");
  });

  it("should add product image", async () => {
    mock.onPost(`${BASE_URL}/images`).reply(200, { added: true });

    const res = await addProductImage({ url: "test.jpg" });
    expect(res.data.added).toBe(true);
  });

  it("should remove product image", async () => {
    mock.onDelete(`${BASE_URL}/images/1`).reply(200, { removed: true });

    const res = await removeProductImage(1);
    expect(res.data.removed).toBe(true);
  });
});
