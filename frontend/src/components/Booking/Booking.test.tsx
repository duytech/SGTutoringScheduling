import { describe, expect, test } from "vitest";
import { render, screen } from "@testing-library/react";
import { Booking } from "./Booking";
import styles from "./Booking.module.css";
import type { Booking as BookingModel } from "../../api/types";

const baseBooking: BookingModel = {
  id: "booking-1",
  date: "2026-03-05",
  startTime: "09:00:00",
  endTime: "10:00:00",
  durationMinutes: 60,
  studentName: "An Nguyen",
  tutorId: "tutor-1",
  tutorName: "Ms. Linh",
  roomId: "room-1",
  status: "Booked",
  groupId: null,
  movedAfterCutoff: false,
  conflictCodes: [],
};

describe("Booking", () => {
  test("shows the formatted time range, student and tutor", () => {
    render(<Booking booking={baseBooking} />);

    expect(screen.getByText("09:00–10:00")).toBeInTheDocument();
    expect(screen.getByText("Student: An Nguyen")).toBeInTheDocument();
    expect(screen.getByText("Tutor: Ms. Linh")).toBeInTheDocument();
  });

  test("renders badges for a booking with conflicts", () => {
    render(<Booking booking={{ ...baseBooking, conflictCodes: ["ROOM_DOUBLE_BOOK"] }} />);

    expect(screen.getByText("ROOM_DOUBLE_BOOK")).toBeInTheDocument();
  });

  test.each([
    { name: "plain", overrides: {}, expected: styles.booking },
    {
      name: "clashing",
      overrides: { conflictCodes: ["ROOM_DOUBLE_BOOK"] },
      expected: `${styles.booking} ${styles.clash}`,
    },
    {
      name: "moved late",
      overrides: { movedAfterCutoff: true },
      expected: `${styles.booking} ${styles.movedLate}`,
    },
    {
      name: "clashing and moved late",
      overrides: { conflictCodes: ["ROOM_DOUBLE_BOOK"], movedAfterCutoff: true },
      expected: `${styles.booking} ${styles.clash}`,
    },
  ])("styles a $name booking row", ({ overrides, expected }) => {
    const { container } = render(<Booking booking={{ ...baseBooking, ...overrides }} />);

    expect(container.firstElementChild?.className).toBe(expected);
  });
});
