/**
 * Calendar date (without time) between the mat-datepicker and the API.
 *
 * mat-datepicker returns a Date at LOCAL midnight of the selected day, while the API works with UTC time
 * ("...Z"). So that the same day does not slip by one day because of the time zone, we send the date as
 * UTC midnight of that calendar day:
 *
 *   selected 15.10.2026. → "2026-10-15T00:00:00.000Z"
 *
 * and the other way around, "2026-10-15T00:00:00Z" from the server → Date for 15.10.2026 in the datepicker.
 * To display such dates, use DatePipe with the 'UTC' zone: {{ d | date: 'dd.MM.yyyy' : 'UTC' }}
 */

/** Date from the datepicker → ISO string (UTC midnight of the same calendar day). null stays null. */
export function toUtcDateIso(date: Date | null | undefined): string | null {
  if (!date) {
    return null;
  }
  return new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate())).toISOString();
}

/** ISO string from the server → Date (local midnight of the same UTC calendar day) for the datepicker. */
export function fromUtcDateIso(iso: string | null | undefined): Date | null {
  if (!iso) {
    return null;
  }
  const utc = new Date(iso);
  if (Number.isNaN(utc.getTime())) {
    return null;
  }
  return new Date(utc.getUTCFullYear(), utc.getUTCMonth(), utc.getUTCDate());
}
