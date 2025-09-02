import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import { getOrderDetails, getOrdersByUserId, getOrdersBySellerId, updateOrderStatus, cancelOrder } from "./order.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/Order";

describe("Order API", () => {
  afterEach(() => mock.reset());

  it("should fetch order details", async () => {
    const mockData = { orderId: 1 };
    mock.onGet(`${BASE_URL}/1`).reply(200, mockData);

    const res = await getOrderDetails(1);
    expect(res.data.orderId).toBe(1);
  });

  it("should fetch user orders", async () => {
    const mockData = [{ orderId: 1 }];
    mock.onGet(`${BASE_URL}/user/1`).reply(200, mockData);

    const res = await getOrdersByUserId(1);
    expect(res.data.length).toBe(1);
  });

  it("should fetch seller orders", async () => {
    const mockData = [{ orderId: 2 }];
    mock.onGet(`${BASE_URL}/seller-products/5`).reply(200, mockData);

    const res = await getOrdersBySellerId(5);
    expect(res.data[0].orderId).toBe(2);
  });

  it("should update order status", async () => {
    mock.onPut(`${BASE_URL}/status`).reply(200, { updated: true });

    const res = await updateOrderStatus({ orderId: 1, newStatusId: 2 });
    expect(res.data.updated).toBe(true);
  });

  it("should cancel order", async () => {
    mock.onDelete(`${BASE_URL}/cancel/1`).reply(200, { cancelled: true });

    const res = await cancelOrder(1);
    expect(res.data.cancelled).toBe(true);
  });
});
