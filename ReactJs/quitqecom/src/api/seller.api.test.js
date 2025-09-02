import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import { getSellerProfile, updateSellerProfile, deleteSeller, getAllSellers } from "./seller.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/Seller";

describe("Seller API", () => {
  afterEach(() => mock.reset());

  it("should fetch seller profile", async () => {
    const mockData = { id: 1, name: "Shop" };
    mock.onGet(`${BASE_URL}/1`).reply(200, mockData);

    const res = await getSellerProfile(1);
    expect(res.data.name).toBe("Shop");
  });

  it("should update seller profile", async () => {
    mock.onPut(BASE_URL).reply(200, { updated: true });

    const res = await updateSellerProfile({ id: 1, name: "Updated Shop" });
    expect(res.data.updated).toBe(true);
  });

  it("should delete seller", async () => {
    mock.onDelete(`${BASE_URL}/1`).reply(200, { deleted: true });

    const res = await deleteSeller(1);
    expect(res.data.deleted).toBe(true);
  });

  it("should get all sellers", async () => {
    const mockData = [{ id: 1, name: "Seller A" }];
    mock.onGet(`${BASE_URL}/all`).reply(200, mockData);

    const res = await getAllSellers();
    expect(res.data.length).toBe(1);
  });
});
