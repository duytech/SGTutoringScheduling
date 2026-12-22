import type { Booking as BookingModel } from "../../api/types";
import { formatTime } from "../../lib/format";
import { BookingBadges } from "../BookingBadges";
import styles from "./Booking.module.css";

function getRowClassName(booking: BookingModel) {
  if (booking.conflictCodes.length > 0) {
    return styles.clash;
  }

  if (booking.movedAfterCutoff) {
    return styles.movedLate;
  }

  return "";
}

export function Booking({ booking }: { booking: BookingModel }) {
  return (
    <div className={`${styles.booking} ${getRowClassName(booking)}`.trimEnd()}>
      <span className={styles.time}>
        {formatTime(booking.startTime)}–{formatTime(booking.endTime)}
      </span>
      <div className={styles.who}>{`Student: ${booking.studentName}`}</div>
      <div className={styles.who}>{`Tutor: ${booking.tutorName}`}</div>
      <BookingBadges booking={booking} />
    </div>
  );
}
