import axios from "axios";
import MockAdapter from "axios-mock-adapter";
import { getCategories, addCategory, updateCategory, deleteCategory } from "./category.api";

const mock = new MockAdapter(axios);
const BASE_URL = "http://localhost:5173/api/Category";

describe("Category API", () => {
  afterEach(() => mock.reset());

  it("should fetch categories", async () => {
    const mockData = [{ id: 1, name: "Electronics" }];
    mock.onGet(BASE_URL).reply(200, mockData);

    const res = await getCategories();
    expect(res.data).toEqual(mockData);
  });

  it("should add category", async () => {
    mock.onPost(BASE_URL).reply(200, { created: true });

    const res = await addCategory({ name: "New Category" });
    expect(res.data.created).toBe(true);
  });

  it("should update category", async () => {
    mock.onPut(BASE_URL).reply(200, { updated: true });

    const res = await updateCategory({ id: 1, name: "Updated" });
    expect(res.data.updated).toBe(true);
  });

  it("should delete category", async () => {
    mock.onDelete(`${BASE_URL}/1`).reply(200, { deleted: true });

    const res = await deleteCategory(1);
    expect(res.data.deleted).toBe(true);
  });
});
