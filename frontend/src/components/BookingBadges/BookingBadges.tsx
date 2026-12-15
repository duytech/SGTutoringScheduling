import type { Booking as BookingModel } from "../../api/types";
import styles from "./BookingBadges.module.css";

type BookingBadgesProps = {
  booking: Pick<BookingModel, "conflictCodes" | "groupId" | "movedAfterCutoff" | "status">;
};

type Badge = {
  className: string;
  text: string;
};

export function BookingBadges({ booking }: BookingBadgesProps) {
  const badges: Badge[] = [];

  for (const conflictCode of booking.conflictCodes) {
    badges.push({ className: styles.badge, text: conflictCode });
  }

  const isExamPair = booking.groupId !== null;

  if (isExamPair) {
    badges.push({ className: `${styles.badge} ${styles.pair}`, text: "exam pair" });
  }

  if (booking.movedAfterCutoff) {
    badges.push({ className: `${styles.badge} ${styles.moved}`, text: "moved late" });
  }

  const isNotBooked = booking.status !== "Booked";

  if (isNotBooked) {
    badges.push({ className: `${styles.badge} ${styles.cancelled}`, text: booking.status });
  }

  if (badges.length === 0) {
    return null;
  }

  return (
    <div className={styles.badges}>
      {badges.map((badge, index) => (
        <span key={index} className={badge.className}>
          {badge.text}
        </span>
      ))}
    </div>
  );
}
