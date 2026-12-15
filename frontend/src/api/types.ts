// Mirrors the server DTOs in Application/Contracts (System.Text.Json, camelCase).
// DateOnly -> "2026-03-06", TimeOnly -> "09:00:00", DateTimeOffset -> ISO-8601 with offset.

// Shared success/error envelope every endpoint responds with (Api/Contracts/ApiResponse.cs).
export interface ApiEnvelope<T> {
  data: T | null;
  error: { code: string; message: string } | null;
}

export type BookingStatus = "Booked" | "Cancelled" | "NoShow";
export type ConflictSeverity = "error" | "warning";

export interface Booking {
  id: string;
  date: string;
  startTime: string;
  endTime: string;
  durationMinutes: number;
  studentName: string;
  tutorId: string;
  tutorName: string;
  roomId: string;
  status: BookingStatus;
  groupId: string | null;
  movedAfterCutoff: boolean;
  conflictCodes: string[];
}

export interface RoomSchedule {
  roomId: string;
  roomName: string;
  bookings: Booking[];
}

export interface TutorLoad {
  tutorId: string;
  tutorName: string;
  bookingCount: number;
  limit: number;
  overLimit: boolean;
}

export interface Conflict {
  code: string;
  severity: ConflictSeverity;
  date: string;
  message: string;
  bookingIds: string[];
  tutorId: string | null;
  roomId: string | null;
  studentName: string | null;
}

export interface ConflictSummary {
  errors: number;
  warnings: number;
}

export interface ConflictsResponse {
  from: string | null;
  to: string | null;
  summary: ConflictSummary;
  conflicts: Conflict[];
}

export interface BookingEvent {
  bookingId: string;
  type: string;
  occurredAt: string;
  fromDate: string | null;
  fromStartTime: string | null;
  fromRoomId: string | null;
  toDate: string | null;
  toStartTime: string | null;
  toRoomId: string | null;
  reason: string | null;
  afterCutoff: boolean;
}

export interface ScheduleDayResponse {
  isMonday: boolean;
  rooms: RoomSchedule[];
  changes: BookingEvent[];
}

export interface TutorLoadsResponse {
  date: string;
  tutorLoads: TutorLoad[];
}
