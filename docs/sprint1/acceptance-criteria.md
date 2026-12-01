# Sprint 1: Verbatim acceptance criteria (US01-US05)

Source documents in the repository root:

- [`Itinerari_Collaborativi_Configurabili.pdf`](../../Itinerari_Collaborativi_Configurabili.pdf) (Project Description and Functional Specifications)
- [`user_stories.pdf`](../../user_stories.pdf) (Product Backlog US01-US18)
- [`user_stories_sprint1_additional.pdf`](../../user_stories_sprint1_additional.pdf) (Additional Stories US19-US24)
- [`file_valutazione_user_story .xlsx`](../../file_valutazione_user_story%20.xlsx) (Evaluation spreadsheet; story IDs formatted as `US-01` through `US-05`)

## Verbatim definitions and rules (from `user_stories.pdf`)

### Definitions

> Fixed stop: a place that is part of the route established by the editor. Segment: the stretch between two consecutive fixed stops. Optional experience: an activity proposed by an operator, associated with a segment and selectable by the tourist after approval.

### Explicit assumptions used in the specification

> (i) an itinerary must have at least two stops to be published; (ii) approval of proposals is the editor’s responsibility; (iii) prices are in euros per person, with no purchase functionality; (iv) geographic relevance is given by the distance from at least one segment within a configurable radius; (v) editing of stops applies to draft itineraries. These assumptions must be confirmed by the Product Owner before release.

### Done Done rule and Product Owner verification sheet

> A story can be accepted by the Product Owner when all of its acceptance conditions have been verified in the agreed environment, the results are recorded, and there are no open blocking defects. In addition, the team’s Definition of Done (e.g., automated tests, code review and integration) is required, without confusing it with the story’s functional criteria alone.
>
> For each story, report ID, version/release, environment and test date, evidence (screenshots, reports or links to tests), the outcome of each AC (Pass/Fail), residual defects and final decision (Accepted/Not accepted). If an AC fails, the story must not be marked Done Done.

## Sprint 1 user stories and acceptance conditions

### US01 (`US-01` in `.xlsx`, 3 SP)

- Epic: Epic 1 - Creating and managing itineraries
- Actor: Editor
- User story description: As an editor, I want to create a new thematic itinerary in draft status, so that I can progressively define its contents before publication.

| AC ID    | Verbatim Acceptance Condition                                                                                         |
| :------- | :-------------------------------------------------------------------------------------------------------------------- |
| **AC01** | An authenticated editor can create an itinerary by specifying at least title, theme, description and geographic area. |
| **AC02** | Upon creation, the itinerary takes the Draft status and does not appear in the public catalog.                        |
| **AC03** | The system assigns a unique identifier to the itinerary and records the responsible editor.                           |
| **AC04** | If a mandatory field is missing or invalid, the system reports the problem and does not save the itinerary.           |
| **AC05** | The editor can reopen the draft and find the previously saved data.                                                   |

### US02 (`US-02` in `.xlsx`, 5 SP)

- Epic: Epic 1 - Creating and managing itineraries
- Actor: Editor
- User story description: As an editor, I want to add and edit the geolocated fixed stops of an itinerary, so that I can identify the places of interest that make up the route.

| AC ID    | Verbatim Acceptance Condition                                                                                         |
| :------- | :-------------------------------------------------------------------------------------------------------------------- |
| **AC01** | For a draft itinerary, the editor can add a stop by specifying at least name, description and geographic coordinates. |
| **AC02** | The added stop appears in the itinerary’s list of stops and on the map representation.                                |
| **AC03** | The editor can edit a stop’s data and see the changes after saving.                                                   |
| **AC04** | The system rejects coordinates outside the valid ranges (latitude from -90 to 90; longitude from -180 to 180).        |
| **AC05** | An unauthorized editor cannot modify the itinerary’s stops.                                                           |

### US03 (`US-03` in `.xlsx`, 3 SP)

- Epic: Epic 1 - Creating and managing itineraries
- Actor: Editor
- User story description: As an editor, I want to define and modify the order of an itinerary’s fixed stops, so that I can establish the sequence in which the places of interest are to be visited.

| AC ID    | Verbatim Acceptance Condition                                                                                 |
| :------- | :------------------------------------------------------------------------------------------------------------ |
| **AC01** | The editor can set an explicit sequence for the stops in the draft itinerary.                                 |
| **AC02** | After reordering and saving, the system displays the stops in the chosen order.                               |
| **AC03** | The sequence cannot contain accidental duplicates or references to stops that do not belong to the itinerary. |
| **AC04** | The route segments are recalculated between each pair of consecutive stops.                                   |
| **AC05** | Changes to the order do not alter the stops’ descriptive or geographic data.                                  |

### US04 (`US-04` in `.xlsx`, 3 SP)

- Epic: Epic 1 - Creating and managing itineraries
- Actor: Editor
- User story description: As an editor, I want to publish an itinerary while keeping the order of the defined fixed stops, so that tourists can browse the route I designed.

| AC ID    | Verbatim Acceptance Condition                                                                         |
| :------- | :---------------------------------------------------------------------------------------------------- |
| **AC01** | Only an itinerary with title, theme, description and at least two valid fixed stops can be published. |
| **AC02** | When the editor confirms publication, the status changes from Draft to Published.                     |
| **AC03** | A published itinerary appears in the catalog that tourists can browse.                                |
| **AC04** | The tourist sees exactly the fixed stops and their order as saved at the time of publication.         |
| **AC05** | The system prevents publication and shows the shortcomings if the prerequisites are not met.          |
| **AC06** | Publication does not automatically open the itinerary to participation by operators.                  |

### US05 (`US-05` in `.xlsx`, 2 SP)

- Epic: Epic 2 - Browsing itineraries
- Actor: Tourist
- User story description: As a tourist, I want to browse the published thematic itineraries, so that I can find visit routes consistent with my interests.

| AC ID    | Verbatim Acceptance Condition                                                                                                     |
| :------- | :-------------------------------------------------------------------------------------------------------------------------------- |
| **AC01** | The tourist can view the list of itineraries in Published status without authenticating.                                          |
| **AC02** | For each itinerary, at least title, theme and a short description are shown.                                                      |
| **AC03** | When opening an itinerary, the tourist sees the description, the fixed stops in order and their position on the map.              |
| **AC04** | Itineraries in Draft status do not appear in the list and cannot be browsed through the public views.                             |
| **AC05** | When there are no published itineraries, the system shows an understandable message instead of an empty list with no explanation. |

## Our assumptions for Sprint 1

Like the explicit assumptions in the PDFs, the points below state how we handle details left open because we are building backend REST APIs with no UI. We work with these defaults unless we decide to change them:

1. Map representation (`US02 AC02`, `US05 AC03`): because we have no UI, we return each stop's geographic coordinates and ordered route segments from the API to cover map positioning.
2. Optional itinerary fields (`Itinerari_Collaborativi_Configurabili.pdf` §2, `US01 AC01`): we require title, theme, description, and geographic area when creating an itinerary, and keep travel mode and estimated duration optional.
3. Stop name (`Itinerari_Collaborativi_Configurabili.pdf` §3, `US02 AC01`): we use `name` for fixed stops (matching `US02 AC01`) rather than `title`.
4. Short description (`US01 AC01`, `US05 AC02`): we include a short description in the public itinerary list, derived from or provided alongside the itinerary description, and return the full description in the detail view.
5. Empty public catalog (`US05 AC05`): when no itineraries are published, we include an understandable explanatory message alongside the empty result instead of returning a bare empty list.
6. Editor authorization and ownership (`US01 AC03/AC05`, `US02 AC05`): we require the `Editor` role for editor actions, and allow only the editor responsible for a draft itinerary to view, edit, reorder, or publish it.
7. Stop reordering (`US03 AC03`): we require a reorder request to list every existing stop of the itinerary once, rejecting duplicates, stops from other itineraries, and omitted stops.
8. Publication validation (`US04 AC05`): when publication prerequisites are not met, we block publication and return all missing prerequisites together.
9. Operator participation status (`US04 AC06`): we default newly created and newly published itineraries to closed operator participation (`US06` will open participation in a later sprint).
10. Stop deletion and story IDs (`US02`, `.xlsx`): we leave stop deletion out of Sprint 1 because `US02` covers adding and editing stops only; `US01-US05` in the PDFs map 1:1 to `US-01` through `US-05` in `file_valutazione_user_story .xlsx`.

## Out-of-scope stories

Stories `US06-US18` (`user_stories.pdf`) and `US19-US24` (`user_stories_sprint1_additional.pdf`, including itinerary withdrawal in `US22`, duplication in `US21`, and search in `US23`) are out of scope for Sprint 1. We keep publication status separate from operator participation status in Sprint 1 so we can add those later stories without rewriting the domain model.
