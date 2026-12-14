# Tasks: Subscription Management MVP

**Input**: Design documents from `/specs/001-subscription-management/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/subscriptions.openapi.yaml,
quickstart.md

**Tests**: The constitution requires focused automated coverage, so contract and integration tests are
included for the two user stories.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of
each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1 or US2)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the backend and frontend projects and shared solution structure.

- [ ] T001 Create the backend solution project in `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`
- [ ] T002 Create the Blazor WebAssembly project in `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`
- [ ] T003 [P] Create the backend test project in `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`
  and the frontend test project in `frontend/RSSFeedReader.UI.Tests/RSSFeedReader.UI.Tests.csproj`
- [ ] T004 [P] Add both application projects and the test project to `RSSFeedReader.sln`
- [ ] T005 [P] Configure repository build settings and formatting configuration in `.editorconfig`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish shared API routing, configuration, CORS, and the in-memory session boundary.

**CRITICAL**: No user story work can begin until this phase is complete.

- [ ] T006 Create the API application entry point and JSON API configuration in `backend/RSSFeedReader.Api/Program.cs`
- [ ] T007 Configure backend fixed local port 5151 in `backend/RSSFeedReader.Api/Properties/launchSettings.json`
- [ ] T008 Configure frontend fixed local port 5213 in `frontend/RSSFeedReader.UI/Properties/launchSettings.json`
- [ ] T009 Configure the frontend API base URL in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
- [ ] T010 Configure scoped HttpClient in `frontend/RSSFeedReader.UI/Program.cs`
- [ ] T011 [P] Configure CORS for only the frontend origin in `backend/RSSFeedReader.Api/Program.cs`
- [ ] T012 [P] Remove Blazor template demo pages `frontend/RSSFeedReader.UI/Pages/Home.razor`,
  `frontend/RSSFeedReader.UI/Pages/Counter.razor`, and
  `frontend/RSSFeedReader.UI/Pages/Weather.razor`
- [ ] T013 Update navigation for the subscription page in
  `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`
- [ ] T014 Create the shared API response model for subscription URLs in
  `backend/RSSFeedReader.Api/Models/Subscription.cs`
- [ ] T015 Create the in-memory subscription service implementing
  `SubscriptionSession.Subscriptions` from `data-model.md` in
  `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`

**Checkpoint**: Foundation ready - API, frontend configuration, and session storage are available.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) MVP

**Goal**: Allow a user to submit a valid unique feed URL and immediately show it in the in-session list.

**Independent Test**: Start with an empty list, submit one URL, and verify the URL appears once without
fetching or reloading.

### Tests for User Story 1

- [ ] T016 [P] [US1] Add contract tests for POST success and duplicate/invalid responses in
  `backend/RSSFeedReader.Api.Tests/SubscriptionContractTests.cs`
- [ ] T017 [P] [US1] Add integration coverage for the add-subscription UI flow in
  `frontend/RSSFeedReader.UI.Tests/SubscriptionPageTests.cs`

### Implementation for User Story 1

- [ ] T018 [US1] Implement `Subscription.Url` trimming, absolute HTTP/HTTPS validation, and duplicate
  rules from `data-model.md` in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`
- [ ] T019 [US1] Implement POST `/api/subscriptions` in
  `backend/RSSFeedReader.Api/Program.cs` with 201, 400, and 409 outcomes
- [ ] T020 [P] [US1] Create the frontend add-subscription request model in
  `frontend/RSSFeedReader.UI/Models/AddSubscriptionRequest.cs`
- [ ] T021 [P] [US1] Create the frontend subscription API client in
  `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs`
- [ ] T022 [US1] Add the subscription entry form and add action to
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T023 [US1] Add clear validation feedback for blank, malformed, and duplicate submissions in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Story 1 is complete and independently testable.

---

## Phase 4: User Story 2 - View Current Subscriptions (Priority: P2)

**Goal**: Display all subscriptions retained in the current backend session and an understandable
empty state.

**Independent Test**: Add two subscriptions, then verify both remain visible and restart the backend
to verify the session is empty.

### Tests for User Story 2

- [ ] T024 [P] [US2] Add contract tests for GET with empty and populated collections in
  `backend/RSSFeedReader.Api.Tests/SubscriptionContractTests.cs`
- [ ] T025 [P] [US2] Add integration coverage for populated and empty list states in
  `frontend/RSSFeedReader.UI.Tests/SubscriptionPageTests.cs`

### Implementation for User Story 2

- [ ] T026 [US2] Implement GET `/api/subscriptions` in `backend/RSSFeedReader.Api/Program.cs`
- [ ] T027 [US2] Return the `SubscriptionSession.Subscriptions` collection from `data-model.md`
  through `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`
- [ ] T028 [P] [US2] Add subscription-list rendering and loading state to
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T029 [P] [US2] Add the empty-subscriptions state to
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Stories 1 and 2 work independently and share the same session foundation.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Final validation, formatting, and local MVP verification.

- [ ] T030 [P] Format the backend and frontend projects and run source cleanup
- [ ] T031 [P] Build the solution in `RSSFeedReader.sln`
- [ ] T032 Run backend and frontend contract tests in `backend/RSSFeedReader.Api.Tests/`
- [ ] T033 Verify clean routing and the removed template pages using
  `frontend/RSSFeedReader.UI/Pages/`
- [ ] T034 Run the local end-to-end validation steps in
  `specs/001-subscription-management/quickstart.md`
- [ ] T035 [P] Review API and UI logs for actionable errors without exposing secrets or stack traces
- [ ] T036 Update feature documentation in `specs/001-subscription-management/quickstart.md` if
  local commands or ports differ from validation

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories.
- **User Stories (Phase 3+)**: Both depend on Foundational completion.
  - User Story 1 and User Story 2 can proceed in parallel after Phase 2.
  - Sequential priority order is P1 then P2.
- **Polish (Final Phase)**: Depends on both desired user stories being complete.

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Phase 2; no dependency on User Story 2.
- **User Story 2 (P2)**: Can start after Phase 2; integrates with the shared service and API client
  but remains independently testable.

### Within Each User Story

- Tests should be written before implementation and verified as failing.
- Shared service and model rules before endpoint behavior.
- Backend endpoint behavior before frontend integration.
- Story complete before moving to the next priority.

---

## Parallel Execution Examples

### User Story 1

```text
T016 Contract tests and T017 UI integration tests can run together.
T020 AddSubscriptionRequest and T021 SubscriptionApiClient can run together after T014-T015.
T022 and T023 touch the same subscription page and must be implemented sequentially.
```

### User Story 2

```text
T024 backend contract tests and T025 frontend integration tests can run together.
T028 list rendering and T029 empty-state rendering can run together only if coordinated in the
same page file.
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. STOP and validate the add-subscription flow independently.

### Incremental Delivery

1. Complete Setup and Foundational.
2. Add User Story 1 and validate it independently.
3. Add User Story 2 and validate list and empty-state behavior independently.
4. Complete cross-cutting validation.

---

## Notes

- [P] tasks are independent files or verification work with no unresolved dependencies.
- [US1] and [US2] labels map tasks to traceable user stories.
- `data-model.md` is canonical for `Subscription.Url` and `SubscriptionSession.Subscriptions`.
