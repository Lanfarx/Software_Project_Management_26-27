# Collaborative and Configurable Itineraries (Backend)

Backend REST API for the Software Project Management course (2026/27), built with .NET 10 (`net10.0`), PostgreSQL 16 (EF Core + Npgsql), and xUnit + FluentAssertions.

## Solution layout

- `src/Domain`: Domain entities, value objects, and `Result` types (no external dependencies).
- `src/Application`: Use-case handlers, DTOs, and caller context abstractions.
- `src/Infrastructure`: EF Core `AppDbContext`, configurations, migrations, and PostgreSQL wiring.
- `src/Api`: ASP.NET Core endpoints, header authentication (`X-Editor-Id`, `X-Operator-Id`, `X-User-Role`), and RFC 7807 `ProblemDetails` mapping.
- `tests/Tests.Unit`: Isolated unit tests.
- `tests/Tests.Integration`: HTTP integration tests.

## Quick start

```powershell
docker compose up -d
dotnet restore TouristItineraries.sln
dotnet build TouristItineraries.sln --no-restore
dotnet test TouristItineraries.sln --no-build --logger trx
```

## Planning and verification docs

- Iteration planning and backlog forecast: [`docs/iteration-planning.md`](docs/iteration-planning.md)
- Definition of Done: [`docs/definition-of-done.md`](docs/definition-of-done.md)
- Sprint 1 acceptance criteria: [`docs/sprint1/acceptance-criteria.md`](docs/sprint1/acceptance-criteria.md)
- Sprint 1 verification report: [`docs/sprint1/verification-report.md`](docs/sprint1/verification-report.md)
- Sprint 2 acceptance criteria: [`docs/sprint2/acceptance-criteria.md`](docs/sprint2/acceptance-criteria.md)
- Sprint 2 verification report: [`docs/sprint2/verification-report.md`](docs/sprint2/verification-report.md)

## Sprint 1 summary (`v0.1.0-sprint1`)

| Story | Summary                                       | Status     | ACs Passed | Postman | Verification                                       |
| :---- | :-------------------------------------------- | :--------- | :--------: | :------ | :------------------------------------------------- |
| US01  | Create new thematic itinerary in draft status | `Accepted` |   5 / 5   | [`us01`](docs/sprint1/postman/us01-create-draft-itinerary.postman_collection.json) | [`US01`](docs/sprint1/verification-report.md#us01) |
| US02 | Add and edit geolocated fixed stops			| `Accepted` |   5 / 5	 | [`us02`](docs/sprint1/postman/us02-fixed-stops.postman_collection.json) | [`US02`](docs/sprint1/verification-report.md#us02) |
| US03 | Define and modify order of fixed stops			| `Accepted` |  5 / 5	 | [`us03`](docs/sprint1/postman/us03-order-fixed-stops.postman_collection.json) | [`US03`](docs/sprint1/verification-report.md#us03) |
| US04  | Publish itinerary keeping fixed stop order    | `Accepted` |   6 / 6   | [`us04`](docs/sprint1/postman/us04-publish-itinerary.postman_collection.json) | [`US04`](docs/sprint1/verification-report.md#us04) |
| US05  | Browse published thematic itineraries         | `Accepted` |   5 / 5   | [`us05`](docs/sprint1/postman/us05-browse-published-itineraries.postman_collection.json) | [`US05`](docs/sprint1/verification-report.md#us05) |

## Sprint 2 summary

| Story | Summary                                                       | Status    | ACs Passed | Postman | Verification                                       |
| :---- | :------------------------------------------------------------ | :-------- | :--------: | :------ | :------------------------------------------------- |
| US06  | Open an itinerary to participation by economic operators      | `Accepted` | 6 / 6 | [`us06`](docs/sprint2/postman/us06-operator-participation.postman_collection.json) | [`US06`](docs/sprint2/verification-report.md#us06) |
| US07  | Propose an experience associated with an itinerary segment    | `Accepted` | 10 / 10| [`us07`](docs/sprint2/postman/us07-experience-proposals.postman_collection.json) | [`US07`](docs/sprint2/verification-report.md#us07) |
| US08  | Copy a proposal to another segment                            | `Accepted` | 6 / 6 | [`us08`](docs/sprint2/postman/us08-copy-proposal.postman_collection.json) | [`US08`](docs/sprint2/verification-report.md#us08) |
