import { describe, expect, test, vi } from "vitest";
import { fireEvent, render, screen } from "@testing-library/react";
import { DateNav } from "./DateNav";
import { PINNED_TODAY } from "../../api/schedule";

describe("DateNav", () => {
  test("Back and Next move the date by one day", () => {
    const onDateChange = vi.fn();
    render(<DateNav date="2026-03-06" disabled={false} onDateChange={onDateChange} />);

    fireEvent.click(screen.getByText("Back"));
    fireEvent.click(screen.getByText("Next"));

    expect(onDateChange).toHaveBeenNthCalledWith(1, "2026-03-05");
    expect(onDateChange).toHaveBeenNthCalledWith(2, "2026-03-07");
  });

  test("clearing the date picker falls back to the pinned today", () => {
    const onDateChange = vi.fn();
    render(<DateNav date="2026-03-04" disabled={false} onDateChange={onDateChange} />);

    fireEvent.change(screen.getByDisplayValue("2026-03-04"), { target: { value: "" } });

    expect(onDateChange).toHaveBeenCalledWith(PINNED_TODAY);
  });

  test("disables every control while the board is loading", () => {
    render(<DateNav date="2026-03-06" disabled={true} onDateChange={vi.fn()} />);

    expect(screen.getByText("Back")).toBeDisabled();
    expect(screen.getByText("Next")).toBeDisabled();
    expect(screen.getByDisplayValue("2026-03-06")).toBeDisabled();
  });
});
