import { useState } from "react";
import { PINNED_TODAY } from "../../api/schedule";
import { useBoardData } from "../../lib/useBoardData";
import { Board } from "../Board";
import { Header } from "../Header";
import { LoadingOverlay } from "../LoadingOverlay";
import styles from "./App.module.css";

export function App() {
  const [date, setDate] = useState(PINNED_TODAY);
  const { schedule, tutorLoads, conflicts, loading, status } = useBoardData(date);

  return (
    <>
      <Header date={date} status={status} disabled={loading} onDateChange={setDate} />
      <main className={styles.main} aria-busy={loading}>
        {loading && <LoadingOverlay />}
        {schedule && <Board date={date} schedule={schedule} tutorLoads={tutorLoads} conflicts={conflicts} />}
      </main>
    </>
  );
}
