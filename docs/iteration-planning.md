# Iteration planning: Tourist Itinerary Management System

## Sprint 1 scope and goal

For Sprint 1, we committed to US01 through US05 (16 Story Points total from `file_valutazione_user_story .xlsx`), starting with US01. Together, these five stories cover the core editorial and public browsing flow: creating a draft itinerary, adding and ordering geolocated stops (which defines the route segments), publishing the route, and letting tourists browse published itineraries.

We chose this slice first because every later story in the 24-story backlog (`user_stories.pdf` and `user_stories_sprint1_additional.pdf`) builds on itineraries, ordered stops, and segments, and because it gives us a working end-to-end backend flow to verify at the end of the sprint.

Sprint 1 documents:

- Acceptance criteria and our assumptions: [`docs/sprint1/acceptance-criteria.md`](sprint1/acceptance-criteria.md)
- Verification record: [`docs/sprint1/verification-report.md`](sprint1/verification-report.md)

## How we estimate and track velocity

We size stories using Fibonacci Story Points (`1, 2, 3, 5, 8, 13`), combining logic complexity, implementation effort, and unknowns rather than hours. Across all 24 stories, our human estimates in `file_valutazione_user_story .xlsx` total 102 points.

Because we work asynchronously in 2-week sprints, we start Sprint 1 with a conservative 16-point commitment. Only stories that pass all acceptance criteria and meet [`docs/definition-of-done.md`](definition-of-done.md) count toward our measured velocity; incomplete stories carry zero points. Once Sprint 1 finishes, we will use our actual velocity to adjust the forecast for Sprints 2 through 6.

## Sprint roadmap (forecast)

| Sprint | Stories                            | Story points | Deliverable                                                                            |
| :----- | :--------------------------------- | :----------: | :------------------------------------------------------------------------------------- |
| 1      | US01, US02, US03, US04, US05       |      16      | Draft creation, geolocated stops, stop ordering, publication, public catalog           |
| 2      | US06, US07 (split), US08, US14     |      17      | Open participation, operator experience proposals with pricing, editor review          |
| 3      | US15, US17, US20, US22, US21, US11 |      16      | Proposal decisions and alerts, itinerary withdrawal and duplication, tourist selection |
| 4      | US12, US13, US16, US23             |      17      | Cost calculation, personalized summary, proposal edits/withdrawal, keyword search      |
| 5      | US18 (split), US19, US24           |      15      | Map-ready route data, proposal resubmission, shareable summary link                    |
| 6      | US09 (split), US10 (split)         |      21      | Territory radius search and nearby-itinerary alerts for operators                      |

## Full backlog and dependencies

The Story Point values below are our team estimates from `file_valutazione_user_story .xlsx` (102 points total). Sprint 2-6 placements are an initial forecast.

| US   | Actor    | Story                                            | Depends on                   | Story points | Planned sprint |
| :--- | :------- | :----------------------------------------------- | :--------------------------- | :----------: | :------------: |
| US01 | Editor   | Create draft thematic itinerary                  | -                            |      3       |       1        |
| US02 | Editor   | Add and edit geolocated fixed stops              | US01                         |      5       |       1        |
| US03 | Editor   | Define and modify order of fixed stops           | US02                         |      3       |       1        |
| US04 | Editor   | Publish itinerary keeping fixed stop order       | US03                         |      3       |       1        |
| US05 | Tourist  | Browse published thematic itineraries            | US04                         |      2       |       1        |
| US06 | Editor   | Open itinerary to operator participation         | US04                         |      3       |       2        |
| US07 | Operator | Propose experience on an open segment            | US06                         |      8       |       2        |
| US08 | Operator | Specify free or paid experience and price        | US07                         |      3       |       2        |
| US14 | Editor   | Review pending operator proposals                | US07                         |      3       |       2        |
| US15 | Editor   | Approve or reject operator proposals             | US14                         |      3       |       3        |
| US17 | Tourist  | View available experiences along segments        | US15, US05                   |      3       |       3        |
| US20 | Operator | Notify operator of proposal outcome              | US15                         |      2       |       3        |
| US22 | Editor   | Withdraw itinerary from publication              | US04, US06, US07             |      2       |       3        |
| US21 | Editor   | Duplicate existing itinerary as draft            | US01, US02, US03             |      3       |       3        |
| US11 | Tourist  | Select and deselect optional experiences         | US17                         |      3       |       3        |
| US12 | Tourist  | Calculate total cost of selected experiences     | US11, US08                   |      2       |       4        |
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
- US08 (3 SP) is paired with US07 in Sprint 2 because an operator cannot submit a proposal without specifying whether it is free or paid.

## Splitting stories rated 8 or higher

Before starting work on stories sized at 8 or 13 points, we plan to split each into smaller deliverables:

- **US07 (8 SP):** separate basic proposal submission on an open segment from mandatory-field validation, closed-participation checks, and pending visibility rules.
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
| `T1`    |                     |       |            |                                                      |                   |
| `T2`    |                     |       |            |                                                      |                   |
| `T3`    |                     |       |            |                                                      |                   |

### US04: Publish itinerary keeping stop order (3 SP)

| Task ID | Human Baseline Task | Owner | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases) | Final Agreed Task |
| :------ | :------------------ | :---- | :--------- | :--------------------------------------------------- | :---------------- |
| `T1`    |                     |       |            |                                                      |                   |
| `T2`    |                     |       |            |                                                      |                   |
| `T3`    |                     |       |            |                                                      |                   |

### US05: Browse published thematic itineraries (2 SP)

| Task ID | Human Baseline Task | Owner | Est. Hours | LLM Review Findings (Missed Activities / Edge Cases) | Final Agreed Task |
| :------ | :------------------ | :---- | :--------- | :--------------------------------------------------- | :---------------- |
| `T1`    |                     |       |            |                                                      |                   |
| `T2`    |                     |       |            |                                                      |                   |
| `T3`    |                     |       |            |                                                      |                   |
