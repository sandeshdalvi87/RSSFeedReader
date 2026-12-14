<!--
Sync Impact Report:
- Version change: placeholder constitution -> 1.0.0
- Modified principles: none (template placeholders)
- Added sections: Security Requirements; Development Workflow and Quality Gates
- Removed sections: none
- Deferred TODOs: RATIFICATION_DATE - original adoption date is unknown
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security by Design

All implementations MUST minimize security exposure and protect against untrusted input. Feed URLs,
HTTP responses, persisted configuration, and future feed content MUST be treated as untrusted data;
URL and configuration inputs MUST be validated before use, external URLs MUST be fetched with bounded
timeouts and redirects, and HTML or XML-derived content MUST be safely parsed and sanitized before rendering.
Secrets MUST remain outside source code and be supplied through environment-specific configuration.
The backend CORS policy MUST allow only the configured frontend origins. These controls are mandatory
even for the MVP, where network behavior is intentionally deferred, so that later feed features do not
introduce unsafe patterns.

### II. Maintainable Incremental Architecture

The project MUST keep backend API concerns, frontend presentation, and feed-domain operations separated.
The ASP.NET Core Web API and Blazor WebAssembly responsibilities defined in the project documentation
MUST remain explicit, and configuration such as API base URLs and frontend origins MUST be read from
environment-specific configuration rather than hardcoded. New persistence, polling, parsing, and
organization capabilities MUST be introduced behind domain boundaries that can be replaced or removed
without forcing a rewrite of the subscription UI.

### III. MVP Scope and Controlled Complexity

Implementation MUST prioritize the working MVP: add a subscription by URL and display the in-memory
subscription list. Deferred feed fetching, parsing, persistence, removal, polling, rich rendering,
search, synchronization, notifications, and analytics MUST NOT block or complicate the MVP unless the
constitution or a separately approved specification requires it. Every additional dependency or
abstraction MUST solve a demonstrated current requirement; YAGNI and the smallest maintainable design
MUST guide each implementation.

### IV. Test-Driven Quality Gates

Behavior MUST be verified before implementation is considered complete. For a changed feature, contributors
MUST add focused automated coverage for success behavior and relevant failures, use test names that describe
observable behavior, and run the smallest relevant test suite followed by the project build. Backend API
contracts and frontend integration points MUST be tested where they cross boundaries. New validation,
security controls, feed parsing, persistence, or configuration behavior MUST include regression coverage
for malformed or unexpected input.

### V. Observable, Reliable, and Reviewable Delivery

Applications and APIs MUST produce actionable logs for failures while avoiding secrets, credentials, and
unnecessary personal data. Error responses and UI states MUST distinguish recoverable user errors from
service failures without exposing stack traces or internal configuration. Code MUST be clear, consistently
formatted, and independently reviewable; public APIs and non-obvious security or concurrency decisions
MUST include concise documentation. Cross-platform behavior for Windows, macOS, and Linux MUST be preserved.

## Security Requirements

- Store no credentials, tokens, API keys, or private configuration in source control.
- Use parameterized or provider-safe data access whenever persistence is implemented; never concatenate
  user input into queries or commands.
- Apply least privilege to HTTP access, dependency versions, build processes, and future hosted resources.
- Keep dependencies current, remove unused packages, and review changes that introduce network or parsing
  functionality for SSRF, injection, unsafe redirects, denial-of-service, and unsafe HTML rendering risks.
- Use HTTPS for deployed frontend/backend communication and validate certificates by default.
- Sanitize output and use framework escaping unless rich content is explicitly and safely enabled.

## Development Workflow and Quality Gates

- Amend specifications before implementation when scope or acceptance behavior changes.
- Complete the Blazor template demo-page cleanup and routing verification before beginning feature work.
- Keep the backend and frontend launch ports and API base URL consistent across launch settings,
  appsettings, CORS policy, and local documentation.
- Run targeted tests and the relevant clean build before review; do not proceed on known failures.
- Review changes for requirement fit, security, maintainability, test quality, configuration safety,
  and cross-platform behavior.
- Require a clean build and route verification after project setup or UI routing changes.
- Treat TODOs and deferred enhancements as explicit backlog items, not implicit implementation obligations.

## Governance

This constitution supersedes informal practices and local conventions for the RSS Feed Reader project.
Its principles and quality gates apply to specifications, implementation plans, source changes, tests,
configuration, reviews, and releases.

Amendments MUST document the motivation, the affected principles or sections, migration impact, and
version change. Any contributor or reviewer may propose an amendment, but it becomes effective only after
the project stakeholders approve it and the constitution is updated to an approved version. All pull
requests and reviews MUST verify compliance or record a time-bounded, justified exception. Exceptions
MUST not weaken security requirements or silently become permanent project behavior.

The constitution uses semantic versioning:

- MAJOR for incompatible governance changes or removal/redefinition of a principle.
- MINOR for a new principle or a materially expanded requirement.
- PATCH for clarification, wording, or non-semantic refinements.

Compliance reviews MUST check implementation scope against the MVP, security controls, test evidence,
configuration separation, maintainability, and cross-platform behavior. A constitution amendment MUST
include an updated last-amended date and, for a minor or major change, a migration or adoption note.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): confirm the original project adoption date | **Last Amended**: 2026-12-14
