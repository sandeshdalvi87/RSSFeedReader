# Phase 0 Research

## Decision: Use a separate ASP.NET Core Web API backend

**Rationale**: The MVP requires API operations to add and return subscriptions while preserving a clean
boundary for later feed fetching and persistence. The Web API is cross-platform and can use a simple
in-memory service for the local proof-of-concept.

**Alternatives considered**:
- Blazor-only local state: simpler for UI state, but would not preserve the documented backend API boundary.
- Direct frontend storage: would not demonstrate the selected ASP.NET Core backend responsibilities.

## Decision: Use Blazor WebAssembly for the frontend

**Rationale**: Blazor WebAssembly uses C#, is cross-platform, and aligns with the selected project stack.
It provides a straightforward form and list UI without a JavaScript application framework.

**Alternatives considered**:
- Server-rendered Blazor: possible, but the stakeholder stack explicitly selects WebAssembly.
- Plain HTML and JavaScript: smaller, but inconsistent with the selected shared C# architecture.

## Decision: Store subscriptions in an in-memory service

**Rationale**: The feature only demonstrates one local session and explicitly excludes persistence.
An in-memory service is the smallest implementation that supports add and list operations.

**Alternatives considered**:
- SQLite or EF Core: materially more setup and outside the MVP scope.
- Browser storage: conflicts with the backend ownership described by the stack.

## Decision: Validate submissions as absolute HTTP or HTTPS URLs

**Rationale**: This gives malformed and blank submissions testable behavior while remaining within the
MVP constraint that no feed URL be fetched or verified. A URL is normalized only by trimming surrounding
whitespace and exact duplicates are suppressed.

**Alternatives considered**:
- Accept every string: does not satisfy the specification's malformed-input edge case.
- Fetch and inspect the feed: explicitly out of scope and would introduce network complexity.

## Decision: Use exact normalized URL values for duplicate detection

**Rationale**: Exact matching after trimming whitespace is predictable and requires no feed identity
parsing. It prevents repeated submissions of the same visible URL.

**Alternatives considered**:
- Case-insensitive host and path normalization: could merge distinct URL meanings and adds complexity.
- Canonical feed discovery: outside the MVP.

## Decision: Configure fixed local ports and CORS origins

**Rationale**: The stakeholder documents require coordinated backend and frontend configuration.
Backend port 5151 and frontend port 5213 are used as the local defaults.

**Alternatives considered**:
- Dynamic port discovery: harder to verify and can produce inconsistent CORS configuration.
