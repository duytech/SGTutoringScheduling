import { PINNED_TODAY } from "../../api/schedule";
import { shiftDate } from "../../lib/date";
import styles from "./DateNav.module.css";

type DateNavProps = {
  date: string;
  disabled: boolean;
  onDateChange: (date: string) => void;
};

export function DateNav({ date, disabled, onDateChange }: DateNavProps) {
  const goToPreviousDay = () => onDateChange(shiftDate(date, -1));
  const goToNextDay = () => onDateChange(shiftDate(date, 1));

  // Clearing the date picker falls back to the pinned "today".
  const pickDate = (picked: string) => onDateChange(picked || PINNED_TODAY);

  return (
    <>
      <button type="button" className={styles.navButton} disabled={disabled} onClick={goToPreviousDay}>
        Back
      </button>
      <input
        type="date"
        className={styles.dateInput}
        value={date}
        disabled={disabled}
        onChange={(event) => pickDate(event.target.value)}
      />
      <button type="button" className={styles.navButton} disabled={disabled} onClick={goToNextDay}>
        Next
      </button>
    </>
  );
}
