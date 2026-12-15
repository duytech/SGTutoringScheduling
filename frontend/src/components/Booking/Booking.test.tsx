import { describe, expect, test } from "vitest";
import { render, screen } from "@testing-library/react";
import { Booking } from "./Booking";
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
});
