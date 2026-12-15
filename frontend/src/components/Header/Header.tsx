import { DateNav } from "../DateNav";
import styles from "./Header.module.css";

type HeaderProps = {
  date: string;
  status: string;
  disabled: boolean;
  onDateChange: (date: string) => void;
};

export function Header({ date, status, disabled, onDateChange }: HeaderProps) {
  return (
    <header className={styles.header}>
      <h1>Bright Path Learning Centre</h1>
      <span className={styles.muted}>Room board for</span>
      <DateNav date={date} disabled={disabled} onDateChange={onDateChange} />
      <span className={styles.muted}>{status}</span>
    </header>
  );
}
