import { describe, expect, test } from "vitest";
import { render, screen } from "@testing-library/react";
import { Rooms } from "./Rooms";
import type { RoomSchedule } from "../../api/types";

describe("Rooms", () => {
  test("shows a room name and its bookings", () => {
    const rooms: RoomSchedule[] = [
      {
        roomId: "room-1",
        roomName: "Room 1",
        bookings: [
          {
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
          },
        ],
      },
    ];

    render(<Rooms rooms={rooms} />);

    expect(screen.getByText("Room 1")).toBeInTheDocument();
    expect(screen.getByText("Student: An Nguyen")).toBeInTheDocument();
    expect(screen.getByText("Tutor: Ms. Linh")).toBeInTheDocument();
  });

  test("shows an empty-state message for a room with no bookings", () => {
    const rooms: RoomSchedule[] = [{ roomId: "room-2", roomName: "Room 2", bookings: [] }];

    render(<Rooms rooms={rooms} />);

    expect(screen.getByText("no bookings")).toBeInTheDocument();
  });
});
