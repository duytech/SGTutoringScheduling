import type { Booking as BookingModel } from "../../api/types";
import styles from "./BookingBadges.module.css";

type BookingBadgesProps = {
  booking: Pick<BookingModel, "conflictCodes" | "groupId" | "movedAfterCutoff" | "status">;
};

export function BookingBadges({ booking }: BookingBadgesProps) {
  const badges = [
    ...booking.conflictCodes.map((code) => ({ className: styles.badge, text: code })),
    ...(booking.groupId ? [{ className: `${styles.badge} ${styles.pair}`, text: "exam pair" }] : []),
    ...(booking.movedAfterCutoff ? [{ className: `${styles.badge} ${styles.moved}`, text: "moved late" }] : []),
    ...(booking.status !== "Booked" ? [{ className: `${styles.badge} ${styles.cancelled}`, text: booking.status }] : []),
  ];

  if (badges.length === 0) return null;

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
