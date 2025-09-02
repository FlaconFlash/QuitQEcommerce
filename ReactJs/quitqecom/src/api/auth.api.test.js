import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import { login, registerUser, registerSeller } from "./auth.api";

const mock = new MockAdapter(axios);

describe("Auth API", () => {
  afterEach(() => {
    mock.reset();
  });

  it("should login successfully", async () => {
    const mockData = { token: "fake-jwt" };
    mock.onPost("http://localhost:5173/api/Authentication/login").reply(200, mockData);

    const response = await login({ username: "test", password: "123" });
    expect(response.data).toEqual(mockData);
  });

  it("should register user", async () => {
    const mockData = { message: "User registered" };
    mock.onPost("http://localhost:5173/api/Authentication/register/user").reply(200, mockData);

    const response = await registerUser({ username: "newUser" });
    expect(response.data.message).toBe("User registered");
  });

  it("should register seller", async () => {
    const mockData = { message: "Seller registered" };
    mock.onPost("http://localhost:5173/api/Authentication/register/seller").reply(200, mockData);

    const response = await registerSeller({ sellerName: "Shop" });
    expect(response.data.message).toBe("Seller registered");
  });
});
