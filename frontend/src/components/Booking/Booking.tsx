import type { Booking as BookingModel } from "../../api/types";
import { formatTime } from "../../lib/format";
import { BookingBadges } from "../BookingBadges";
import styles from "./Booking.module.css";

export function Booking({ booking }: { booking: BookingModel }) {
  const clash = booking.conflictCodes.length > 0;
  const rowClassName = clash ? styles.clash : booking.movedAfterCutoff ? styles.movedLate : "";

  return (
    <div className={`${styles.booking} ${rowClassName}`.trimEnd()}>
      <span className={styles.time}>
        {formatTime(booking.startTime)}–{formatTime(booking.endTime)}
      </span>
      <div className={styles.who}>{`Student: ${booking.studentName}`}</div>
      <div className={styles.who}>{`Tutor: ${booking.tutorName}`}</div>
      <BookingBadges booking={booking} />
    </div>
  );
}
