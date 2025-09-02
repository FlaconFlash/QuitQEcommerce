import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import { addToCart, getCart, removeFromCart, updateCartQuantity, checkout } from "./cart.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/Cart";

describe("Cart API", () => {
  afterEach(() => mock.reset());

  it("should add item to cart", async () => {
    const mockData = { success: true };
    mock.onPost(`${BASE_URL}/add`).reply(200, mockData);

    const res = await addToCart({ productId: 1, quantity: 2 });
    expect(res.data.success).toBe(true);
  });

  it("should get cart", async () => {
    const mockData = [{ id: 1, product: "Laptop" }];
    mock.onGet(BASE_URL).reply(200, mockData);

    const res = await getCart();
    expect(res.data).toEqual(mockData);
  });

  it("should remove item from cart", async () => {
    mock.onDelete(`${BASE_URL}/remove/1`).reply(200, { deleted: true });

    const res = await removeFromCart(1);
    expect(res.data.deleted).toBe(true);
  });

  it("should update cart quantity", async () => {
    mock.onPut(`${BASE_URL}/update`).reply(200, { updated: true });

    const res = await updateCartQuantity({ id: 1, quantity: 3 });
    expect(res.data.updated).toBe(true);
  });

  it("should checkout", async () => {
    mock.onPost(`${BASE_URL}/checkout`).reply(200, { orderId: 123 });

    const res = await checkout({ items: [] });
    expect(res.data.orderId).toBe(123);
  });
});
