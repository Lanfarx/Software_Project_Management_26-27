# Sprint 2: Verification report (US06-US08)

Required fields from `user_stories.pdf` (Section 3):
> For each story, report ID, version/release, environment and test date, evidence (screenshots, reports or links to tests), the outcome of each AC (Pass/Fail), residual defects and final decision (Accepted/Not accepted). If an AC fails, the story must not be marked Done Done.

Our rule: if any Acceptance Condition fails or stays `Pending`, or if a blocking defect is still open, we do not set Final Decision to `Accepted` and we do not mark the story Done Done.

## Sprint 2 summary

| Story ID | Spreadsheet ID | Story Points | Version / Release | ACs Passed | Residual Defects | Final Decision |
| :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| [US06](#us06) | `US-06` | `To be estimated` | `v0.2.0-sprint2` | 4 / 6 locally | AC02 and AC03 depend on US07 verification | `Not accepted` |
| [US07](#us07) | `US-07` | `To be estimated` | `v0.2.0-sprint2` (`PR #TBD`) | 0 / 10 | Pending | `Pending` |
| [US08](#us08) | `US-08` | `To be estimated` | `v0.2.0-sprint2` (`PR #TBD`) | 0 / 6 | Pending | `Pending` |

---

## US06

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US06` (Spreadsheet: `US-06`) |
| GitHub Issue | [#26](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/26) |
| Version / Release | Target `v0.2.0-sprint2`, branch `feat/us06-open-operator-participation` |
| Environment | Windows, .NET SDK 10.0.404, PostgreSQL 16.16 via Docker Compose |
| Test date | 2026-12-16 |
| Unit tests | [ParticipationStatusTests.cs](../../tests/Tests.Unit/Itineraries/ParticipationStatusTests.cs) |
| Integration tests | [Us06ParticipationStatusTests.cs](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs) |
| Local TRX | `TestResults/US06/final/tomma_TOMMASO_2026-12-16_15_21_28_net10.0.trx` (69 unit), `TestResults/US06/final/tomma_TOMMASO_2026-12-16_15_21_30_net10.0.trx` (89 integration) |
| CI run and `.trx` artifact | Pending |
| Postman collection | [US06 operator participation](postman/us06-operator-participation.postman_collection.json). Newman 6.2.3 passed all 27 assertions across 13 requests. Local JUnit evidence in `TestResults/US06/postman.xml`. |

### API contract

`PUT /api/editor/itineraries/{id}/participation` accepts a JSON body with `participationStatus` set to `Open` or `Closed`. The responsible editor supplies the existing editor headers. The API returns `200 OK` with the itinerary. Repeating the current state returns `200 OK` without creating another audit entry or changing the update timestamp. Each transition saves the previous and new participation states, editor ID and UTC timestamp with the itinerary update in a single transaction.

The endpoint returns `400` for invalid input, `401` for missing or invalid caller headers, `403` for an editor-role or ownership violation, `404` for an unknown itinerary, and `409` for a non-published itinerary or a concurrent change.

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | The editor can set participation to Open for an itinerary in Published status. | [US06_AC01_OwnerOpensPublishedItinerary_PersistsOpenState](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L25), [US06_AC01_DraftCannotOpenParticipation_LeavesItineraryUnchanged](../../tests/Tests.Unit/Itineraries/ParticipationStatusTests.cs#L15) | `Pass` locally |
| **AC02** | When participation is Open, operators can submit proposals referring to the itinerary’s segments. | Verify successful submission to a valid segment in the combined flow with [US07 #27](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/27), as specified in the sprint task breakdown. | `Pending` |
| **AC03** | When participation is Closed, the system rejects new proposals with an explanatory message. | Verify the explanatory error and absence of persisted proposals in the combined flow with [US07 #27](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/27). | `Pending` |
| **AC04** | The itinerary’s Published status does not change when participation is opened or closed. | [US06_AC04_OpenAndClose_KeepsItineraryPublishedAndPublic](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L73) | `Pass` locally |
| **AC05** | Only an authorized editor can change the participation status. | [US06_AC05_UnauthorizedCaller_CannotOpenOrClose](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L101) | `Pass` locally |
| **AC06** | The system records the editor, date and time of every participation status change. | [US06_AC06_ActualTransitions_RecordEditorPreviousAndNewStateAndUtcTime](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L121), [US06_AC06_ConcurrentChanges_StaleWriteLeavesNoAuditEntry](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L146) | `Pass` locally |

### Local verification

```powershell
docker compose up -d --wait postgres
dotnet 'C:/Program Files/dotnet/sdk/10.0.404/dotnet.dll' restore TouristItineraries.sln
dotnet 'C:/Program Files/dotnet/sdk/10.0.404/dotnet.dll' build TouristItineraries.sln --no-restore --configuration Release
dotnet 'C:/Program Files/dotnet/sdk/10.0.404/dotnet.dll' test TouristItineraries.sln --no-build --configuration Release --logger trx --results-directory TestResults/US06/final
npx --yes --package newman@6.2.3 newman run docs/sprint2/postman/us06-operator-participation.postman_collection.json --env-var baseUrl=http://127.0.0.1:5186 --reporters cli,junit --reporter-junit-export TestResults/US06/postman.xml
```

The final Release build had zero warnings and zero errors. All 158 tests passed using a separate PostgreSQL test database. EF Core reported no pending model changes.

On a second database, the US06 migration preserved an itinerary with two stops seeded under the Sprint 1 schema. After applying the migration, the API opened participation while preserving the original publication timestamp. A database query confirmed the editor and `Closed` to `Open` transition. The generated migration SQL is available locally at `TestResults/US06/migration.sql`.

### Residual defects

- No blocking defects found in the local editor or audit flows. The combined operator flow awaits US07.

### Final decision

`Not accepted`. Verification of AC02 and AC03 with US07 is pending, along with CI and its TRX artifact, teammate review, merge, integrated verification, issue evidence and actual hours.

---

## US07

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US07` (Spreadsheet: `US-07`) |
| GitHub Issue | [#27](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/27) |
| Version / Release | `v0.2.0-sprint2` / PR `#TBD` / Commit `TBD` |
| Environment | `.NET 10.0 SDK`, `PostgreSQL 16`, `GitHub Actions` |
| Test date | `TBD` |
| Unit tests | `TBD` (`tests/Tests.Unit/...`) |
| Integration tests | `TBD` (`tests/Tests.Integration/...`) |
| CI run and `.trx` artifact | `TBD` |
| Postman collection | `TBD` (`docs/sprint2/postman/...`) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | An authenticated operator can select an itinerary with Open participation and one of its existing segments. | `TBD` | `Pending` |
| **AC02** | The proposal contains at least a title, description, geographic location with valid coordinates, associated segment and an indication of whether the experience is Free or Paid. | `TBD` | `Pending` |
| **AC03** | For a Free experience, the stored and returned cost is zero; for a Paid experience, a numeric price greater than zero, expressed in euros per person, is mandatory. | `TBD` | `Pending` |
| **AC04** | The system rejects negative, non-numeric or missing amounts for a Paid experience. | `TBD` | `Pending` |
| **AC05** | The operator can optionally specify one or more days of the week with their time slots (the start must precede the end and time slots on the same day must not overlap) and an indicative duration in minutes, as an integer greater than zero. | `TBD` | `Pending` |
| **AC06** | When valid data is submitted, the system saves the proposal in Pending approval status and associates it with the operator. | `TBD` | `Pending` |
| **AC07** | If mandatory fields are missing or data is invalid, the system does not record the proposal and indicates which data must be corrected. | `TBD` | `Pending` |
| **AC08** | Experiences cannot be proposed for itineraries with Closed participation. | `TBD` | `Pending` |
| **AC09** | An unapproved proposal cannot be selected by the tourist; for Approved proposals, price, days, time slots and duration are returned by the tourist consultation services before selection. | `TBD` | `Pending` |
| **AC10** | Changing the price of an already approved proposal returns it to Pending approval status, as specified by US16. | `TBD` | `Pending` |

### Residual defects
- None recorded yet.

### Final decision
- Final decision: `Pending` (allowed final values: `Accepted` or `Not accepted`)

---

## US08

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US08` (Spreadsheet: `US-08`) |
| GitHub Issue | [#28](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/28) |
| Version / Release | `v0.2.0-sprint2` / PR `#TBD` / Commit `TBD` |
| Environment | `.NET 10.0 SDK`, `PostgreSQL 16`, `GitHub Actions` |
| Test date | `TBD` |
| Unit tests | `TBD` (`tests/Tests.Unit/...`) |
| Integration tests | `TBD` (`tests/Tests.Integration/...`) |
| CI run and `.trx` artifact | `TBD` |
| Postman collection | `TBD` (`docs/sprint2/postman/...`) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | The owning operator can copy one of their proposals, in any status, to an existing segment of an itinerary with Open participation, including an itinerary different from the original one. | `TBD` | `Pending` |
| **AC02** | The copy includes all the original data (title, description, location, free status or price, days, time slots and duration, where present); the operator can modify them before submission and the US07 validation rules apply. | `TBD` | `Pending` |
| **AC03** | When valid data is submitted, the system saves the copy as a new proposal in Pending approval status, associated with the operator and the chosen segment; the original proposal’s data and status remain unchanged. | `TBD` | `Pending` |
| **AC04** | Copying to the same segment as the source proposal is rejected with an explanatory message. | `TBD` | `Pending` |
| **AC05** | Copying a proposal owned by another operator, to a nonexistent segment or to an itinerary with Closed participation is rejected with an explanatory message and creates no proposal. | `TBD` | `Pending` |
| **AC06** | The system preserves the link between the copy and the original, with date and time; subsequent modification or withdrawal of either proposal (US16) does not change the other. | `TBD` | `Pending` |

### Residual defects
- None recorded yet.

### Final decision
- Final decision: `Pending` (allowed final values: `Accepted` or `Not accepted`)
