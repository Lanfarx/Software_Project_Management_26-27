# Sprint 2: Verbatim acceptance criteria (US06-US08)

Source documents and tracking references:

- [`Itinerari_Collaborativi_Configurabili.pdf`](../../Itinerari_Collaborativi_Configurabili.pdf) (Project Description and Functional Specifications)
- `user_stories_sprint1_US06_US08.pdf` (Updated Product Owner specification for US06-US08, supplied separately and tracked verbatim in GitHub Issues `#26`, `#27`, `#28`; not committed to the repository)
- [`user_stories.pdf`](../../user_stories.pdf) (General definitions, explicit assumptions, and Done Done rules)
- [`docs/sprint1/acceptance-criteria.md`](../sprint1/acceptance-criteria.md) (Completed Sprint 1 baseline, released as `v0.1.0-sprint1`)
- [`file_valutazione_user_story .xlsx`](../../file_valutazione_user_story%20.xlsx) (Evaluation spreadsheet; `US-06` through `US-08` Story Points to be re-estimated against the updated specification)

## Verbatim definitions and rules (from `user_stories.pdf`)

### Definitions

> Fixed stop: a place that is part of the route established by the editor. Segment: the stretch between two consecutive fixed stops. Optional experience: an activity proposed by an operator, associated with a segment and selectable by the tourist after approval.

### Explicit assumptions used in the specification

> (i) an itinerary must have at least two stops to be published; (ii) approval of proposals is the editor’s responsibility; (iii) prices are in euros per person, with no purchase functionality; (iv) geographic relevance is given by the distance from at least one segment within a configurable radius; (v) editing of stops applies to draft itineraries. These assumptions must be confirmed by the Product Owner before release.

### Done Done rule and Product Owner verification sheet

> A story can be accepted by the Product Owner when all of its acceptance conditions have been verified in the agreed environment, the results are recorded, and there are no open blocking defects. In addition, the team’s Definition of Done (e.g., automated tests, code review and integration) is required, without confusing it with the story’s functional criteria alone.
>
> For each story, report ID, version/release, environment and test date, evidence (screenshots, reports or links to tests), the outcome of each AC (Pass/Fail), residual defects and final decision (Accepted/Not accepted). If an AC fails, the story must not be marked Done Done.

## Sprint 2 user stories and acceptance conditions

### US06 (`US-06` in `.xlsx`, Story Points: `To be estimated`, GitHub Issue `#26`)

- Epic: Epic 3 - Participation of economic operators
- Actor: Editor
- User story description: As an editor, I want to open an itinerary to participation by economic operators, so that they can propose optional experiences to associate with its segments.

| AC ID    | Verbatim Acceptance Condition                                                                        |
| :------- | :--------------------------------------------------------------------------------------------------- |
| **AC01** | The editor can set participation to Open for an itinerary in Published status.                       |
| **AC02** | When participation is Open, operators can submit proposals referring to the itinerary’s segments.    |
| **AC03** | When participation is Closed, the system rejects new proposals with an explanatory message.          |
| **AC04** | The itinerary’s Published status does not change when participation is opened or closed.             |
| **AC05** | Only an authorized editor can change the participation status.                                       |
| **AC06** | The system records the editor, date and time of every participation status change.                   |

### US07 (`US-07` in `.xlsx`, Story Points: `To be estimated`, GitHub Issue `#27`)

- Epic: Epic 3 - Participation of economic operators
- Actor: Economic operator
- User story description: As an economic operator, I want to propose one of my experiences, specifying its details (description, location, price, days and times, duration) and associating it with a specific segment of an itinerary open to participation, so that I can offer my services to tourists following that itinerary.

| AC ID    | Verbatim Acceptance Condition                                                                                                                                                                     |
| :------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **AC01** | An authenticated operator can select an itinerary with Open participation and one of its existing segments.                                                                                         |
| **AC02** | The proposal contains at least a title, description, geographic location with valid coordinates, associated segment and an indication of whether the experience is Free or Paid.                   |
| **AC03** | For a Free experience, the stored and returned cost is zero; for a Paid experience, a numeric price greater than zero, expressed in euros per person, is mandatory.                               |
| **AC04** | The system rejects negative, non-numeric or missing amounts for a Paid experience.                                                                                                                 |
| **AC05** | The operator can optionally specify one or more days of the week with their time slots (the start must precede the end and time slots on the same day must not overlap) and an indicative duration in minutes, as an integer greater than zero. |
| **AC06** | When valid data is submitted, the system saves the proposal in Pending approval status and associates it with the operator.                                                                       |
| **AC07** | If mandatory fields are missing or data is invalid, the system does not record the proposal and indicates which data must be corrected.                                                           |
| **AC08** | Experiences cannot be proposed for itineraries with Closed participation.                                                                                                                           |
| **AC09** | An unapproved proposal cannot be selected by the tourist; for Approved proposals, price, days, time slots and duration are returned by the tourist consultation services before selection.         |
| **AC10** | Changing the price of an already approved proposal returns it to Pending approval status, as specified by US16.                                                                                     |

### US08 (`US-08` in `.xlsx`, Story Points: `To be estimated`, GitHub Issue `#28`)

- Epic: Epic 3 - Participation of economic operators
- Actor: Economic operator
- User story description: As an economic operator, I want to copy one of my proposals to another segment, so that I do not have to re-enter all the data for an experience I can offer at multiple points.

| AC ID    | Verbatim Acceptance Condition                                                                                                                                                                     |
| :------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **AC01** | The owning operator can copy one of their proposals, in any status, to an existing segment of an itinerary with Open participation, including an itinerary different from the original one.        |
| **AC02** | The copy includes all the original data (title, description, location, free status or price, days, time slots and duration, where present); the operator can modify them before submission and the US07 validation rules apply. |
| **AC03** | When valid data is submitted, the system saves the copy as a new proposal in Pending approval status, associated with the operator and the chosen segment; the original proposal’s data and status remain unchanged. |
| **AC04** | Copying to the same segment as the source proposal is rejected with an explanatory message.                                                                                                         |
| **AC05** | Copying a proposal owned by another operator, to a nonexistent segment or to an itinerary with Closed participation is rejected with an explanatory message and creates no proposal.                 |
| **AC06** | The system preserves the link between the copy and the original, with date and time; subsequent modification or withdrawal of either proposal (US16) does not change the other.                     |

## Dependencies and development constraints (from PDF §§3–4)

| Story | Depends on  | Prerequisite for                                       |
| :---- | :---------- | :----------------------------------------------------- |
| US06  | US04        | US07, US08, US14                                       |
| US07  | US02, US06  | US08, US11, US12, US13, US14, US15, US16, US17         |
| US08  | US07        | US14, US15                                             |

- **Development and verification order:** `US06 -> US07 -> US08` (dependent stories may be estimated independently, but must not be developed or verified before their prerequisites).
- **Backend only:** no UI is developed; ACs are verified directly on the system services (requests, returned payloads, messages, and persisted states), assuming `US02` (stops and segments) and `US04` (publication) from Sprint 1 are available.
- **Estimation scale:** estimate each story individually on the Fibonacci scale (`1, 2, 3, 5, 8, 13`) assuming prerequisites are already ready.

## Our assumptions for Sprint 2

Like the explicit assumptions in the PDFs, the points below state how we handle details left open because we are building backend REST APIs with no UI. We work with these defaults unless we decide to change them:

1. Operator authentication headers (`US07 AC01`, `US08 AC01/AC05`): editor endpoints keep `X-Editor-Id` + `X-User-Role: Editor`; economic operator endpoints use `X-Operator-Id` + `X-User-Role: Operator`. Missing or blank identity/role headers return `401 Unauthorized`; a wrong role or non-owner access returns `403 Forbidden` using RFC 7807 `ProblemDetails`.
2. Editor ownership and participation audit (`US06 AC01/AC04/AC05/AC06`): only the responsible editor (`ResponsibleEditorId`) of a `Published` itinerary can set `ParticipationStatus` to `Open` or `Closed`; attempting to change participation on a `Draft` itinerary returns `409 Conflict`. Every change records `EditorId`, resulting status (and previous status), and UTC timestamp (`ChangedAtUtc`).
3. Segment identification without a `Segments` table (`US07 AC01/AC02`, `US08 AC01/AC04/AC05`): segments remain derived dynamically from consecutive ordered fixed stops. Proposals reference a segment by the ordered pair `(FromStopId, ToStopId)`, validated against consecutive stops (`Position` and `Position + 1`) of the target itinerary. Same-segment detection in `US08 AC04` compares `(ItineraryId, FromStopId, ToStopId)`.
4. Extensible `ProposalStatus` (`US07 AC06/AC09/AC10`, `US08 AC01/AC03/AC06`): model `ProposalStatus` with `PendingApproval`, `Approved`, `Rejected`, and `Withdrawn` so moderation (`US14`/`US15`) and full operator editing/withdrawal (`US16`) extend cleanly in later sprints while allowing full automated verification of Sprint 2 ACs.
5. Pricing rules (`US07 AC02/AC03/AC04`): explicit `Free` or `Paid` pricing indicator plus `PriceEur` (`decimal`). `Free` stores and returns `0` (rejecting a non-zero price when `Free` is selected); `Paid` requires a numeric amount strictly greater than `0` in euros per person (with no payments or bookings).
6. Location, schedule, and duration (`US07 AC02/AC05`): reuse the `Coordinates` value object (finite `latitude` in `[-90, 90]`, `longitude` in `[-180, 180]`) alongside a location description/label; optional weekly schedule specifies days of the week (`Monday`–`Sunday`) with time slots enforcing `startTime < endTime` and no overlaps on the same day; optional `durationMinutes` is an integer strictly greater than `0`.
7. Cross-story verification boundaries (`US07 AC09/AC10`, `US08 AC06`): public tourist itinerary detail (`GET /api/itineraries/{id}`) includes only `Approved` proposals (exposing price/free indication, days, time slots, and duration) and excludes `PendingApproval`, `Rejected`, and `Withdrawn` proposals; the proposal aggregate enforces the `Approved -> PendingApproval` transition on price change (`US07 AC10`); copied proposals persist `SourceProposalId` and `CopiedAtUtc` while cloning all proposal data independently (`US08 AC06`).
8. Story Points and evaluation spreadsheet: `US06–US08` are marked `To be estimated` in Sprint 2 docs until re-estimated against the updated specification; `file_valutazione_user_story .xlsx` is updated manually by the team.

## Out-of-scope stories

Stories `US09–US24` remain out of scope for Sprint 2 (moderation endpoints `US14`/`US15`, full operator modify/withdraw endpoints `US16`, tourist selection/cost/summary `US11–US13`/`US17`/`US18`/`US24`, territory radius search and notifications `US09`/`US10`/`US20`, itinerary withdrawal/duplication/search `US21–US23`, and resubmission `US19`). We keep `ItineraryStatus`, `ParticipationStatus`, and `ProposalStatus` easy to extend in subsequent sprints.
