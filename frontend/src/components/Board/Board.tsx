import type { Conflict, ScheduleDayResponse, TutorLoad } from "../../api/types";
import { Banner } from "../Banner";
import { Changes } from "../Changes";
import { Loads } from "../Loads";
import { Rooms } from "../Rooms";

type BoardProps = {
  date: string;
  schedule: ScheduleDayResponse;
  tutorLoads: TutorLoad[];
  conflicts: Conflict[];
};

export function Board({ date, schedule, tutorLoads, conflicts }: BoardProps) {
  return (
    <>
      <Banner conflicts={conflicts} />
      <Changes events={schedule.changes} day={date} />
      <Loads tutorLoads={tutorLoads} />
      <Rooms rooms={schedule.rooms} />
    </>
  );
}
