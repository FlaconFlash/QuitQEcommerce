// jest.setup.js
import "@testing-library/jest-dom";

// ✅ Keep router mock global (many components use it)
jest.mock("next/navigation", () => ({
  useRouter: () => ({
    push: jest.fn(),
    replace: jest.fn(),
    prefetch: jest.fn(),
  }),
}));
