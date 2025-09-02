import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import { getUserProfile, updateUserProfile, deleteUser, getAllUsers, getUserAddresses } from "./user.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/User";

describe("User API", () => {
  afterEach(() => mock.reset());

  it("should fetch user profile", async () => {
    const mockData = { id: 1, username: "John" };
    mock.onGet(`${BASE_URL}/1`).reply(200, mockData);

    const res = await getUserProfile(1);
    expect(res.data.username).toBe("John");
  });

  it("should update user profile", async () => {
    mock.onPut(BASE_URL).reply(200, { updated: true });

    const res = await updateUserProfile({ id: 1, username: "Jane" });
    expect(res.data.updated).toBe(true);
  });

  it("should delete user", async () => {
    mock.onDelete(`${BASE_URL}/1`).reply(200, { deleted: true });

    const res = await deleteUser(1);
    expect(res.data.deleted).toBe(true);
  });

  it("should fetch all users", async () => {
    const mockData = [{ id: 1, username: "UserA" }];
    mock.onGet(`${BASE_URL}/all`).reply(200, mockData);

    const res = await getAllUsers();
    expect(res.data.length).toBe(1);
  });

  it("should fetch user addresses", async () => {
    const mockData = [{ id: 10, city: "Pondicherry" }];
    mock.onGet(`${BASE_URL}/1/addresses`).reply(200, mockData);

    const res = await getUserAddresses(1);
    expect(res.data[0].city).toBe("Pondicherry");
  });
});
