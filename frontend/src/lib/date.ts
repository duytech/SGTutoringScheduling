// Length of a "yyyy-MM-dd" date.
const ISO_DATE_LENGTH = 10;

// Moves a "yyyy-MM-dd" date by whole days. Works in UTC so a DST change never skips a day.
export function shiftDate(date: string, days: number): string {
  const shifted = new Date(`${date}T00:00:00Z`);
  shifted.setUTCDate(shifted.getUTCDate() + days);

  return shifted.toISOString().slice(0, ISO_DATE_LENGTH);
}
