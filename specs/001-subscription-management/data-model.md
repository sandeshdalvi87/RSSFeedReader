# Data Model

## Subscription

The subscription represents a feed URL added during the current backend process lifetime.

| Field | Type | Required | Rules |
|---|---|---:|---|
| Url | string | Yes | Trimmed, absolute HTTP or HTTPS URL, unique within the session |

**Validation rules**:
- Blank or whitespace-only values are rejected.
- The value must be a syntactically valid absolute HTTP or HTTPS URL.
- The value is trimmed before duplicate comparison and storage.
- Duplicate values are rejected or reported without changing the collection.
- The URL is not fetched and the site is not required to exist.

## Subscription Session

The subscription session is an in-memory collection owned by the backend process.

| Field | Type | Required | Rules |
|---|---|---:|---|
| Subscriptions | collection of Subscription | Yes | Initially empty; additions and reads are process-local |

**Lifecycle**:
- Initial state: empty.
- Add: append a validated unique URL.
- Duplicate: leave the collection unchanged.
- Process restart or stop: clear the collection.
- No state transition for removal or persistence exists in the MVP.

## Relationships

There are no entity relationships. The MVP has one collection with one local user implicit in the
application session.
