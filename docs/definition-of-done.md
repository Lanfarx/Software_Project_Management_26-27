# Definition of Done

This document defines when a User Story or technical task is complete across every sprint of our Tourist Itinerary Management System.

## When a User Story is Done Done

We mark a User Story Done Done only when all of the following hold:
- Every verbatim Acceptance Condition passes verification.
- All planned implementation tasks are finished.
- Automated unit and integration tests pass locally and in GitHub Actions CI, with `.trx` test artifacts uploaded.
- At least one other member of our group has reviewed the Pull Request and merged it into `main`.
- The feature works in the integrated application with no open blocking defects.
- We have updated the story's Postman collection under `docs/sprint<N>/postman/` and any affected documentation.
- We have recorded verification results, evidence, and `Accepted` status in `docs/sprint<N>/verification-report.md` and linked them in the GitHub Issue.
- We have logged our actual hours spent in `file_valutazione_user_story .xlsx` (Sheet `Storie`, Column G).

## Verification rule

In the sprint verification report, we record every Acceptance Condition as `Pass` or `Fail`. If any condition fails or stays `Pending`, or if a blocking defect remains open, we do not mark the story `Accepted` or Done Done, and we leave its GitHub Issue open.

## Velocity and technical tasks

Only User Stories that are both complete and marked `Accepted` count toward our sprint velocity; partially finished stories count as 0 points. A standalone technical task is done when its completion criteria are met, verified, and reviewed by another group member.

## Updates

Status: approved by all three group members (Sprint 1 Retrospective). We review and adjust this Definition of Done during Sprint Retrospectives.
