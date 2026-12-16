# Sprint 1: Verification report (US01-US05)

Required fields from `user_stories.pdf` (Section 3):
> For each story, report ID, version/release, environment and test date, evidence (screenshots, reports or links to tests), the outcome of each AC (Pass/Fail), residual defects and final decision (Accepted/Not accepted). If an AC fails, the story must not be marked Done Done.

Our rule: if any Acceptance Condition fails or stays `Pending`, or if a blocking defect is still open, we do not set Final Decision to `Accepted` and we do not mark the story Done Done.

## Sprint 1 summary

| Story ID | Spreadsheet ID | Story Points | Version / Release | ACs Passed | Residual Defects | Final Decision |
| :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| [US01](#us01) | `US-01` | 3 | `v0.1.0-sprint1` (PR `#9`) | 5 / 5 | None | `Accepted` |
| [US02](#us02) | `US-02` | 5 | `v0.1.0-sprint1` (PR `#15`) | 5 / 5 | None | `Accepted` |
| [US03](#us03) | `US-03` | 3 | `v0.1.0-sprint1` (PR `#18`) | 5 / 5 | None | `Accepted` |
| [US04](#us04) | `US-04` | 3 | `v0.1.0-sprint1` (PR `#22`) | 6 / 6 | None | `Accepted` |
| [US05](#us05) | `US-05` | 2 | `v0.1.0-sprint1` (PR `#24`) | 5 / 5 | None | `Accepted` |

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
| Version / Release | `v0.1.0-sprint1` / PR `#15` / Commit `848c900` |
| Environment | Windows, `.NET 10.0.404 SDK`, `PostgreSQL 16.16` (Docker Compose), `GitHub Actions` |
| Test date | `2026-12-02` |
| Unit tests | [`tests/Tests.Unit/Itineraries/FixedStopTests.cs`](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs) (32/32 total unit cases passed) |
| Integration tests | [`tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs) (42/42 total integration cases passed against PostgreSQL 16; Release build 0 warnings/errors; US02 migration verified on existing US01 drafts) |
| CI run and `.trx` artifact | [CI Run #46989315630](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/46989315630) (artifact `test-results-trx`) |
| Postman collection | [`us02-fixed-stops.postman_collection.json`](postman/us02-fixed-stops.postman_collection.json) (Newman 6.2.3: 11/11 requests and 23/23 assertions passed) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | For a draft itinerary, the editor can add a stop by specifying at least name, description and geographic coordinates. | Unit ([`US02_AC01_AddStop_ValidFields_AppendsWithoutChangingExistingPositions`](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs#L14)) + Integration ([`US02_AC01_PostValidStop_CreatesReadableResource`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L24)) | `Pass` |
| **AC02** | The added stop appears in the itinerary’s list of stops and on the map representation. | Integration ([`US02_AC02_ReopenDraft_ReturnsOrderedStopsAndAdjacentMapSegments`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L89)) | `Pass` |
| **AC03** | The editor can edit a stop’s data and see the changes after saving. | Unit ([`US02_AC03_EditStop_ValidFields_PreservesIdentityAndUpdatesData`](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs#L30)) + Integration ([`US02_AC03_PutExistingStop_PersistsFullEditAndKeepsPosition`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L108)) | `Pass` |
| **AC04** | The system rejects coordinates outside the valid ranges (latitude from -90 to 90; longitude from -180 to 180). | Unit ([`US02_AC04_InvalidCoordinates_AddAndEditFailWithoutMutation`](../../tests/Tests.Unit/Itineraries/FixedStopTests.cs#L64)) + Integration ([`US02_AC04_CoordinatesAtBoundsOrZero_AreSavedOnBothWrites`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L153), [`US02_AC04_CoordinatesOutsideBounds_BothWritesReturn400`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L175)) | `Pass` |
| **AC05** | An unauthorized editor cannot modify the itinerary’s stops. | Integration ([`US02_AC05_UnauthorizedCaller_CannotCreateOrEdit`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L199), [`US02_AC05_ResponsibleEditorCannotChangePublishedStops_Returns409`](../../tests/Tests.Integration/Itineraries/Us02FixedStopTests.cs#L221)) | `Pass` |

### Residual defects
- None.

### Final decision
- Final decision: `Accepted` (all 5 ACs passed across 74/74 automated tests and 11/11 Newman requests; PR `#15` reviewed and merged)

---

## US03

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US03` (Spreadsheet: `US-03`) |
| GitHub Issue | [#4](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/4) |
| Version / Release | `v0.1.0-sprint1` / PR `#18` / Commit `fca986b` |
| Environment | `.NET 10.0.404 SDK`, `PostgreSQL 16` (`Docker`), `GitHub Actions` |
| Test date | `2026-12-02` |
| Unit tests | [`tests/Tests.Unit/Itineraries/ReorderFixedStopsTests.cs`](../../tests/Tests.Unit/Itineraries/ReorderFixedStopsTests.cs) (`US03_AC01_*`–`US03_AC05_*`: 9 methods / 14 xUnit cases passed; 46/46 total unit cases passed locally & in CI) |
| Integration tests | [`tests/Tests.Integration/Itineraries/Us03ReorderFixedStopsTests.cs`](../../tests/Tests.Integration/Itineraries/Us03ReorderFixedStopsTests.cs) (`US03_AC01_*`–`US03_AC05_*`: 13 methods / 17 xUnit cases passed; 59/59 total integration cases passed locally & in CI against PostgreSQL 16) |
| CI run and `.trx` artifact | [CI Run #47062122320](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/47062122320) (artifact `test-results-trx`) |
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
- Final decision: `Accepted` (all 5 ACs passed locally and in CI across 105/105 total test cases; PR `#18` reviewed and merged)

---

## US04

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US04` (Spreadsheet: `US-04`) |
| GitHub Issue | [#5](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/5) |
| Version / Release | `v0.1.0-sprint1` / PR `#22` / Commit `159a459` |
| Environment | Windows, `.NET 10` (`net10.0`, SDK `11.0.100`), `PostgreSQL 16` (`postgres:16-alpine`), `GitHub Actions` |
| Test date | `2026-12-03` |
| Unit tests | [`tests/Tests.Unit/Itineraries/PublishItineraryTests.cs`](../../tests/Tests.Unit/Itineraries/PublishItineraryTests.cs) (`US04_AC01_*`–`US04_AC06_*`: 9 methods / 14 xUnit cases passed; 60/60 total unit cases passed locally & in CI) |
| Integration tests | [`tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs`](../../tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs) (`US04_AC01_*`–`US04_AC06_*`: 7 methods / 11 xUnit cases passed; 70/70 total integration cases passed locally & in CI against PostgreSQL 16; Release build 0 warnings/errors; migration `20261203091819_AddPublishedAtUtcToItineraries` verified on existing `Draft` rows) |
| CI run and `.trx` artifact | [CI Run #47093163453](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/47093163453) (artifact `test-results-trx`) |
| Postman collection | [`us04-publish-itinerary.postman_collection.json`](postman/us04-publish-itinerary.postman_collection.json) (Newman 6.2.3: 17/17 requests and 22/22 assertions passed) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | Only an itinerary with title, theme, description and at least two valid fixed stops can be published. | Unit ([`PublishItineraryTests.cs`](../../tests/Tests.Unit/Itineraries/PublishItineraryTests.cs): 3 methods / 4 cases `US04_AC01_*`) + Integration ([`Us04PublishItineraryTests.cs`](../../tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs): `US04_AC01_PostPublish_WithTwoValidStops_Returns200AndPersistsPublished`) | `Pass` |
| **AC02** | When the editor confirms publication, the status changes from Draft to Published. | Unit ([`PublishItineraryTests.cs`](../../tests/Tests.Unit/Itineraries/PublishItineraryTests.cs): 3 methods / 7 cases `US04_AC02_*`) + Integration ([`Us04PublishItineraryTests.cs`](../../tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs): 2 methods / 6 cases `US04_AC02_*` covering transition, re-publish `409`, concurrent publish `409`, and `401`/`403`/`404`) | `Pass` |
| **AC03** | A published itinerary appears in the catalog that tourists can browse. | Unit ([`PublishItineraryTests.cs`](../../tests/Tests.Unit/Itineraries/PublishItineraryTests.cs): `US04_AC03_GetPublishedHandler_ReturnsPublishedDetailAndHidesDraftsOrMissingIds`) + Integration ([`Us04PublishItineraryTests.cs`](../../tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs): `US04_AC03_GetPublicCatalogAndDetail_ShowsPublishedAndHidesDraftsWith404`) | `Pass` |
| **AC04** | The tourist sees exactly the fixed stops and their order as saved at the time of publication. | Integration ([`Us04PublishItineraryTests.cs`](../../tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs): `US04_AC04_GetPublicDetail_ReturnsReorderedStopsInSavedOrderAndBlocksPostPublishEdits`) + Postman requests `08`, `16`, `17` | `Pass` |
| **AC05** | The system prevents publication and shows the shortcomings if the prerequisites are not met. | Unit ([`PublishItineraryTests.cs`](../../tests/Tests.Unit/Itineraries/PublishItineraryTests.cs): `US04_AC05_PublishHandler_WithMultipleMissingPrerequisites_AggregatesAllShortcomingsWithoutSaving`) + Integration ([`Us04PublishItineraryTests.cs`](../../tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs): `US04_AC05_PostPublish_UnmetPrerequisites_Returns400WithAllShortcomingsAndLeavesDraftUnchanged`) | `Pass` |
| **AC06** | Publication does not automatically open the itinerary to participation by operators. | Unit ([`PublishItineraryTests.cs`](../../tests/Tests.Unit/Itineraries/PublishItineraryTests.cs): `US04_AC06_Publish_KeepsParticipationStatusClosed`) + Integration ([`Us04PublishItineraryTests.cs`](../../tests/Tests.Integration/Itineraries/Us04PublishItineraryTests.cs): `US04_AC06_PostPublish_LeavesParticipationStatusClosedInDatabase`) | `Pass` |

### Residual defects
- None found during local verification.

### Final decision
- Final decision: `Accepted` (all 6 ACs passed locally and in CI across 130/130 automated tests and 17/17 Newman requests; PR `#22` reviewed and merged)

---

## US05

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US05` (Spreadsheet: `US-05`) |
| GitHub Issue | [#6](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/6) |
| Version / Release | `v0.1.0-sprint1` / PR `#24` (Commit `087388f`), PR `#25` (Commit `2156a81`) |
| Environment | `.NET 10.0 SDK`, `PostgreSQL 16` (`Docker`), `GitHub Actions` (PO/Reviewer check: macOS, `.NET 10`, PostgreSQL 16, Newman `6.2.1` on `2026-12-07`) |
| Test date | `2026-12-03` (independent verification: `2026-12-07`) |
| Unit tests | [`tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs`](../../tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs) (`US05_AC01_*`–`US05_AC05_*`: 6 tests passed; 66/66 total unit tests passed locally, in CI, and in PO verification) |
| Integration tests | [`tests/Tests.Integration/Itineraries/Us05BrowsePublishedItinerariesTests.cs`](../../tests/Tests.Integration/Itineraries/Us05BrowsePublishedItinerariesTests.cs) (`US05_AC01_*`–`US05_AC05_*`: 5 tests passed; 75/75 total integration tests passed locally, in CI, and in PO verification against PostgreSQL 16) |
| CI run and `.trx` artifact | [CI Run #47175272137](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/47175272137) / [CI Run #47177639973](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/47177639973) (artifact `test-results-trx`) |
| Postman collection | [`us05-browse-published-itineraries.postman_collection.json`](postman/us05-browse-published-itineraries.postman_collection.json) (Newman 6.2.1: 12/12 requests and 18/18 assertions passed) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | The tourist can view the list of itineraries in Published status without authenticating. | Unit ([`US05_AC01_PublicHandlers_RequireNoAuthenticationContextAndReturnPublishedData`](../../tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs#L16)) + Integration ([`US05_AC01_PublicEndpoints_WithoutAuthenticationHeadersOrWithTouristRole_Return200`](../../tests/Tests.Integration/Itineraries/Us05BrowsePublishedItinerariesTests.cs#L20)) + Postman requests `09`, `10` | `Pass` |
| **AC02** | For each itinerary, at least title, theme and a short description are shown. | Unit ([`US05_AC02_ListPublishedHandler_ReturnsOrderedSummariesWithShortDescriptionAndOmitsDrafts`](../../tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs#L41), [`US05_AC02_ListPublishedHandler_TieBreaksEqualTimestampsDeterministicallyById`](../../tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs#L69)) + Integration ([`US05_AC02_GetPublicCatalog_MixedDraftAndPublished_ReturnsOnlyPublishedSummariesInDeterministicOrder`](../../tests/Tests.Integration/Itineraries/Us05BrowsePublishedItinerariesTests.cs#L44)) + Postman request `09` | `Pass` |
| **AC03** | When opening an itinerary, the tourist sees the description, the fixed stops in order and their position on the map. | Unit ([`US05_AC03_GetPublishedHandler_ReturnsFullDescriptionOrderedStopsAndMapSegments`](../../tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs#L88)) + Integration ([`US05_AC03_GetPublicDetail_ReturnsFullDescriptionOrderedStopsCoordinatesAndMapSegments`](../../tests/Tests.Integration/Itineraries/Us05BrowsePublishedItinerariesTests.cs#L98)) + Postman request `10` | `Pass` |
| **AC04** | Itineraries in Draft status do not appear in the list and cannot be browsed through the public views. | Unit ([`US05_AC04_PublicHandlers_ExcludeDraftsAndReturnNotFoundForDraftOrUnknownId`](../../tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs#L134)) + Integration ([`US05_AC04_GetPublicViews_ExcludeDraftItinerariesAndReturn404OnDraftUnknownOrMalformedId`](../../tests/Tests.Integration/Itineraries/Us05BrowsePublishedItinerariesTests.cs#L152)) + Postman requests `09`, `11`, `12` | `Pass` |
| **AC05** | When there are no published itineraries, the system shows an understandable message instead of an empty list with no explanation. | Unit ([`US05_AC05_ListPublishedHandler_WhenEmptyOrOnlyDrafts_ReturnsEmptyListWithUnderstandableMessage`](../../tests/Tests.Unit/Itineraries/BrowsePublishedItinerariesTests.cs#L161)) + Integration ([`US05_AC05_GetPublicCatalog_WhenEmptyOrOnlyDraftsExist_Returns200WithEmptyItemsAndExplanation`](../../tests/Tests.Integration/Itineraries/Us05BrowsePublishedItinerariesTests.cs#L169)) + Postman request `01` | `Pass` |

### Residual defects
- None.

### Final decision
- Final decision: `Accepted` (all 5 ACs passed locally, in CI across 141/141 automated tests, and in independent Newman verification `2026-12-07`; PR `#24` and PR `#25` reviewed and merged)
