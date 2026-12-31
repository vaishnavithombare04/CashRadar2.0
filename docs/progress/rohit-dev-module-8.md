# Module 8 Progress — ATM Public Search and Details

- **Branch:** `rohit-dev` (assigned branch per guide: `feature/atm-cash`)
- **Owner:** Member 2 (ATM, Services, Cash & REST API)
- **Status:** `AWAITING_TEAM_TEST` (pending Coordinator DI call `builder.Services.AddAtmModule();` in `Program.cs`, stopping running app before VS rebuild, and manual team test)
- **Date:** 2026-12-31

## Goal
Build anonymous public ATM search, landing-page search + recently updated active ATMs, and ATM details using async projected EF queries and batch latest-cash lookups (no N+1, no historical sum, zero private user data exposed). Provide the public details route and latest snapshot contract handoff for Member 3. No complaint/issue write features implemented.

## Prerequisites
- Modules 5, 6, and 7 implemented in this repository (note: Modules 6 and 7 are still uncommitted in the working tree alongside Module 8).
- **Required before launching `/` or `/AtmSearch`:** Member 1 (Vaishnavi) must add `builder.Services.AddAtmModule();` in `CashRadar/Program.cs` (single call now registers Modules 5, 6, 7, and 8).

## Files Added / Modified (No Shared Schema, Program.cs, Layout, or Migrations Modified)
| File | Action | Purpose |
|---|---|---|
| `CashRadar/ViewModels/Search/AtmSearchViewModels.cs` | Added | `AtmSearchCriteriaViewModel` (default `StatusFilter = "Active"`, `PageSize = 6`, capped `[1..24]`), `AtmSearchResultItemViewModel`, `AtmSearchPageViewModel`, `AtmPublicDetailsViewModel`, `HomeLandingViewModel` |
| `CashRadar/Services/IAtmSearchService.cs` & `AtmSearchService.cs` | Added | Async projected EF queries (`IsActive == true` only), City/Area/PIN-prefix/Status/Service(ANY/OR) filters, filter validation, stable order `BranchName, AtmId`, batch latest-cash enrichment via `ICashAvailabilityService.GetCurrentCashSnapshotsForAtmsAsync`, public details (returns `null` for inactive/missing), landing page recently updated active ATMs |
| `CashRadar/Controllers/AtmSearchController.cs` | Added | `[AllowAnonymous]` `GET /AtmSearch` and `GET /AtmSearch/Details/{id}` (`404` for `<= 0`, missing, or deactivated ATMs) |
| `CashRadar/Views/AtmSearch/_AtmCard.cshtml` | Added | Reusable card showing address, status, estimated cash (`Unknown (No update)` vs `₹0.00`), freshness badge, UTC timestamp, services, View Details link |
| `CashRadar/Views/AtmSearch/Index.cshtml` | Added | Public search form (`Match ANY selected service`), validation alerts, paginated cards preserving filters |
| `CashRadar/Views/AtmSearch/Details.cshtml` | Added | Public ATM details, denomination breakdown table, disclaimer, zero private user data, Customer-only future issue-report integration hook (no broken link) |
| `CashRadar/Controllers/HomeController.cs` | Modified | Injects `IAtmSearchService` so `GET /` renders search form + up to 6 recently updated active ATMs |
| `CashRadar/Views/Home/Index.cshtml` | Modified | Landing page with search card + recently updated active ATM cards |
| `CashRadar/DependencyInjection/AtmModuleServiceCollectionExtensions.cs` | Modified | Registers `IAtmSearchService` → `AtmSearchService` inside existing `AddAtmModule()` |

## Shared Handoff Contract (for Member 3 — Customer Issues & Reports)
- **Public details route:** `GET /AtmSearch/Details/{atmId}` (returns `404` for deactivated or missing ATMs; contains a commented Customer-only hook for Module 15: `<a asp-controller="Issue" asp-action="Create" asp-route-atmId="@Model.AtmId">`).
- **Latest snapshot query contract (from Module 7):** Inject `ICashAvailabilityService` and call:
  - `GetCurrentCashSnapshotAsync(long atmId)` → `CurrentCashSnapshotDto`
  - `GetCurrentCashSnapshotsForAtmsAsync(IReadOnlyCollection<long> atmIds)` → `IReadOnlyDictionary<long, CurrentCashSnapshotDto>`
  - `TotalEstimatedCash == null` (`FreshnessStatus.NotAvailable`) means **no snapshot recorded yet** — never substitute `0.00m`, and never sum old snapshots.

## Request Flow
- `GET /` (`HomeController.Index`) → `IAtmSearchService.GetLandingPageAsync(6)` → service checkboxes + top 6 recently updated `IsActive` ATMs + batch latest cash snapshot.
- `GET /AtmSearch` (`AtmSearchController.Index`, `[AllowAnonymous]`) → `IAtmSearchService.SearchAsync(criteria)` → validates filters & caps pagination → single projected EF query (`IsActive == true`, `OrderBy(BranchName).ThenBy(AtmId)`) → batch `GetCurrentCashSnapshotsForAtmsAsync` (zero N+1).
- `GET /AtmSearch/Details/{id}` (`AtmSearchController.Details`, `[AllowAnonymous]`) → `GetPublicDetailsAsync(id)` → `IsActive` check (`404` otherwise) → `GetCurrentCashSnapshotAsync(id)` with denomination breakdown.

## DB Changes
- **None.** No migrations created or edited.

## Commands Actually Run & Results
| Command | Result |
|---|---|
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore -o <scratch>\build-m8` | **Succeeded** — `0 Warning(s), 0 Error(s)` (17.26s) |
| Automated unit/integration tests | **Not run** — no test project exists in `CashRadar.slnx` |

## Test Cases & Status
| # | Type | Scenario | Expected | Actual Status |
|---|---|---|---|---|
| 1 | Build | Isolated compile | `0 Warning(s), 0 Error(s)` | **PASS** |
| 2 | Auth / Public | Guest visits `/`, `/AtmSearch`, `/AtmSearch/Details/{activeId}` | HTTP 200; no login required | **Awaiting manual team test** |
| 3 | Filter | City / Area / PIN prefix / exact PIN | Matching active ATMs only | **Awaiting manual team test** |
| 4 | Filter | Default `StatusFilter` vs `OutOfService` vs `All` | Defaults to `Active`; explicit selection works | **Awaiting manual team test** |
| 5 | Filter | Select 2 services (e.g. Cash Deposit + PIN Change) | Returns ATMs matching **ANY** selected service (OR logic) | **Awaiting manual team test** |
| 6 | Validation | Invalid PIN (`abc`), invalid status (`Bad`), unknown `ServiceIds=99999`, `PageSize=999` | Friendly warning banner; `PageSize` capped at `24`; no 500 error | **Awaiting manual team test** |
| 7 | Pagination | > 6 active ATMs, click Page 2 / Next | 6 per page, stable order `BranchName, AtmId`, query filters preserved | **Awaiting manual team test** |
| 8 | Soft Active | Deactivate an ATM in `/AdminAtm`, then search & open `/AtmSearch/Details/{id}` | Hidden from landing/search; Details returns HTTP `404` | **Awaiting manual team test** |
| 9 | Invalid ID | `/AtmSearch/Details/0`, `/-1`, `/999999` | HTTP `404` | **Awaiting manual team test** |
| 10 | Cash / Freshness | Record cash update, reload Search/Details; test no-update vs `₹0.00` vs >24h old | Latest snapshot reflected (not summed); `Unknown` distinct from `₹0.00`; breakdown accurate | **Awaiting manual team test** |
| 11 | Privacy | Inspect HTML/source of Search, Home, and Details | Zero `UpdatedByUserId`, email, name, hash, or token leaked | **Awaiting manual team test** |
| 12 | Role Hook | Compare `/AtmSearch/Details/{id}` as Guest, OpsAdmin, and Customer | Only signed-in Customer sees the future issue-report card (no broken link) | **Awaiting manual team test** |

## Known Issues / Limitations
1. **`Program.cs` DI call still pending:** Because `HomeController` now injects `IAtmSearchService`, even `GET /` requires Vaishnavi to add `builder.Services.AddAtmModule();` in `Program.cs` before launching the app.
2. **Optional nav link in `_Layout.cshtml`:** Ask Vaishnavi to add a public **Find ATMs** link (`asp-controller="AtmSearch" asp-action="Index"`).
3. **Member 3 issue route not merged yet:** Customer-only card on `Details.cshtml` shows an informational placeholder with the exact commented `<a asp-controller="Issue" asp-action="Create" ...>` hook ready for Module 15 (no dead 404 link).
4. **Modules 6 & 7 still uncommitted** in this working tree alongside Module 8.

## Suggested Commit Message
`Implement public ATM search, landing page, and details (Module 8)`
