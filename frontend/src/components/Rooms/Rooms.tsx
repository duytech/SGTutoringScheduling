import type { RoomSchedule } from "../../api/types";
import { Booking } from "../Booking";
import styles from "./Rooms.module.css";

export function Rooms({ rooms }: { rooms: RoomSchedule[] }) {
  return (
    <div className={styles.rooms}>
      {rooms.map((room) => (
        <div className={styles.room} key={room.roomId}>
          <h2>{room.roomName}</h2>
          {room.bookings.length > 0 ? (
            room.bookings.map((booking) => <Booking key={booking.id} booking={booking} />)
          ) : (
            <div className={styles.empty}>no bookings</div>
          )}
        </div>
      ))}
    </div>
  );
}
