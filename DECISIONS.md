# DECISIONS

## 1. Questions I would ask the owner first

- **Exam pairs** — an accepted product rule, or something Mai does by hand?
  I assume accepted, and model it as lessons that share a `group_id`, created
  by an explicit pairing action. The engine treats a pair as one occupancy
  block; the move endpoint refuses to move a paired lesson on its own.
  If it is *not* accepted, those rows are historical workarounds and I would
  flag them like any other duplicate.

- **The historical export** — preserve exactly even where it breaks the
  rules, or reject bad rows on import? I assume preserve. The database loads
  the CSV as-is and the engine reports the breaches on top.

- **Cancelled vs no-show** — does the slot free up? I assume **cancelled
  frees** it, **no-show does not** (matches the fee rules). The engine ignores
  cancelled bookings and keeps no-shows.

- **The 16:00 cut-off** — "the day before" means the day before the *lesson*,
  and the centre runs on Da Nang time (UTC+7). I assumed both. Also: if a
  lesson is moved *twice*, is the cut-off judged against the original date or
  the current one? I use the date the lesson was on when the move was made
  (that is what the tutor was last told).

- **Tutor-fault cancellation** (`L017`, tutor sick, inside 4h): does the
  family fee apply? Rule as written only covers a family cancelling. Left as a
  manual-review question — out of this feature's scope.

- Does an exam pair count as **one or two** lessons in a tutor's daily load?
  I count two.

## 2. Where the brief does not fully hold together

- Owner: double-booking means "the system is broken." Receptionist:
  deliberately double-books for exam pairs. Read as: exam pairs are a
  **separate, explicit concept** (`group_id`); everything else that collides
  is a real conflict.

- "No tutor more than 6 a day" is a stated rule the business itself breaks
  (the seed has a real 7-lesson day). Read as a **warning**, not a hard block.
  A move that would push a tutor over 6 is allowed but reported as a warning.

## 3. Assumptions I had to invent

- The export is historical truth; it loads without being "fixed".
- A room hosts one lesson at a time unless the lessons are a confirmed pair.
- Only non-cancelled lessons count toward tutor load (booked + no-show).
- The seed CSV has no group column, so the exam-pair `group_id` is assigned
  at import from a known lesson-id set (`L009`, `L010`), not inferred from the
  note text.
- Lessons keep their duration and tutor across a move; only date, start time
  and room can change.

## 4. Features I considered

- Validate a new booking at creation time.
- Read-only "today" dashboard grouped by room.
- Cancellation handling with fee computation.
- **Move / reschedule with post-cut-off change tracking.**
- Tutor-facing mobile schedule view.
- Bulk import/export tooling.

## 5. The one feature I chose, and why

**Reschedule a lesson** (`POST /api/bookings/{id}/move`), with an append-only
event log and post-cut-off change visibility. The board is there to prove it
works.

Reasons:

- It is the only candidate that both **changes state** and touches the rule
  the brief states most carefully — "changes made after 16:00 the day before
  must be visible as changes, not silent overwrites." A validate-only or
  read-only feature never engages with it.
- It exercises the conflict rules for real: the move is refused when it would
  create a clash, using the **same engine** the board uses to display them —
  one implementation, not two.
- `L032`'s note ("moved from Sunday") shows the centre already does this and
  the current export loses the history. The event log is the fix.

An earlier version of this repo had a `POST /bookings/validate` endpoint that
checked a booking and persisted nothing. That was a partial feature sitting
next to this one, and its overlap check ignored exam pairs. It has been
removed.

## 6. Data model

EF Core over SQL Server (localhost, Windows auth). Originally SQLite; switched
on request. The provider swap was mechanical — the model uses only
provider-agnostic mappings (`HasConversion<string>()` for enums; `DateOnly`/
`TimeOnly` map to `date`/`time`), so only the package, `UseSqlServer(...)`, the
connection string and the regenerated `InitialCreate` migration changed.

- `Tutors` — `Id`, `Name`, `Subject`, `Phone`
- `Rooms` — `Id`, `Name` (R1…R6; a table so the board shows empty rooms and
  the move endpoint can validate the target room)
- `Bookings` (a booked lesson) — `Id`, `StudentName`, `BookingDate`,
  `StartTime`, `DurationMinutes`, `TutorId` → `Tutors`, `RoomId` → `Rooms`,
  `Status` (`Booked` / `Cancelled` / `NoShow`), `GroupId` (nullable, exam
  pairs), `CancelledAt`, `Note`, `RowVersion` (`rowversion`, EF Core
  concurrency token)
- `BookingEvents` — append-only. `Id`, `BookingId` → `Bookings`, `Type`
  (`Created` / `Moved`), `OccurredAt`, the `From*` / `To*` slot fields for a
  move, `Reason`, `AfterCutoff`

The current-state row plus the event log: a move updates the row **and**
writes an event, so what a tutor was last told is never lost.

Not built: a `Student` entity (student identity is a name string here — a real
gap, see §11), a `lesson_groups` table (a bare `group_id` is enough until
pairing has its own attributes), cancel/no-show intents.

## 7. Representing a change made after the tutor was told

`BookingEvent.AfterCutoff` is set when `now > 16:00 the day before the lesson`
(`CentreCalendar.ChangeCutoff`). `GET /api/schedule` returns those events for
the day in a `changes` list and marks the lesson `movedAfterCutoff`; the board
shows them in a "tell the tutors" panel. Nothing about the change is silent.

`IClock` (`Application/Abstractions`) exists only for this write-side rule —
`now` there must be authoritative, not something a client asserts. The read
endpoint `GET /api/schedule` takes an explicit `date` and never touches the
clock; the board's default day is a client-side constant.

## 8. Which rules live in the database and which in code

**Database (schema / migration):** foreign keys `Booking.TutorId`,
`Booking.RoomId`, `BookingEvent.BookingId`; required columns; non-unique indexes
on `(TutorId, BookingDate)` and `(RoomId, BookingDate)`; `Booking.RowVersion`,
so of two concurrent moves of the same lesson the later write is refused
(`move_retry`) instead of overwriting the first. It is not exposed in the API,
so a client acting on an outdated screen is not detected.

**Code (the engine + the move service):** tutor / room / student overlap,
exam-pair exclusion, tutor daily limit, Monday closure, the cut-off
calculation.

**Why:** even the "physical" rules cannot be constraints here — the seed
export already violates them, so a unique index would fail the import.
Overlap is interval math, not a uniqueness check. The daily limit is a policy
the business overrides. The database guarantees referential integrity; the
engine judges everything that needs interpretation, on data the database is
required to accept.

## 9. API shape

- `POST /api/bookings/{id}/move` — the intent. One endpoint, one action; no
  generic `PUT /lessons/{id}`.
- `GET /api/bookings/{id}/history` — the audit trail.
- `GET /api/schedule?date=` — the board's data (rooms with per-lesson conflict
  codes, post-cut-off changes) in one call. The day's conflict list is not
  folded in: it is its own read view under `conflicts`, same reasoning as the
  tutor-loads split below.
- `GET /api/tutors/loads?date=` — per-tutor lesson count for the day plus the
  over-the-6-limit flag. Its own view under the `tutors` resource, not folded
  into the schedule payload: it answers a different question and the board still
  surfaces the same overload through the `TUTOR_DAILY_LIMIT` conflict.
- `GET /api/bookings/conflicts?from=&to=` — the engine over a range (the whole week, or
  `from` = `to` for one day, which is how the board fills its banner).

The board (the React app under `frontend/`) calls `GET /api/schedule`,
`GET /api/tutors/loads` and `GET /api/bookings/conflicts` (single day). `App` issues all
three together in one `Promise.all` behind a single loading flag: the date picker
is disabled and the board dimmed behind a spinner until the whole day is ready.
The trade-off is all-or-nothing — any one of the three failing shows "failed to
load" for the board, rather than each view degrading on its own. `move` and
`history` are API-only — no UI reaches them; the board stays a read-only proof of
the move feature.

An earlier throwaway static board (`Api/wwwroot/index.html`, one hand-written
HTML file) was removed once the React app covered the same views. The `Api`
project now serves JSON only.

## 10. One endpoint I rejected

`PUT /lessons/{id}`. The brief calls it out, and it would make a move, a
cancellation and a room change indistinguishable in the data. Cancel and
no-show, when built, get their own intent endpoints writing their own events.

## 11. What I know is weak

- **Student identity is a name string.** Student-overlap matching is
  `OrdinalIgnoreCase` on that string — two real students with the same name
  collide. A `Student` table is the right fix.
- Overlap detection is O(n²) per day. Fine for one centre's week; for years of
  history it needs an indexed range query or a sweep line.
- Exam-pair grouping is seeded from a hard-coded id set. Real pairing needs
  its own endpoint.
- No end-to-end HTTP tests — the services and the engine are covered; the
  route wiring is only exercised by hand.
- Moving a lesson twice records both moves but the board's `changes` list does
  not collapse them into a net "here is where it is now".

## 12. Reflection — with another week

- a `Student` entity and real student references
- cancel / no-show intent endpoints with the 4-hour fee rule and the
  tutor-fault case
- move an exam pair as a unit
- HTTP-level tests with `WebApplicationFactory`
- let the board filter to one tutor (the tutor-facing view)

## 13. Where my AI assistant helped

- summarising the brief and its contradictions
- cross-checking the seed data for every conflict class
- scaffolding the EF layer, migrations and the test fixtures
- drafting this document

## 14. One suggestion I threw away

Enforcing every rule as a hard database constraint. Less code, but the seed
export — which the brief says is what really happened — would not load. The
feature exists to report on and safely change data that breaks the rules, so
the rules cannot live where they would reject that data.

## 15. Layering (Clean Architecture)

The whole .NET side lives under `backend/` (`frontend/` and the docs stay at the
repo root):

```
backend/
  TutoringScheduling.slnx, Directory.Build.props
  seed-data/       lessons_export.csv, tutors.csv
  Domain/ Application/ Infrastructure/ Api/ Tests/
```

It is split into four projects, each depending only on the ones inside it:

| Layer | Project | Depends on | Holds |
| --- | --- | --- | --- |
| Entities | `Domain` | — | `Booking`, `BookingEvent`, `Room`, `Tutor`, `CentreCalendar`, the status/limit rules |
| Use cases | `Application` | Domain | `MoveBookingService`, `ScheduleService`, `TutorService`, `ConflictDetector`, the DTO contracts, and the ports `IClock` plus `IBookingStore` / `IRoomStore` / `IBookingEventStore` / `IMoveRecorder` |
| Frameworks | `Infrastructure` | Application | `AppDbContext`, migrations, the EF Core stores (`BookingStore`, `RoomStore`, `BookingEventStore`, `MoveRecorder`), `PinnedClock`, the CSV seeder |
| Composition | `Api` | Application, Infrastructure | Minimal API endpoints (JSON only), `Program.cs` |

`Tests/ArchitectureTests` makes the rule enforceable: it fails if `Application`
ever references EF Core or ASP.NET.

The repo's `.editorconfig` also turns on one Roslynator formatting analyzer,
`RCS0008` (blank line between a closing brace and the next statement), as an
`error` — the backend counterpart of the frontend's blank-line-before-`return`
lint rule.

Sonar's cognitive-complexity rule (max 15 per method/function) is enforced as
an `error` on both sides: `S3776` from `SonarAnalyzer.CSharp` in the backend
build (every other Sonar rule that fired is switched off in `.editorconfig`),
and `sonarjs/cognitive-complexity` in the frontend's oxlint config. The
expression-complexity rule is enforced the same way on both sides: `S1067` in
the backend and `sonarjs/expression-complexity` in the frontend — one
expression holds at most 3 of `&&`, `||` and `?:`. Magic numbers (Sonar
`S109`) are an `error` too: `S109` in the backend and
oxlint's `no-magic-numbers` in the frontend — any literal other than -1, 0 or 1
needs a named constant. Duplicated
strings (Sonar `S1192`) are an `error` as well: `S1192` in the backend and
`sonarjs/no-duplicate-string` in the frontend — a string literal used 3 or more
times needs a named constant. Test code is exempt from `S109` and `S1192` on
both sides. Nested ternaries (Sonar `S3358`) are an `error` too, tests included:
`S3358` in the backend and `sonarjs/no-nested-conditional` in the frontend.
Assignments inside another expression (Sonar `S1121`) are an `error` as well,
tests included: `S1121` in the backend and `sonarjs/no-nested-assignment` in
the frontend. Every `if`/`else`/loop body needs braces, tests included: Sonar
`S121` in the backend and oxlint's `curly` in the frontend. Redundant LINQ
steps, such as `Where(...).Count()`, are an `error` in the backend only (Sonar
`S2971`), tests included. The rule does not flag an early `ToList()` on an EF
Core query, so that still needs review. A redundant `else` after a branch that
already exits is an `error` too, tests included: Roslynator's `RCS1211` in the
backend (Sonar has no such rule) and oxlint's `no-else-return` in the frontend,
which only covers branches that end in `return`.

The frontend's `npm run lint` runs oxlint only. The rules oxlint lacks
(`sonarjs/*`, `@stylistic/*`) are loaded from their ESLint plugins through
oxlint's `jsPlugins`. That feature is still in alpha, so those rules need a
recheck when oxlint is upgraded. In return there is one linter and one config.

### The persistence ports

The use-case services previously took `AppDbContext` directly. They now depend
on a small port per aggregate, each owned by `Application` with
intention-revealing methods that return materialised domain objects — no
`IQueryable` crosses the boundary:

| Port | Methods | Consumers |
| --- | --- | --- |
| `IBookingStore` | `FindBookingAsync`, `GetBookingsByDateAsync`, `GetBookingsInRangeAsync` | `ScheduleService`, `TutorService`, `MoveBookingService` |
| `IRoomStore` | `RoomExistsAsync`, `GetRoomsAsync` | `ScheduleService`, `MoveBookingService` |
| `IBookingEventStore` | `GetBookingEventsAsync`, `GetCutoffMovesTouchingDayAsync` | `ScheduleService` |
| `IMoveRecorder` | `RecordMoveAsync` (persists the moved lesson + its event as one unit of work) | `MoveBookingService` |

`Infrastructure` supplies one EF Core class per port. They started as a single
`IScheduleStore` / `ScheduleStore` pair; that class did four unrelated jobs and
forced every consumer to depend on the whole surface, so it was split along the
aggregates it touched.

### The use-case services

The three use-case services front an interface too — `IScheduleService`,
`ITutorService`, `IMoveBookingService`, each beside its implementation in
`Application/UseCases`. DI maps interface → class; the API endpoints and the
service tests depend on the interface. This is consistency with the ports rather
than necessity: there is one implementation of each, and the tests exercise the
concrete class directly. It buys a clean seam for a decorator (logging, caching,
metrics) and keeps every consumer depending on a contract, not a class.

### Trade-off against the brief

`CLAUDE.md` says *"don't build a repository interface unless tests need it"*,
and by that yardstick these ports are more than the feature strictly
requires — the SQL Server-backed tests worked fine against a concrete `DbContext`.
The ports and the service interfaces are here deliberately, to make the
dependency rule real rather than a convention, at the cost of a handful of
one-implementation interfaces. If the goal were minimal footage for the
reschedule feature alone, the services would keep taking `AppDbContext` and the
solution would stay a single project with folders.
