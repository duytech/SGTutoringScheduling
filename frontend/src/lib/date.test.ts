import { describe, expect, test } from "vitest";
import { shiftDate } from "./date";

describe("shiftDate", () => {
  test("moves forward one day", () => {
    expect(shiftDate("2026-03-06", 1)).toBe("2026-03-07");
  });

  test("moves back one day", () => {
    expect(shiftDate("2026-03-06", -1)).toBe("2026-03-05");
  });

  test("crosses a month boundary", () => {
    expect(shiftDate("2026-02-28", 1)).toBe("2026-03-01");
  });
});
