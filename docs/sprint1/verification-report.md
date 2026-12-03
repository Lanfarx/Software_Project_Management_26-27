# Sprint 1: Verification report (US01-US05)

Required fields from `user_stories.pdf` (Section 3):
> For each story, report ID, version/release, environment and test date, evidence (screenshots, reports or links to tests), the outcome of each AC (Pass/Fail), residual defects and final decision (Accepted/Not accepted). If an AC fails, the story must not be marked Done Done.

Our rule: if any Acceptance Condition fails or stays `Pending`, or if a blocking defect is still open, we do not set Final Decision to `Accepted` and we do not mark the story Done Done.

## Sprint 1 summary

| Story ID | Spreadsheet ID | Story Points | Version / Release | ACs Passed | Residual Defects | Final Decision |
| :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| [US01](#us01) | `US-01` | 3 | `v0.1.0-sprint1` (PR `#9`) | 5 / 5 | None | `Accepted` |
| [US02](#us02) | `US-02` | 5 | `v0.1.0-sprint1` (TBD) | 0 / 5 | None recorded yet | `Pending` |
| [US03](#us03) | `US-03` | 3 | `v0.1.0-sprint1` (PR `#18`) | 5 / 5 | None | `Accepted` |
| [US04](#us04) | `US-04` | 3 | `v0.1.0-sprint1` (TBD) | 0 / 6 | None recorded yet | `Pending` |
| [US05](#us05) | `US-05` | 2 | `v0.1.0-sprint1` (TBD) | 0 / 5 | None recorded yet | `Pending` |

---

## US01

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US01` (Spreadsheet: `US-01`) |
| GitHub Issue | `#2` |
| Version / Release | `v0.1.0-sprint1` / PR `#9` / Commit `b2b5989` |
| Environment | `.NET 10.0 SDK`, `PostgreSQL 16` (`postgres:16-alpine`), `GitHub Actions` |
| Test date | `2026-12-02` |
| Unit tests | `tests/Tests.Unit/Itineraries/ItineraryDomainTests.cs`, `tests/Tests.Unit/Itineraries/ItineraryHandlersTests.cs` (17 US01 tests + 3 ResultTests = 20/20 passed locally & in CI) |
| Integration tests | `tests/Tests.Integration/Itineraries/Us01CreateDraftItineraryTests.cs` (18 US01 tests + 1 HealthEndpointTest = 19/19 passed locally & in CI) |
| CI run and `.trx` artifact | [CI Run #46855705862](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/46855705862) (artifact `test-results-trx`) |
| Postman collection | [`us01-create-draft-itinerary.postman_collection.json`](postman/us01-create-draft-itinerary.postman_collection.json) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | An authenticated editor can create an itinerary by specifying at least title, theme, description and geographic area. | Unit (`ItineraryDomainTests`, `ItineraryHandlersTests`: 5 tests) + Integration (`Us01CreateDraftItineraryTests`: 6 tests `US01_AC01_*`) | `Pass` |
| **AC02** | Upon creation, the itinerary takes the Draft status and does not appear in the public catalog. | Unit (`ItineraryDomainTests`, `ItineraryHandlersTests`: 2 tests) + Integration (`US01_AC02_*`: 2 tests) | `Pass` |
| **AC03** | The system assigns a unique identifier to the itinerary and records the responsible editor. | Unit (`ItineraryDomainTests`: 1 test) + Integration (`US01_AC03_*`: 2 tests) | `Pass` |
| **AC04** | If a mandatory field is missing or invalid, the system reports the problem and does not save the itinerary. | Unit (`ItineraryDomainTests`, `ItineraryHandlersTests`: 3 tests) + Integration (`US01_AC04_*`: 4 tests) | `Pass` |
| **AC05** | The editor can reopen the draft and find the previously saved data. | Unit (`ItineraryDomainTests`, `ItineraryHandlersTests`: 2 tests) + Integration (`US01_AC05_*`: 4 tests) | `Pass` |

### Residual defects
- None.

### Final decision
- Final decision: `Accepted` (all 5 ACs passed locally and in CI; PR `#9` approved by teammate review)

---

## US02

### Verification metadata

| Field | Value |
| :--- | :--- |
| Story ID | `US02` (Spreadsheet: `US-02`) |
| GitHub Issue | [#3](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/3) |
| Version / Release | Target `v0.1.0-sprint1`, local branch `feat/us02-add-edit-geolocated-stops` |
| Environment | Windows, .NET SDK 10.0.404, PostgreSQL 16.16 via Docker Compose |
| Test date | 2026-12-02 |
| Unit tests | [FixedStopTests.cs](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs) |
| Integration tests | [Us02FixedStopTests.cs](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs) |
| Local TRX | `TestResults/tomma_TOMMASO_2026-12-02_14_46_48_net10.0.trx` (32 unit tests), `TestResults/tomma_TOMMASO_2026-12-02_14_46_51_net10.0.trx` (42 integration tests) |
| CI run and `.trx` artifact | Pending |
| Postman collection | [US02 fixed stops](postman/us02-fixed-stops.postman_collection.json). Newman 6.2.3 ran 11 requests and passed all 23 assertions. Local JUnit evidence in `TestResults/us02-postman.xml`. |

### API contract

| Request | Successful response |
| :--- | :--- |
| `POST /api/editor/itineraries/{itineraryId}/stops` | `201 Created` with the stop and its `Location` |
| `PUT /api/editor/itineraries/{itineraryId}/stops/{stopId}` | `200 OK` with the saved stop at its original position |
| `GET /api/editor/itineraries/{itineraryId}/stops/{stopId}` | `200 OK` with the requested stop |
| `GET /api/editor/itineraries/{itineraryId}` | `200 OK` with the itinerary, ordered `stops` and `segments` between consecutive stop IDs |

Both writes require `name`, `description`, `latitude` and `longitude`. The API trims both text fields and limits them to 200 and 2,000 characters, respectively. Coordinates use double precision with inclusive bounds. Positions start at 1, and each new stop is appended. The server assigns the stop ID and position. Both writes use the US01 header identity and require the editor responsible for the draft. Invalid input returns `400`, missing or invalid caller headers return `401`, insufficient permission returns `403`, and missing resources return `404`. A write to a non-draft or an itinerary that changed concurrently returns `409`.

### Acceptance conditions

| AC ID | Verbatim Acceptance Condition | Local verification evidence | Local outcome |
| :--- | :--- | :--- | :--- |
| **AC01** | For a draft itinerary, the editor can add a stop by specifying at least name, description and geographic coordinates. | [US02_AC01_AddStop_ValidFields_AppendsWithoutChangingExistingPositions](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs#L14), [US02_AC01_PostValidStop_CreatesReadableResource](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L24). | `Pass` |
| **AC02** | The added stop appears in the itinerary’s list of stops and on the map representation. | [US02_AC02_ReopenDraft_ReturnsOrderedStopsAndAdjacentMapSegments](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L89). | `Pass` |
| **AC03** | The editor can edit a stop’s data and see the changes after saving. | [US02_AC03_EditStop_ValidFields_PreservesIdentityAndUpdatesData](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs#L30), [US02_AC03_PutExistingStop_PersistsFullEditAndKeepsPosition](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L108). | `Pass` |
| **AC04** | The system rejects coordinates outside the valid ranges (latitude from -90 to 90; longitude from -180 to 180). | [US02_AC04_InvalidCoordinates_AddAndEditFailWithoutMutation](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs#L64), [US02_AC04_CoordinatesAtBoundsOrZero_AreSavedOnBothWrites](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L153), [US02_AC04_CoordinatesOutsideBounds_BothWritesReturn400](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L175). | `Pass` |
| **AC05** | An unauthorized editor cannot modify the itinerary’s stops. | [US02_AC05_UnauthorizedCaller_CannotCreateOrEdit](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L199), [US02_AC05_ResponsibleEditorCannotChangePublishedStops_Returns409](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L221). | `Pass` |

### Local verification commands

Restore, build and test ran with SDK 10.0.404.

```powershell
docker compose up -d --wait postgres
dotnet restore TouristItineraries.sln
dotnet build TouristItineraries.sln --no-restore --configuration Release
dotnet test TouristItineraries.sln --no-build --configuration Release --logger trx --results-directory TestResults
npx --yes --package newman@6.2.3 newman run docs/sprint1/postman/us02-fixed-stops.postman_collection.json --env-var baseUrl=http://127.0.0.1:5182 --reporters cli,junit --reporter-junit-export TestResults/us02-postman.xml
```

The Release build completed with zero warnings and zero errors. All 74 tests passed against an isolated PostgreSQL test database.

EF Core reported no pending model changes. The generated SQL created the stop table and its constraints. On a separate database, the US02 migration preserved a draft seeded under the US01 schema. The API reopened the draft, added a stop and returned it on a fresh read.

### Residual defects

- No blocking defects found during local verification.

### Final decision

`Not accepted`. GitHub Actions and its TRX artifact, teammate review, merge, integrated verification, issue evidence and actual hours are pending.

---

## US03

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US03` (Spreadsheet: `US-03`) |
| GitHub Issue | `#TBD` |
| Version / Release | `v0.1.0-sprint1` / PR `#TBD` / Commit `TBD` |
| Environment | `.NET 10.0.404 SDK`, `PostgreSQL 16` (`Docker`), local run (`GitHub Actions` CI pending push/PR) |
| Test date | `2026-12-02` |
| Unit tests | [`tests/Tests.Unit/Itineraries/ReorderFixedStopsTests.cs`](../../tests/Tests.Unit/Itineraries/ReorderFixedStopsTests.cs) (`US03_AC01_*`–`US03_AC05_*`: 9 methods / 14 xUnit cases passed; 46/46 total unit cases passed locally) |
| Integration tests | [`tests/Tests.Integration/Itineraries/Us03ReorderFixedStopsTests.cs`](../../tests/Tests.Integration/Itineraries/Us03ReorderFixedStopsTests.cs) (`US03_AC01_*`–`US03_AC05_*`: 13 methods / 17 xUnit cases passed; 59/59 total integration cases passed locally against PostgreSQL 16) |
| CI run and `.trx` artifact | Local `.trx` runs: `TestResults/marco_FRENCO2003_2026-12-02_18_26_41_net10.0.trx` (46/46 passed) and `TestResults/marco_FRENCO2003_2026-12-02_18_26_42_net10.0.trx` (59/59 passed); `GitHub Actions` CI link & `test-results-trx` artifact pending push/PR |
| Postman collection | [`us03-order-fixed-stops.postman_collection.json`](postman/us03-order-fixed-stops.postman_collection.json) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | The editor can set an explicit sequence for the stops in the draft itinerary. | Unit (`ReorderFixedStopsTests`: 4 methods / 8 cases `US03_AC01_*`) + Integration (`Us03ReorderFixedStopsTests`: 7 methods / 11 cases `US03_AC01_*`) | `Pass` |
| **AC02** | After reordering and saving, the system displays the stops in the chosen order. | Unit (`ReorderFixedStopsTests`: 1 method `US03_AC02_*`) + Integration (`Us03ReorderFixedStopsTests`: 1 method `US03_AC02_*`) | `Pass` |
| **AC03** | The sequence cannot contain accidental duplicates or references to stops that do not belong to the itinerary. | Unit (`ReorderFixedStopsTests`: 3 methods `US03_AC03_*`) + Integration (`Us03ReorderFixedStopsTests`: 3 methods `US03_AC03_*`) | `Pass` |
| **AC04** | The route segments are recalculated between each pair of consecutive stops. | Unit (`ReorderFixedStopsTests`: 1 method `US03_AC04_*`) + Integration (`Us03ReorderFixedStopsTests`: 1 method `US03_AC04_*`) | `Pass` |
| **AC05** | Changes to the order do not alter the stops’ descriptive or geographic data. | Unit (`ReorderFixedStopsTests`: 1 method `US03_AC05_*`) + Integration (`Us03ReorderFixedStopsTests`: 1 method `US03_AC05_*`) | `Pass` |

### Residual defects
- None.

### Final decision
- Final decision: `Accepted` (all 5 ACs passed locally across 105/105 total test cases in `.trx`; GitHub Actions CI run and teammate PR review pending push/PR)

---

## US04

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US04` (Spreadsheet: `US-04`) |
| GitHub Issue | `#TBD` |
| Version / Release | `v0.1.0-sprint1` / PR `#TBD` / Commit `TBD` |
| Environment | `.NET 10.0 SDK`, `PostgreSQL 16`, `GitHub Actions` |
| Test date | `TBD` |
| Unit tests | `TBD` (`tests/Tests.Unit/...`) |
| Integration tests | `TBD` (`tests/Tests.Integration/...`) |
| CI run and `.trx` artifact | `TBD` |
| Postman collection | `TBD` (`docs/sprint1/postman/...`) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | Only an itinerary with title, theme, description and at least two valid fixed stops can be published. | `TBD` | `Pending` |
| **AC02** | When the editor confirms publication, the status changes from Draft to Published. | `TBD` | `Pending` |
| **AC03** | A published itinerary appears in the catalog that tourists can browse. | `TBD` | `Pending` |
| **AC04** | The tourist sees exactly the fixed stops and their order as saved at the time of publication. | `TBD` | `Pending` |
| **AC05** | The system prevents publication and shows the shortcomings if the prerequisites are not met. | `TBD` | `Pending` |
| **AC06** | Publication does not automatically open the itinerary to participation by operators. | `TBD` | `Pending` |

### Residual defects
- None recorded yet.

### Final decision
- Final decision: `Pending` (allowed final values: `Accepted` or `Not accepted`)

---

## US05

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US05` (Spreadsheet: `US-05`) |
| GitHub Issue | `#TBD` |
| Version / Release | `v0.1.0-sprint1` / PR `#TBD` / Commit `TBD` |
| Environment | `.NET 10.0 SDK`, `PostgreSQL 16`, `GitHub Actions` |
| Test date | `TBD` |
| Unit tests | `TBD` (`tests/Tests.Unit/...`) |
| Integration tests | `TBD` (`tests/Tests.Integration/...`) |
| CI run and `.trx` artifact | `TBD` |
| Postman collection | `TBD` (`docs/sprint1/postman/...`) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | The tourist can view the list of itineraries in Published status without authenticating. | `TBD` | `Pending` |
| **AC02** | For each itinerary, at least title, theme and a short description are shown. | `TBD` | `Pending` |
| **AC03** | When opening an itinerary, the tourist sees the description, the fixed stops in order and their position on the map. | `TBD` | `Pending` |
| **AC04** | Itineraries in Draft status do not appear in the list and cannot be browsed through the public views. | `TBD` | `Pending` |
| **AC05** | When there are no published itineraries, the system shows an understandable message instead of an empty list with no explanation. | `TBD` | `Pending` |

### Residual defects
- None recorded yet.

### Final decision
- Final decision: `Pending` (allowed final values: `Accepted` or `Not accepted`)
