# Quickstart: Subscription Management MVP

## Prerequisites

- .NET SDK 11.0 or later installed
- Two local ports available: backend 5151 and frontend 5213
- Browser DevTools available for frontend verification

## Start the application

1. Start the Web API:

   ```powershell
   dotnet run --project backend/RSSFeedReader.Api
   ```

2. Confirm the API is reachable:

   ```powershell
   Invoke-RestMethod -Uri "http://localhost:5151/api/subscriptions"
   ```

   The initial response should be an empty array.

3. Start the Blazor WebAssembly frontend:

   ```powershell
   dotnet run --project frontend/RSSFeedReader.UI
   ```

4. Open `http://localhost:5213` in a browser.

## Validate the primary flow

1. Confirm the initial page shows an empty-subscription state.
2. Enter `https://devblogs.microsoft.com/dotnet/feed/` and activate Add.
3. Confirm the URL appears exactly once in the subscription list.
4. Submit the same URL again.
5. Confirm the list remains unchanged and does not show a duplicate.
6. Submit an empty value.
7. Confirm the existing list remains unchanged and the user receives an understandable validation message.

## Validate session behavior

1. Add at least two subscriptions.
2. Stop and restart the backend.
3. Reload the frontend.
4. Confirm the subscription list is empty.

## Validate source and UI setup

- Confirm only the subscriptions page uses the root route.
- Confirm no template Home, Counter, or Weather pages remain.
- Confirm the frontend API base URL targets `http://localhost:5151/api/`.
- Confirm browser DevTools reports no CORS or application routing errors.

For contract details, see [subscriptions.openapi.yaml](contracts/subscriptions.openapi.yaml).
For entity rules, see [data-model.md](data-model.md).
