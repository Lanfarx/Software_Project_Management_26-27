# Iteration planning: Tourist Itinerary Management System

## Sprint 1 scope and goal

For Sprint 1, we committed to US01 through US05 (16 Story Points total from `file_valutazione_user_story .xlsx`), starting with US01. Together, these five stories cover the core editorial and public browsing flow: creating a draft itinerary, adding and ordering geolocated stops (which defines the route segments), publishing the route, and letting tourists browse published itineraries.

We chose this slice first because every later story in the 24-story backlog (`user_stories.pdf` and `user_stories_sprint1_additional.pdf`) builds on itineraries, ordered stops, and segments, and because it gives us a working end-to-end backend flow to verify at the end of the sprint.

Sprint 1 documents:

- Acceptance criteria and our assumptions: [`docs/sprint1/acceptance-criteria.md`](sprint1/acceptance-criteria.md)
- Verification record: [`docs/sprint1/verification-report.md`](sprint1/verification-report.md)

**Sprint 1 outcome:** completed and released as `v0.1.0-sprint1` (16/16 Story Points accepted across US01–US05, 26/26 ACs passed, 16 actual hours logged, measured velocity = 16 SP, independently verified on `2026-12-07`).

## Sprint 2 scope and goal

For Sprint 2, we commit to the updated Product Owner specifications for US06 (`#26`), US07 (`#27`), and US08 (`#28`) from `user_stories_sprint1_US06_US08.pdf`. Together, these three stories introduce economic operator participation: opening published itineraries with an audit trail (`US06`), proposing experiences with pricing, weekly schedules, and duration on open segments (`US07`), and copying existing proposals across segments (`US08`).

Story Points for `US06`–`US08` are currently marked `To be estimated` (`TBD`) until we re-estimate them against the revised story scope (`file_valutazione_user_story .xlsx` retains the original baseline estimates for historical comparison).

Sprint 2 documents:

- Acceptance criteria and our assumptions: [`docs/sprint2/acceptance-criteria.md`](sprint2/acceptance-criteria.md)
- Verification record: [`docs/sprint2/verification-report.md`](sprint2/verification-report.md)

## How we estimate and track velocity

We size stories using Fibonacci Story Points (`1, 2, 3, 5, 8, 13`), combining logic complexity, implementation effort, and unknowns rather than hours. Across all 24 stories, our initial human estimates in `file_valutazione_user_story .xlsx` total 102 points.

Because we work asynchronously in 2-week sprints, we started Sprint 1 with a conservative 16-point commitment. Only stories that pass all acceptance criteria and meet [`docs/definition-of-done.md`](definition-of-done.md) count toward our measured velocity; incomplete stories carry zero points. With Sprint 1 achieving 16 SP, we will re-estimate the revised Sprint 2 stories (`US06`–`US08`) and rebalance Sprints 3 through 6 once Sprint 2 concludes.

## Sprint roadmap (forecast)

| Sprint | Stories                            | Story points | Deliverable                                                                                 |
| :----- | :--------------------------------- | :----------: | :------------------------------------------------------------------------------------------ |
| 1      | US01, US02, US03, US04, US05       | 16 (done)    | Draft creation, geolocated stops, stop ordering, publication, public catalog (`v0.1.0-sprint1`) |
| 2      | US06, US07 (split), US08           |     TBD      | Open participation (with audit), operator proposals (pricing/schedule/duration), copy proposal |
| 3      | US14, US15, US17, US20, US22, US21, US11 |  19 (est.)   | Proposal moderation and alerts, itinerary withdrawal/duplication, tourist selection         |
| 4      | US12, US13, US16, US23             |      17      | Cost calculation, personalized summary, proposal edits/withdrawal, keyword search           |
| 5      | US18 (split), US19, US24           |      15      | Map-ready route data, proposal resubmission, shareable summary link                         |
| 6      | US09 (split), US10 (split)         |      21      | Territory radius search and nearby-itinerary alerts for operators                           |

## Full backlog and dependencies

The Story Point values below are our team estimates from `file_valutazione_user_story .xlsx` (102 points total). Sprint 2-6 placements are an initial forecast.

| US   | Actor    | Story                                            | Depends on                   | Story points | Planned sprint |
| :--- | :------- | :----------------------------------------------- | :--------------------------- | :----------: | :------------: |
| US01 | Editor   | Create draft thematic itinerary                  | -                            |      3       |       1        |
| US02 | Editor   | Add and edit geolocated fixed stops              | US01                         |      5       |       1        |
| US03 | Editor   | Define and modify order of fixed stops           | US02                         |      3       |       1        |
| US04 | Editor   | Publish itinerary keeping fixed stop order       | US03                         |      3       |       1        |
| US05 | Tourist  | Browse published thematic itineraries            | US04                         |      2       |       1        |
| US06 | Editor   | Open itinerary to operator participation (updated PO spec + audit) | US04        | TBD (orig. 3) |       2        |
| US07 | Operator | Propose experience on open segment (pricing, schedule, duration)   | US02, US06  | TBD (orig. 8) |       2        |
| US08 | Operator | Copy a proposal to another segment (updated PO spec)               | US07        | TBD (orig. 3) |       2        |
| US14 | Editor   | Review pending operator proposals                                  | US07        |      3       |       3        |
| US15 | Editor   | Approve or reject operator proposals             | US14                         |      3       |       3        |
| US17 | Tourist  | View available experiences along segments        | US15, US05                   |      3       |       3        |
| US20 | Operator | Notify operator of proposal outcome              | US15                         |      2       |       3        |
| US22 | Editor   | Withdraw itinerary from publication              | US04, US06, US07             |      2       |       3        |
| US21 | Editor   | Duplicate existing itinerary as draft            | US01, US02, US03             |      3       |       3        |
| US11 | Tourist  | Select and deselect optional experiences         | US17                         |      3       |       3        |
| US12 | Tourist  | Calculate total cost of selected experiences     | US11, US07                   |      2       |       4        |
| US13 | Tourist  | Generate summary of personalized itinerary       | US11, US12                   |      5       |       4        |
| US16 | Operator | Modify or withdraw operator proposal             | US07, US15                   |      5       |       4        |
| US23 | Tourist  | Search itineraries by keyword and theme          | US05, US22                   |      5       |       4        |
| US18 | Tourist  | View fixed stops and selected experiences on map | US11, US05                   |      8       |       5        |
| US19 | Operator | Resubmit rejected operator proposal              | US07, US15, US16             |      2       |       5        |
| US24 | Tourist  | Shareable reference to personalized summary      | US11, US12, US13, US17, US22 |      5       |       5        |
| US09 | Operator | Find open itineraries within territory radius    | US06                         |      8       |       6        |
| US10 | Operator | Notify operator when nearby itinerary opens      | US06, US09                   |      13      |       6        |

Notes on sizing:

- US02 (5 SP) and US18 (8 SP) carry extra weight because of coordinate validation, stop editing, and map-ready route payloads.
- US09 (8 SP) and US10 (13 SP) have the highest uncertainty due to segment-radius distance checks, notification preferences, and duplicate prevention.
- Under the updated PO specification (11 Dec 2026), pricing moved into US07 and US08 covers copying an existing proposal to another segment; required development and verification order in Sprint 2 is `US06 -> US07 -> US08` (with US06–US08 estimated individually on the `1, 2, 3, 5, 8, 13` scale).

## Splitting stories rated 8 or higher

Before starting work on stories sized at 8 or 13 points, we plan to split each into smaller deliverables:

- **US07 (TBD, orig. 8 SP):** separate core proposal submission on an open segment (pricing and coordinates) from optional weekly schedule/time-slot and duration validation, closed-participation checks, and approved-only tourist visibility rules.
- **US18 (8 SP):** separate returning ordered fixed stops for map display from overlaying and updating selected experiences.
- **US09 (8 SP):** separate searching open itineraries by location and radius from returning matching segments and empty-result messages.
- **US10 (13 SP):** separate operator notification preference management from deduplicated alert generation when an itinerary opens.

## Sprint 1 Task Breakdown (Human Baseline vs. LLM Review)

We fill in `Human Baseline Task`, `Owner`, and `Est. Hours` ourselves first and commit them before running an LLM check. Once our baseline is committed, we all use the same prompt below so the comparison stays consistent:

```text
Context: We are building a backend-only .NET 10 REST API (PostgreSQL + EF Core, xUnit + FluentAssertions, no UI, pre-existing accounts via X-Editor-Id and X-User-Role headers) for a Tourist Itinerary Management System.

User Story (<USXX>, <SP> SP):
<paste verbatim story description and all Acceptance Conditions AC01..AC0N>

Our Human Task Breakdown:
<paste your Task ID | Task | Est. Hours rows>

Review our task breakdown against every Acceptance Condition and our Definition of Done (automated unit/integration tests, EF Core migrations if needed, Postman collection, verification report).
List concisely:
1. Missed activities or hidden technical tasks.
2. Missing edge cases or negative test scenarios.
3. Tasks whose effort looks underestimated, and a brief suggested final task list.
Do not write code.
```

### US01: Create draft thematic itinerary (3 SP)

| Task ID | Human Baseline Task                                                                         | Owner   | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases)                                                                                                                                                                                                                                                  | Final Agreed Task                                                                                                                                                                                                                |
| :------ | :------------------------------------------------------------------------------------------ | :------ | :--------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `T1`    | Verify and analyze requirements (geographic area, duplicate titles, public catalog)         | Lanfarx | <1         | [All] Missing explicit decisions on geographic area format, field length limits, draft ownership (creator-only vs any editor), and `ProblemDetails` error contract; [Sonnet] clarify public catalog verification boundary.                                                                            | Finalize US01 requirements and contract decisions: field rules/lengths, duplicate-title policy, creator-only draft ownership, public catalog scope, and `ProblemDetails` error format (<1h).                                     |
| `T2`    | Create the Itinerary entity with Draft status and the database migration                    | Lanfarx | <1         | [All] Make unique ID generation and `ResponsibleEditorId` explicit; [Sonnet] include solution/DbContext bootstrap, extensible `ItineraryStatus` enum, audit fields (`CreatedAt`/`UpdatedAt`), and SQL/empty-DB migration verification.                                                                | Bootstrap solution/DbContext if needed, create `Itinerary` entity (`Id`, `ResponsibleEditorId`, extensible `ItineraryStatus` defaulting to `Draft`, audit fields), EF Core configuration, and verify PostgreSQL migration (~1h). |
| `T3`    | Handle X-Editor-Id and X-User-Role headers and block non-Editor users                       | Lanfarx | <1         | [All] Clarify `401` (missing/malformed headers) vs `403` (non-Editor role), role case sensitivity/whitespace, and `X-Editor-Id` validation; [Gemini/Sonnet] add centralized `ProblemDetails` mapping and OpenAPI header config (est. tight at `<1`).                                                  | Implement `X-Editor-Id` / `X-User-Role` header parsing and authorization (`401`/`403`, trimmed/case-insensitive role), centralized RFC 7807 `ProblemDetails` handling, and OpenAPI header support (~1h).                         |
| `T4`    | Develop the endpoint to create an itinerary, with field validation and clear error messages | Lanfarx | 1          | [All] Use dedicated DTOs to prevent mass-assignment (`Status`, `Id`, `ResponsibleEditorId` server-assigned), validate `null`/empty/whitespace-only and length bounds, return `201 Created` with ID/`Location`, and guarantee nothing is persisted on error.                                           | Build `POST` create-itinerary endpoint with dedicated DTOs, server-assigned `Draft` status/ID/editor, field-level validation (`ProblemDetails`), and `201 Created` with `Location` header (1h).                                  |
| `T5`    | Develop the endpoint to reopen a draft and ensure it does not appear in the public catalog  | Lanfarx | <1         | [All] Enforce draft ownership/auth on reopen and return `404` on unknown IDs; provide a concrete `Published`-only public catalog query/endpoint to verify AC02 (est. tight at `<1`).                                                                                                                  | Build `GET` draft-reopen endpoint (enforcing `Editor` role, creator ownership, `404` on missing ID) and a minimal `Published`-only public catalog query/endpoint to verify AC02 (~1h).                                           |
| `T6`    | Write automated tests (unit and integration) for all positive and negative cases            | Lanfarx | 1          | [All] Most underestimated task: needs `WebApplicationFactory` + isolated PostgreSQL test DB fixture; missing negative cases (`401` vs `403`, cross-editor reopen, `404`, whitespace/length/malformed JSON, mass-assignment, distinct IDs, DB unchanged on error, draft excluded from public catalog). | Set up `WebApplicationFactory` + PostgreSQL integration test harness and write unit + integration tests covering all AC01–AC05 positive/negative cases, no-persistence, and catalog-isolation checks (~1h).                      |
| `T7`    | Prepare the Postman collection, the verification report, and perform final code review      | Lanfarx | 1          | [All] Tight estimate for 3 deliverables; [Gemini/Sonnet] add positive/negative Postman assertions and AC-to-test traceability in report; [GPT] capture created ID in Postman for reopen request; [Sonnet] include migration SQL check in review.                                                      | Build runnable Postman collection (positive/negative cases, capturing created ID for reopen), compile AC01–AC05 verification report with test evidence, and complete final code + migration review (~1h).                        |

### US02: Add and edit geolocated fixed stops (5 SP)

| Task ID | Human Baseline Task                                                                               | Owner          | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases)                                                                                                                                                      | Final Agreed Task                                                                                                                                                                                                                                                                                                                                                                                                                         |
| :------ | :------------------------------------------------------------------------------------------------ | :------------- | :--------- | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `T1`    | Identify the fields and attributes of the geolocated stop entity                                  | TommasoCosci03 | <1         | Specify required fields, coordinate precision and behavior for missing or malformed values, editable fields, and the draft detail contract for the stop list and map (AC01–AC04).                         | Define required `name`, `description`, latitude, and longitude, including precision and inclusive bounds. Define editable fields, omission rules, and the API contract for the stop list and map data (0.5 h).                                                                                                                                                                                                                            |
| `T2`    | Implement the corresponding software entity and the corresponding DB operation                    | TommasoCosci03 | <1         | EF Core mapping and migration verification can make the baseline estimate tight if the schema changes (AC01, AC04).                                                                                       | Implement the stop entity and persistence with an EF Core relationship to its itinerary. If the schema changes, add and verify the migration on PostgreSQL with existing US01 drafts (1–1.5 h).                                                                                                                                                                                                                                           |
| `T3`    | Handle X-Editor-Id and X-User-Role headers and block non-Editor users                             | TommasoCosci03 | <1         | Header and role checks alone leave unknown editor IDs and valid editors without permission on the target itinerary unaddressed. The estimate depends on what US01 provides (AC05).                        | Reuse the US01 header and error handling. Verify that `X-Editor-Id` identifies an existing editor with the `Editor` role who is responsible for the target itinerary. Share that authorization check across creation and editing (~1h).                                                                                                                                                                                            |
| `T4`    | Develop the endpoint for creating a stop, validate its fields, its behavoìiour and error messages | TommasoCosci03 | 1.5        | Creation needs an explicit draft-state check, persistence under the target itinerary, and a fresh read that verifies both the stop list and map data (AC01, AC02, AC04).                                  | Add the create endpoint with shared authorization and coordinate validation. Require a draft and persist the stop under that itinerary. Update draft details as needed to return ordered stops, coordinates, and derived segments, confirm the initial order with US03, and verify the new stop through a fresh read (1.5 h).                                                                                                             |
| `T5`    | Develop the endpoint for editing a stop while its itinerary is still a draft.                     | TommasoCosci03 | <1         | Editing needs a check that the stop belongs to the itinerary in the route, consistent handling of omitted fields, and a fresh read after saving. These checks may push the estimate over 1 h (AC03–AC05). | Add the edit endpoint using the same authorization, draft-state, and coordinate checks as creation. Apply the agreed omission rules, reject a stop from another itinerary, and confirm the saved values through a fresh draft detail request (~1h).                                                                                                                                                                                |
| `T6`    | Write automated tests to verify that the feature works in the different cases.                    | TommasoCosci03 | 1.5        | The baseline estimate is tight for unit and PostgreSQL integration tests, boundary cases on both writes, authorization failures, and persistence checks (AC01–AC05).                                      | Add unit and PostgreSQL integration tests for AC01–AC05. Cover zero, exact bounds, and just-outside coordinates on both writes. Cover missing, blank, null, or malformed inputs, invalid headers, unknown or unauthorized editors, non-draft itineraries, and unknown or mismatched IDs. Verify the stop list and map data after creation, the updated values after editing, and unchanged stored data after rejected writes (1.5h). |
| `T7`    | Prepare the Postman collection, verify and update the documentation,  review the code.            | TommasoCosci03 | 1          | The collection must be runnable, and the verification report needs a result and evidence for each acceptance condition. The estimate depends on how much Postman setup can be reused (AC01–AC05).         | Update and run the Postman collection, update affected documentation, and record `Pass` or `Fail` with evidence for each of AC01–AC05 in the Sprint 1 verification report. Review the code and any migration before requesting teammate review (1–1.5 h).                                                                                                                                                                                 |

### US03: Define and modify order of fixed stops (3 SP)

| Task ID | Human Baseline Task | Owner | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases) | Final Agreed Task |
| :------ | :------------------ | :---- | :--------- | :--------------------------------------------------- | :---------------- |
| `T1`    | Check requirements and edge cases for stop ordering (duplicates, stops from other itineraries, segment recalculation) | Frenco2003 | <1 | Need to agree on the exact endpoint route, 1-based vs 0-based indexing, what happens if an itinerary has 0 or 1 stops, and the error response format (AC01–AC04). | Confirm the reorder endpoint contract, indexing rule, behavior on 0/1 stops, and standard `ProblemDetails` errors (<1h). |
| `T2`    | Add or update the order/position field on the stop entity and check if a DB migration is needed | Frenco2003 | <1 | Swapping stop positions in PostgreSQL can trigger unique constraint errors mid-update if not handled carefully, and reads must explicitly order by position (AC02). | Check/update the stop position field, handle safe atomic position updates in EF Core, and run a migration if the schema changes (<1h). |
| `T3`    | Reuse the `X-Editor-Id` and `X-User-Role` checks so only the responsible editor can reorder stops on a draft | Frenco2003 | <1 | Make sure missing headers (`401`), wrong role/editor (`403`), unknown itinerary (`404`), and already published itineraries (`409`) are all handled (AC01). | Reuse US01/US02 auth and ownership checks (`401`/`403`), return `404` for missing itineraries, and block reordering if not in `Draft` (~1h). |
| `T4`    | Build the endpoint to update the stop order, recalculate consecutive segments, and keep stop details unchanged | Frenco2003 | 1.5 | Need to validate that the request includes all existing stops of the itinerary once (rejecting duplicates, missing stops, or foreign IDs) without saving partial changes on error (AC03–AC05). | Implement the reorder endpoint validating the exact list of itinerary stops (`400`), updating positions without touching name/description/coordinates, and returning updated stops and segments (1.5h). |
| `T5`    | Write unit and integration tests for valid reordering, segment updates, and error cases | Frenco2003 | 1 | Estimate is tight for full PostgreSQL integration tests: must also verify DB persistence after a fresh read, unchanged stop fields, and no DB changes on failed requests (AC01–AC05). | Write xUnit and PostgreSQL integration tests covering valid reordering, recalculated segments, unchanged stop data, invalid lists, and auth/status errors (1.5h). |
| `T6`    | Update Postman collection, fill in the sprint verification report, and review the code | Frenco2003 | 1 | Postman requests need assertions for both valid and invalid reorders, and every AC needs concrete test evidence in the report (AC01–AC05). | Update and run Postman collection, record `Pass`/`Fail` evidence for AC01–AC05 in `verification-report.md`, log actual hours in the Excel sheet, and do final code review (1h). |

### US04: Publish itinerary keeping stop order (3 SP)

| Task ID | Human Baseline Task                                                                                                                                      | Owner   | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases)                                                                                                                                                                                                                                                                                                 | Final Agreed Task                                                                                                                                                                                                                                                                                              |
| :------ | :------------------------------------------------------------------------------------------------------------------------------------------------------- | :------ | :--------- | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `T1`    | Verify and analyze requirements like what makes a fixed stop "valid", publication prerequisites, catalog visibility                                      | Lanfarx | <1         | [All] Freeze AC04 strategy (post-publish immutability vs snapshot), AC06 closed operator-participation state, aggregated `ProblemDetails` error format, and re-publish behavior (`409` vs idempotent); [Sonnet/GPT] clarify valid-stop rules (blank fields, duplicate/invalid positions) and concurrency policy.                                     | Finalize US04 requirements and contract decisions: valid-stop rules, post-publish immutability (per PDF assumption v), `409 Conflict` on re-publish, aggregated `ProblemDetails` error format, public DTO contract, and closed operator participation invariant (AC06) (<1h).                                  |
| `T2`    | Add the Published status transition on the Itinerary entity and a migration                                                                              | Lanfarx | <1         | [All] Model separate operator-participation state (default closed, unchanged on publish) and guard `Draft -> Published` + post-publish immutability; [Gemini/Sonnet] add `PublishedAt` and safe migration for existing `Draft` rows; [Sonnet/GPT] consider concurrency token and `Status` index.                                                     | Update `Itinerary` domain model (`Draft -> Published` transition, `PublishedAt`, closed operator-participation state untouched by publish, post-publish mutation guard, `Status` index/concurrency check if needed) and verify EF Core migration on existing drafts (~1h).                                     |
| `T3`    | Develop the endpoint to publish an itinerary, checking title, theme, description and at least two fixed stops, with clear error messages listing what is missing | Lanfarx | 1          | [All] Missing `X-Editor-Id`/`X-User-Role` auth & ownership (`401`/`403`), `404` on unknown ID, already-published handling, aggregated AC05 validation (including whitespace-only fields & invalid stops), atomic no-write on failure, and AC06 invariant (est. tight at `1`); [Sonnet] add OpenAPI annotations.                                      | Build `POST` publish endpoint reusing US01 auth/ownership (`401`/`403`), `404`/`409` guards, full AC01 validation with aggregated `ProblemDetails` errors (AC05), atomic save keeping operator participation closed (AC06), and OpenAPI metadata (~1h).                                                          |
| `T4`    | Make the public catalog show published itineraries with their fixed stops in the saved order                                                             | Lanfarx | 1          | [All] Filter `Published`-only on both list and detail endpoints, enforce explicit EF Core `OrderBy` on stop position, and return tourist DTOs (hiding editor fields, `404` on `Draft` detail); [Sonnet] avoid N+1 (`AsNoTracking`/projection) and verify empty-catalog behavior (est. tight at `1`).                                                   | Update public catalog endpoints (list + detail) to return only `Published` itineraries via tourist DTOs (`404` on `Draft`), with explicit EF Core `OrderBy` on saved stop order and `AsNoTracking` projection (1h).                                                                                            |
| `T5`    | Write automated tests (unit and integration) for all positive and negative cases                                                                         | Lanfarx | 1          | [All] Most underestimated task: missing negative/boundary matrix (whitespace fields, multiple shortcomings at once, 0/1/2 stops, invalid stop among 2, `401`/`403`/`404`/`409`, DB unchanged on error, reordered stops vs ID order from PostgreSQL, `Draft` excluded from catalog, post-publish edit blocked, AC06); [Sonnet/GPT] add double/concurrent publish test. | Write xUnit + FluentAssertions unit and PostgreSQL integration tests covering AC01–AC06: aggregated validation & boundary cases, auth/ownership (`401`/`403`/`404`/`409`), no-write on error, explicit DB stop ordering, `Draft` isolation, post-publish immutability, double/concurrent publish, and AC06 (~1h). |
| `T6`    | Prepare the Postman collection, the verification report, and perform final code review                                                                   | Lanfarx | 1          | [All] Tight estimate for 3 deliverables; [Gemini/Sonnet] include positive/negative/auth Postman flows and AC01–AC06 traceability in verification report; [Sonnet/GPT] check migration on existing data and keep artifact prep distinct from final code review.                                                                                       | Update and run Postman collection (happy, validation, auth, catalog order, AC06 cases), record AC01–AC06 evidence in `verification-report.md`, and complete final code + migration review (~1h).                                                                                                               |

### US05: Browse published thematic itineraries (2 SP)

| Task ID | Human Baseline Task | Owner | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases) | Final Agreed Task |
| :------ | :------------------ | :---- | :--------- | :--------------------------------------------------- | :---------------- |
| `T1`    | Verify requirements and API contracts for public itinerary list and detail views (`AC01`–`AC05`) | Frenco2003 | <1 | Clarify `shortDescription` derivation/truncation rules, public summary vs. detail DTO fields (hiding internal editor metadata), empty-catalog JSON envelope (`items` + `message`), and deterministic ordering of the public list (`AC02`, `AC05`). | Finalize US05 public catalog contracts: summary vs. detail tourist DTOs, `shortDescription` rule, deterministic list ordering, and empty-catalog message payload (<1h). |
| `T2`    | Update public catalog list endpoint to return only `Published` itineraries with `title`, `theme`, `shortDescription`, and an understandable message when empty | Frenco2003 | 1 | Ensure anonymous access works even when auth headers are omitted or ignored, filter strictly by `Published` status with `AsNoTracking` projection, and return a clear human-readable message alongside `[]` when no published itineraries exist (`AC01`, `AC02`, `AC04`, `AC05`). | Update `GET /api/itineraries` to allow unauthenticated browsing, project `Published` itineraries (`title`, `theme`, `shortDescription`, `id`) via `AsNoTracking`, and return an explanatory message when empty (1h). |
| `T3`    | Implement/verify public itinerary detail endpoint returning description, ordered fixed stops, and map coordinates/segments (`404` on `Draft` or missing ID) | Frenco2003 | 1 | Enforce explicit `OrderBy` on stop position in EF Core, include stop coordinates plus derived route segments for map representation, and return `404 ProblemDetails` for both non-existent and `Draft` IDs without leaking existence (`AC03`, `AC04`). | Implement/verify `GET /api/itineraries/{id}` returning full description, explicitly ordered fixed stops with coordinates and segments, and `404 ProblemDetails` for `Draft` or unknown IDs (1h). |
| `T4`    | Write unit and integration tests covering anonymous access, `Draft` exclusion, ordered stops/map data, and empty catalog message | Frenco2003 | 1 | Estimate is tight if covering all negative/boundary cases: test empty catalog message, mixed `Draft`/`Published` isolation on list and detail (`404` on `Draft` and malformed/unknown GUID), stop sequence preservation after reordering, and no auth headers required (`AC01`–`AC05`). | Write xUnit and PostgreSQL integration tests covering anonymous list/detail access, `Draft` exclusion (`404` on detail), ordered stops and map coordinates/segments, and empty catalog message (1–1.5h). |
| `T5`    | Update Postman collection, record verification evidence in `verification-report.md` and `README.md`, and perform code review | Frenco2003 | 1 | Include Postman requests for empty catalog, populated list, valid detail, and `404` on `Draft` ID; record `Pass`/`Fail` evidence for `AC01`–`AC05` in `verification-report.md` and `README.md` before final review (`DoD`). | Update and run Postman collection (empty, list, detail, `Draft` 404), record `AC01`–`AC05` evidence in `verification-report.md` and `README.md`, and complete code review (1h). |

## Sprint 2 Task Breakdown (Human Baseline vs. LLM Review)

Keep each story's table empty until its owner writes and commits their own Human Baseline (`Task ID`, `Human Baseline Task`, `Owner`, `Est. Hours`) first. Once the human baseline is committed, run the LLM review prompt below before filling `LLM Review Findings` and `Final Agreed Task`:

```text
Context: We are building a backend-only .NET 10 REST API (PostgreSQL + EF Core, xUnit + FluentAssertions, no UI, pre-existing accounts via X-Editor-Id / X-Operator-Id and X-User-Role headers) for a Tourist Itinerary Management System.

User Story (<USXX>, <SP> SP):
<paste verbatim story description and all Acceptance Conditions AC01..AC0N from docs/sprint2/acceptance-criteria.md>

Our Human Task Breakdown:
<paste your Task ID | Task | Est. Hours rows>

Review our task breakdown against every Acceptance Condition and our Definition of Done (automated unit/integration tests, EF Core migrations if needed, Postman collection, verification report).
List concisely:
1. Missed activities or hidden technical tasks.
2. Missing edge cases or negative test scenarios.
3. Tasks whose effort looks underestimated, and a brief suggested final task list.
Do not write code.
```

### US06: Open an itinerary to participation by economic operators (SP: 3)

| Task ID | Human Baseline Task | Owner | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases) | Final Agreed Task |
| :------ | :------------------ | :---- | :--------- | :--------------------------------------------------- | :---------------- |
| T1 | Implement the corresponding controls for itinerary "Published" and "Open" states made by an operator | TommasoCosci03 | <0.5 | The editor endpoint needs its own `Published` guard (AC01, AC04). The operator submission path will enforce `Open` (AC02). | Add the `Published` precondition to US06. Return `409 Conflict` for drafts. Enforce `Open` in the US07 submission handler. |
| T2 | Implement the control for being sure that the proposal is referred to a segment of the itinerary | TommasoCosci03 | <0.5 | A valid pair of stop IDs must be consecutive, in order, and belong to the target itinerary (AC02). | Track segment validation under US07. Link its successful submission test to US06 AC02. |
| T3 | Implement the explanatory message when the ParticipationStatus is "Closed" | TommasoCosci03 | <0.5 | The closed-state error needs an explanatory message and a test that confirms rejection saves no proposal (AC03). | Return an explanatory `ProblemDetails` from the US07 submission handler when participation is closed. Cover it in the shared integration flow. |
| T4 | Handle X-Editor-Id and X-User-Role headers and block non-Editor users | TommasoCosci03 | <0.5 | A caller with the `Editor` role may still lack permission on the target itinerary (AC05). | Reuse caller-header handling and require the responsible editor for both transitions. Cover `401` for missing or invalid headers and `403` for a wrong role or another editor. |
| T5 | Develop the endpoint for updating the ParticipationStatus field | TommasoCosci03 | 1 | The estimate is tight if it also covers closing, input validation, and failure handling (AC01, AC04). | Implement and persist both transitions while preserving `Published`. Define responses for unknown itineraries, invalid status values, and requests that repeat the current status. |
| T6 | Write automated tests to verify that the feature works in the different cases | TommasoCosci03 | 1 | Re-estimate for unit tests, PostgreSQL integration tests, and audit read-back (AC01, AC04–AC06). AC02–AC03 need the combined flow. | Test successful open and close, drafts, authorization failures, invalid input, unchanged state on rejection, and persisted audit entries. With US07, test successful submission when open and rejection when closed. |
| T7 | Prepare the Postman collection, verify and update the documentation, review the code | TommasoCosci03 | <1 | Re-estimate for Postman execution, peer review, and gathering per-AC evidence in addition to writing the collection. | Update and run Postman, update affected docs, complete peer review, and record observed local, CI `.trx`, and Postman evidence in the verification report. Cite the combined flow for AC02–AC03. |

### US07: Propose an experience associated with an itinerary segment (SP: 8)

| Task ID | Human Baseline Task | Owner | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases) | Final Agreed Task |
| :------ | :------------------ | :---- | :--------- | :--------------------------------------------------- | :---------------- |

### US08: Copy a proposal to another segment (SP: TBD)

| Task ID | Human Baseline Task | Owner | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases) | Final Agreed Task |
| :------ | :------------------ | :---- | :--------- | :--------------------------------------------------- | :---------------- |

