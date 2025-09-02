import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import { getAllProductStatusMasters } from "./status.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/StatusMaster";

describe("Status API", () => {
  afterEach(() => mock.reset());

  it("should fetch product status masters", async () => {
    const mockData = [{ id: 1, status: "Available" }];
    mock.onGet(`${BASE_URL}/products`).reply(200, mockData);

    const res = await getAllProductStatusMasters();
    expect(res.data[0].status).toBe("Available");
  });
});
