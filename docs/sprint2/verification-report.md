# Sprint 2: Verification report (US06-US08)

Required fields from `user_stories.pdf` (Section 3):
> For each story, report ID, version/release, environment and test date, evidence (screenshots, reports or links to tests), the outcome of each AC (Pass/Fail), residual defects and final decision (Accepted/Not accepted). If an AC fails, the story must not be marked Done Done.

Our rule: if any Acceptance Condition fails or stays `Pending`, or if a blocking defect is still open, we do not set Final Decision to `Accepted` and we do not mark the story Done Done.

## Sprint 2 summary

| Story ID | Spreadsheet ID | Story Points | Version / Release | ACs Passed | Residual Defects | Final Decision |
| :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| [US06](#us06) | `US-06` | `To be estimated` | `v0.2.0-sprint2` (`PR #TBD`) | 0 / 6 | Pending | `Pending` |
| [US07](#us07) | `US-07` | `To be estimated` | `v0.2.0-sprint2` (`PR #TBD`) | 0 / 10 | Pending | `Pending` |
| [US08](#us08) | `US-08` | `To be estimated` | `v0.2.0-sprint2` (`PR #TBD`) | 0 / 6 | Pending | `Pending` |

---

## US06

### Verification metadata
| Field | Value |
| :--- | :--- |
| Story ID | `US06` (Spreadsheet: `US-06`) |
| GitHub Issue | [#26](https://github.com/Lanfarx/Software_Project_Management_26-27/issues/26) |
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
| **AC01** | The editor can set participation to Open for an itinerary in Published status. | `TBD` | `Pending` |
| **AC02** | When participation is Open, operators can submit proposals referring to the itinerary’s segments. | `TBD` | `Pending` |
| **AC03** | When participation is Closed, the system rejects new proposals with an explanatory message. | `TBD` | `Pending` |
| **AC04** | The itinerary’s Published status does not change when participation is opened or closed. | `TBD` | `Pending` |
| **AC05** | Only an authorized editor can change the participation status. | `TBD` | `Pending` |
| **AC06** | The system records the editor, date and time of every participation status change. | `TBD` | `Pending` |

### Residual defects
- None recorded yet.

### Final decision
- Final decision: `Pending` (allowed final values: `Accepted` or `Not accepted`)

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
