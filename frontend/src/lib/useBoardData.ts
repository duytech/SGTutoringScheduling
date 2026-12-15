import { useEffect, useState } from "react";
import type { Conflict, ScheduleDayResponse, TutorLoad } from "../api/types";
import { fetchSchedule } from "../api/schedule";
import { fetchTutorLoads } from "../api/tutors";
import { fetchConflicts } from "../api/conflicts";

export type BoardData = {
  schedule: ScheduleDayResponse | null;
  tutorLoads: TutorLoad[];
  conflicts: Conflict[];
  loading: boolean;
  status: string;
};

// Loads everything the board shows for one day, reloading when the date changes.
export function useBoardData(date: string): BoardData {
  const [schedule, setSchedule] = useState<ScheduleDayResponse | null>(null);
  const [tutorLoads, setTutorLoads] = useState<TutorLoad[]>([]);
  const [conflicts, setConflicts] = useState<Conflict[]>([]);
  const [loading, setLoading] = useState(true);
  const [status, setStatus] = useState("");

  useEffect(() => {
    // Ignores a response that arrives after the date has changed again.
    let cancelled = false;
    setLoading(true);

    Promise.all([fetchSchedule(date), fetchTutorLoads(date), fetchConflicts(date)])
      .then(([day, loads, dayConflicts]) => {
        if (cancelled) {
          return;
        }

        setLoading(false);
        setSchedule(day);
        setTutorLoads(loads.tutorLoads);
        setConflicts(dayConflicts.conflicts);

        if (day.isMonday) {
          setStatus("centre closed (Monday)");
        } else {
          setStatus("");
        }
      })
      .catch((reason) => {
        if (cancelled) {
          return;
        }

        setLoading(false);
        console.error(`board fetch failed for ${date}`, reason);
        setStatus("failed to load");
      });

    return () => {
      cancelled = true;
    };
  }, [date]);

  return { schedule, tutorLoads, conflicts, loading, status };
}
