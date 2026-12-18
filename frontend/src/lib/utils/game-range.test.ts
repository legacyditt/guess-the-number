import { describe, it, expect } from "vitest";
import { computeSearchWindow } from "./game-range";

describe("computeSearchWindow", () => {
  it("returns full 1..100 window when no guesses exist", () => {
    expect(computeSearchWindow(1, 100, [])).toEqual({
      low: 1,
      high: 100,
      candidates: 100,
    });
  });

  it("narrows window from low and high hints", () => {
    const window = computeSearchWindow(1, 100, [
      { guess: 25, hint: "low" },
      { guess: 42, hint: "low" },
      { guess: 64, hint: "high" },
    ]);
    expect(window).toEqual({ low: 43, high: 63, candidates: 21 });
  });
});
