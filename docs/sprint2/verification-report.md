# Sprint 2: Verification report (US06-US08)

Required fields from `user_stories.pdf` (Section 3):
> For each story, report ID, version/release, environment and test date, evidence (screenshots, reports or links to tests), the outcome of each AC (Pass/Fail), residual defects and final decision (Accepted/Not accepted). If an AC fails, the story must not be marked Done Done.

Our rule: if any Acceptance Condition fails or stays `Pending`, or if a blocking defect is still open, we do not set Final Decision to `Accepted` and we do not mark the story Done Done.

## Sprint 2 summary

| Story ID | Spreadsheet ID | Story Points | Version / Release | ACs Passed | Residual Defects | Final Decision |
| :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| [US06](#us06) | `US-06` | 3 | `v0.2.0-sprint2` | 6 / 6 locally with US07 | No blockers found in local verification | `Accepted` |
| [US07](#us07) | `US-07` | 8 | `v0.2.0-sprint2` | 10 / 10 locally | No blockers found in local verification | `Accepted` |
| [US08](#us08) | `US-08` | `To be estimated` | `v0.2.0-sprint2` (`PR #33`, `PR #37`) | 6 / 6 locally | No blockers found in local verification | `Accepted` |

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
| CI run and `.trx` artifact | [US06 PR #34 CI](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/49837107288) passed and uploaded [`test-results-trx`](https://github.com/Lanfarx/Software_Project_Management_26-27/actions/runs/49837107288/artifacts/17018311556). Combined US06–US07 CI verification is pending. |
| Postman collection | [US06 operator participation](postman/us06-operator-participation.postman_collection.json). Newman 6.2.3 passed all 27 assertions across 13 requests. Local JUnit evidence in `TestResults/US06/postman.xml`. |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | The editor can set participation to Open for an itinerary in Published status. | [US06_AC01_OwnerOpensPublishedItinerary_PersistsOpenState](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L25), [US06_AC01_DraftCannotOpenParticipation_LeavesItineraryUnchanged](../../tests/Tests.Unit/Itineraries/ParticipationStatusTests.cs#L15) | `Pass` locally |
| **AC02** | When participation is Open, operators can submit proposals referring to the itinerary’s segments. | The operator submits to an existing segment after the editor opens participation in [US07_AC08_OpenThenClose_SubmitsOnceAndExplainsRejection](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L258). See the US07 integration TRX below. | `Pass` locally with US07 |
| **AC03** | When participation is Closed, the system rejects new proposals with an explanatory message. | The same [combined test](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L258) checks the explanatory `409` and confirms that the number of proposals remains one. | `Pass` locally with US07 |
| **AC04** | The itinerary’s Published status does not change when participation is opened or closed. | [US06_AC04_OpenAndClose_KeepsItineraryPublishedAndPublic](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L73) | `Pass` locally |
| **AC05** | Only an authorized editor can change the participation status. | [US06_AC05_UnauthorizedCaller_CannotOpenOrClose](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L101) | `Pass` locally |
| **AC06** | The system records the editor, date and time of every participation status change. | [US06_AC06_ActualTransitions_RecordEditorPreviousAndNewStateAndUtcTime](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L121), [US06_AC06_ConcurrentChanges_StaleWriteLeavesNoAuditEntry](../../tests/Tests.Integration/Itineraries/Us06ParticipationStatusTests.cs#L146) | `Pass` locally |

### Residual defects

- No blocking defects found in the local editor, audit or combined operator flows.

### Final decision

`Accepted`

---

## US07

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US07` (Spreadsheet: `US-07`) |
| GitHub Issue | [#27](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/27) |
| Version / Release | Target `v0.2.0-sprint2`, branch `feat/us07-submit-experience-proposals` based on US06 commit `972f940` |
| Environment | Windows, .NET SDK 10.0.404, PostgreSQL 16.16 via Docker Compose |
| Test date | 2026-12-16 |
| Unit tests | [ExperienceProposalTests.cs](../../tests/Tests.Unit/Experiences/ExperienceProposalTests.cs) |
| Integration tests | [Us07ExperienceProposalTests.cs](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs) |
| Local TRX | `TestResults/US07/final/tomma_TOMMASO_2026-12-16_17_11_53_net10.0.trx` (74 unit), `TestResults/US07/final/tomma_TOMMASO_2026-12-16_17_11_55_net10.0.trx` (113 integration) |
| CI run and `.trx` artifact | Pending |
| Postman collection | [US07 experience proposals](postman/us07-experience-proposals.postman_collection.json). Newman 6.2.3 passed 26 assertions across 15 requests. Local JUnit evidence in `TestResults/US07/postman.xml`. |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | An authenticated operator can select an itinerary with Open participation and one of its existing segments. | [US07_AC01_OperatorBrowses_ReturnsOpenItinerariesAndOrderedSegments](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L27), [operator header checks](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L49) | `Pass` locally |
| **AC02** | The proposal contains at least a title, description, geographic location with valid coordinates, associated segment and an indication of whether the experience is Free or Paid. | [US07_AC02_ValidLocationAndSegment_AreReadBack](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L66), [invalid segment pairs](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L88) | `Pass` locally |
| **AC03** | For a Free experience, the stored and returned cost is zero; for a Paid experience, a numeric price greater than zero, expressed in euros per person, is mandatory. | [US07_AC03_FreeOrPaidPrice_PersistsAndReturnsTheCost](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L116) | `Pass` locally |
| **AC04** | The system rejects negative, non-numeric or missing amounts for a Paid experience. | [US07_AC04_PaidPriceNotPositive_ReturnsFieldErrorWithoutSaving](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L135), [JSON string amount rejected](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L152) | `Pass` locally |
| **AC05** | The operator can optionally specify one or more days of the week with their time slots (the start must precede the end and time slots on the same day must not overlap) and an indicative duration in minutes, as an integer greater than zero. | [US07_AC05_ValidScheduleAndDuration_AreReadBackInOrder](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L172), [invalid slots](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L198), [adjacent slots](../../tests/Tests.Unit/Experiences/ExperienceProposalTests.cs#L32) | `Pass` locally |
| **AC06** | When valid data is submitted, the system saves the proposal in Pending approval status and associates it with the operator. | [US07_AC06_Submission_PersistsPendingForTheCaller](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L216) | `Pass` locally |
| **AC07** | If mandatory fields are missing or data is invalid, the system does not record the proposal and indicates which data must be corrected. | [US07_AC07_InvalidProposal_ListsFieldErrorsAndSavesNothing](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L236) | `Pass` locally |
| **AC08** | Experiences cannot be proposed for itineraries with Closed participation. | [US07_AC08_OpenThenClose_SubmitsOnceAndExplainsRejection](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L258), [stale open read rejected](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L277) | `Pass` locally |
| **AC09** | An unapproved proposal cannot be selected by the tourist; for Approved proposals, price, days, time slots and duration are returned by the tourist consultation services before selection. | [US07_AC09_TouristDetail_OnlyExposesApprovedProposalsAndTheirDetails](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L298). Eligible experiences are verified at the tourist consultation API. The selection workflow is US11. | `Pass` locally |
| **AC10** | Changing the price of an already approved proposal returns it to Pending approval status, as specified by US16. | [US07_AC10_ApprovedPriceChange_RequiresOwnerAndReturnsToPending](../../tests/Tests.Integration/Itineraries/Us07ExperienceProposalTests.cs#L327). The test seeds an approved proposal for this transition. The approval workflow is US15. | `Pass` locally |

### Residual defects

- No blocking defects found in local verification.

### Final decision
`Accepted` 

---

## US08

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US08` (Spreadsheet: `US-08`) |
| GitHub Issue | [#28](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/28) |
| Version / Release | Target `v0.2.0-sprint2`, PR [#33](https://github.com/Lanfarx/Software_Project_Management_26-27/pull/33) (task breakdown), PR [#37](https://github.com/Lanfarx/Software_Project_Management_26-27/pull/37) (merged into `main` at commit `b637e41`) |
| Environment | Windows, .NET SDK 10.0.404, PostgreSQL 16 (`postgres:16-alpine` via Docker Compose) |
| Test date | 2026-12-16 |
| Unit tests | [CopyProposalTests.cs](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs) (`US08_AC01_*`–`US08_AC06_*`: 19/19 passed; 93/93 total unit tests passed; `dotnet build` 0 errors, 0 warnings) |
| Integration tests | [Us08CopyProposalTests.cs](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs) (`US08_AC01_*`–`US08_AC06_*`: 16/16 passed against PostgreSQL 16 via Docker Compose; 129/129 total integration tests passed; 222/222 total suite tests passed) |
| Local TRX | `TestResults/marco_FRENCO2003_2026-12-16_23_57_08_net10.0.trx` (93 unit, 19 `US08_*`), `TestResults/marco_FRENCO2003_2026-12-16_23_57_12_net10.0.trx` (129 integration, 16 `US08_*`) — local `.trx` files under `TestResults/` remain gitignored and uncommitted |
| CI run and `.trx` artifact | Pending link from [PR #37](https://github.com/Lanfarx/Software_Project_Management_26-27/pull/37) / `main` commit `b637e41`; see `Local TRX` above for local `TestResults/` `.trx` evidence |
| Postman collection | [US08 copy proposal](postman/us08-copy-proposal.postman_collection.json) (26 requests covering `AC01`–`AC06`; JSON validated locally, live Postman/Newman run pending) |

### Acceptance conditions
| AC ID | Verbatim Acceptance Condition | Verification Evidence | Outcome (Pass/Fail) |
| :--- | :--- | :--- | :--- |
| **AC01** | The owning operator can copy one of their proposals, in any status, to an existing segment of an itinerary with Open participation, including an itinerary different from the original one. | Unit ([`US08_AC01_CopyTo_FromAnyProposalStatusToDifferentOpenItinerary_SucceedsAsPendingApproval`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L26), [`US08_AC01_CopyHandler_ToAnotherSegmentOfSameOpenItinerary_SucceedsWhenTargetItineraryOmitted`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L53)) + Integration ([`US08_AC01_PostCopy_FromAnyStatusToDifferentOpenItinerary_Returns201AndPersists`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L31), [`US08_AC01_PostCopy_ToDifferentSegmentOfSameOpenItineraryWithoutTargetId_Returns201`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L61)) + Postman request `18` | `Pass` locally |
| **AC02** | The copy includes all the original data (title, description, location, free status or price, days, time slots and duration, where present); the operator can modify them before submission and the US07 validation rules apply. | Unit ([`US08_AC02_CopyHandler_WithoutOverrides_InheritsAllOriginalFieldsAndSchedule`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L78), [`US08_AC02_CopyHandler_WithValidOverridesAndOptionalClearing_AppliesChanges`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L110), [`US08_AC02_CopyHandler_WithInvalidUS07Overrides_ReturnsValidationErrorsWithoutSaving`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L151)) + Integration ([`US08_AC02_GetPrefillThenPostCopy_InheritsAllDataAndSupportsValidOverridesAndClearing`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L82), [`US08_AC02_PostCopy_WithInvalidUS07Overrides_Returns400AndPersistsNothing`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L141)) + Postman requests `17`, `18`, `19`, `26` | `Pass` locally |
| **AC03** | When valid data is submitted, the system saves the copy as a new proposal in Pending approval status, associated with the operator and the chosen segment; the original proposal’s data and status remain unchanged. | Unit ([`US08_AC03_CopyHandler_ValidCopy_PersistsNewPendingProposalAndLeavesOriginalUnchanged`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L204)) + Integration ([`US08_AC03_PostCopy_SavesPendingCopyAndLeavesOriginalUnchanged`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L206)) + Postman requests `18`, `21` | `Pass` locally |
| **AC04** | Copying to the same segment as the source proposal is rejected with an explanatory message. | Unit ([`US08_AC04_CopyHandler_SameSegmentAsSource_ReturnsConflictWithExplanatoryMessageWithoutSaving`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L238)) + Integration ([`US08_AC04_PostCopy_ToSameSegment_Returns409WithExplanatoryMessageAndCreatesNothing`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L244)) + Postman request `22` | `Pass` locally |
| **AC05** | Copying a proposal owned by another operator, to a nonexistent segment or to an itinerary with Closed participation is rejected with an explanatory message and creates no proposal. | Unit ([`US08_AC05_CopyHandler_AuthOwnershipMissingSegmentOrClosedTarget_FailsWithoutSaving`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L272)) + Integration ([`US08_AC05_PostCopy_InvalidAuthOrNonOwner_Returns401Or403AndCreatesNothing`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L266), [`US08_AC05_PostCopy_UnknownSourceOrTargetOrInvalidSegment_Returns404Or400AndCreatesNothing`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L287), [`US08_AC05_PostCopy_ToClosedOrDraftItineraryOrConcurrentClose_Returns409AndCreatesNothing`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L324)) + Postman requests `23`, `24`, `25` | `Pass` locally |
| **AC06** | The system preserves the link between the copy and the original, with date and time; subsequent modification or withdrawal of either proposal (US16) does not change the other. | Unit ([`US08_AC06_Copy_PreservesSourceLinkAndTimestampAndRemainsIndependentOnMutation`](../../tests/Tests.Unit/Experiences/CopyProposalTests.cs#L309)) + Integration ([`US08_AC06_CopyMetadataAndIndependence_PreservesLinkAndIsolatesPriceAndWithdrawal`](../../tests/Tests.Integration/Itineraries/Us08CopyProposalTests.cs#L367)) + Postman requests `18`, `20`, `21` | `Pass` locally |

### Residual defects
- No blocking defects found in local verification.

### Final decision
`Accepted`
