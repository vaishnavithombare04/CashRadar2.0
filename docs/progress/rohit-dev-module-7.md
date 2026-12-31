# Module 7 Progress — Cash Transactions and History

- **Branch:** `rohit-dev` (assigned branch per guide: `feature/atm-cash`)
- **Owner:** Member 2 (ATM, Services, Cash & REST API)
- **Status:** `AWAITING_TEAM_TEST` (pending Coordinator DI call `builder.Services.AddAtmModule();` in `Program.cs`, stopping running app before VS rebuild, and manual team test)
- **Date:** 2026-12-31

## Goal
Implement immutable estimated cash snapshot transactions (deposits & withdrawals), denomination validation, 24-hour UTC freshness calculation, concurrency protection, admin history, and the public-facing latest-cash read contract — reusing `CashDenomination`, `CashUpdate`, `CashUpdateDetail`, `IAuditService`, and `AuditActions.UpdateCash` with **no** new migrations and **no** edits to shared files.

## Prerequisites
- Module 5 committed (`3b4a023`); Module 6 currently implemented in working tree (awaiting commit/manual test).
- `AddDomainSchema` tables (`CashDenominations` seeded with `100`, `200`, `500`, `CashUpdates`, `CashUpdateDetails`, `AuditLogs`) intact.
- **Still pending before runtime testing:** Member 1 (Vaishnavi) must add `builder.Services.AddAtmModule();` in `CashRadar/Program.cs` (single line registers Modules 5, 6, and 7).

## Files Added / Modified (No Shared Files or Migrations Modified)
| File | Action | Purpose |
|---|---|---|
| `CashRadar/ViewModels/Cash/CashViewModels.cs` | Added | `CashDenominationBreakdownDto`, `CurrentCashSnapshotDto`, `CashDenominationEntryViewModel`, `CashUpdateViewModel`, `CashHistoryItemViewModel`, `CashHistoryViewModel`, `CashOverviewItemViewModel`, `CashOverviewViewModel` |
| `CashRadar/Repositories/ICashRepository.cs` & `CashRepository.cs` | Added | Active/trusted denomination queries, latest snapshot (`UpdateTimeUtc DESC, CashUpdateId DESC`), batch latest snapshot query for reports/search, history query, parameterized `UPDLOCK, HOLDLOCK` row lock on `dbo.Atms`, add-only immutable snapshot save |
| `CashRadar/Services/ICashFreshnessService.cs` & `CashFreshnessService.cs` | Added | 24-hour UTC freshness evaluator (`RecentlyUpdated`, `Outdated`, `NotAvailable` when null) plus display label/badge helpers |
| `CashRadar/Services/CashOperationResult.cs` | Added | Typed result wrapper (`Validation`, `NotFound`, `InsufficientNotes`, `ConcurrencyConflict`, `Overflow`) |
| `CashRadar/Services/ICashAvailabilityService.cs` & `CashAvailabilityService.cs` | Added | Trusted DB denomination validation (rejects invalid/duplicate/unknown/inactive), checked `decimal(12,2)` arithmetic, deposit add / withdrawal subtract with insufficient-note rejection, full snapshot union (retains unchanged & previously represented denominations), `Serializable` + `UPDLOCK, HOLDLOCK` + `ExpectedLatestCashUpdateId` stale-form check, atomic snapshot + `UPDATE_CASH` audit commit, safe actor display, public/reporting latest-cash contracts |
| `CashRadar/Controllers/CashController.cs` | Added | `[Authorize(Policy = AppPolicies.OpsAdminOrSysAdmin)]`, `[ValidateAntiForgeryToken]` on POST, `[Bind(...)]`, server-derived actor ID, `Index`, `Update` (GET/POST), `History` (GET), PRG + `TempData` |
| `CashRadar/Views/Cash/Index.cshtml`, `Update.cshtml`, `History.cshtml` | Added | Bootstrap 5 Razor views clearly distinguishing `Unknown (No update)` from `₹0.00`, labeling balances as **estimated (not a banking transaction)**, showing UTC timestamps, 24h freshness badges, prior note counts, and immutable history newest first |
| `CashRadar/DependencyInjection/AtmModuleServiceCollectionExtensions.cs` | Modified | Registers `ICashRepository`, `ICashFreshnessService` (singleton), and `ICashAvailabilityService` inside existing `AddAtmModule()` |
| `CashRadar/Views/AdminAtm/Index.cshtml` | Modified | Adds quick **Cash** and **History** links per ATM |

## Shared Handoff Contract (for Module 8 & Member 3 Dashboard/Reports)
Inject `ICashAvailabilityService`:
- Single ATM latest snapshot: `Task<CurrentCashSnapshotDto> GetCurrentCashSnapshotAsync(long atmId, CancellationToken ct = default)`
- Batch latest snapshots: `Task<IReadOnlyDictionary<long, CurrentCashSnapshotDto>> GetCurrentCashSnapshotsForAtmsAsync(IReadOnlyCollection<long> atmIds, CancellationToken ct = default)`
- `TotalEstimatedCash == null` and `FreshnessStatus == FreshnessStatus.NotAvailable` mean **never updated** (distinct from `0.00m`!). Never sums historical snapshots.

## Request & Transaction Flow
`CashController` (`OpsAdminOrSysAdmin`, `[ValidateAntiForgeryToken]`, `[Bind]`, actor from `ClaimTypes.NameIdentifier`)
→ `CashAvailabilityService` (pre-validate enum, remarks, non-negative counts, total moved > 0, no duplicates, trusted active DB denominations)
→ `CreateExecutionStrategy` + `BeginTransactionAsync(IsolationLevel.Serializable)`
→ `CashRepository.LockAtmForCashUpdateAsync(atmId)` (`WITH (UPDLOCK, HOLDLOCK)`)
→ read `latestSnapshot` (`UpdateTimeUtc DESC, CashUpdateId DESC`) → verify `ExpectedLatestCashUpdateId == latestSnapshot?.CashUpdateId`
→ build union of `activeDenominations ∪ priorSnapshotDetails` with checked `decimal(12,2)` arithmetic
→ insert immutable `CashUpdate` + `CashUpdateDetail` rows → `SaveChangesAsync()`
→ `IAuditService.StageAsync(AuditActions.UpdateCash, "CashUpdate", cashUpdateId, safeDetails, actorUserId)`
→ `SaveChangesAsync()` → `CommitAsync()`.

## DB Changes
- **None.** No migrations created or edited. Reuses `dbo.CashDenominations`, `dbo.CashUpdates`, `dbo.CashUpdateDetails`, and `dbo.AuditLogs`.

## Commands Actually Run & Results
| Command | Result |
|---|---|
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore -o <scratch>\build-m7` (initial) | Caught 1 error: missing `using CashRadar.Models;` in `CashAvailabilityService.cs` |
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore -o <scratch>\build-m7` (after fix) | **Succeeded** — `0 Warning(s), 0 Error(s)` (12.01s) |
| Automated unit/integration tests | **Not run** — no test project exists in `CashRadar.slnx` |

## Test Cases & Status
| # | Type | Scenario | Expected | Actual Status |
|---|---|---|---|---|
| 1 | Build | Isolated compile after `using` fix | `0 Warning(s), 0 Error(s)` | **PASS** |
| 2 | Positive | Deposit `100` × `₹500` | Snapshot total = `50,000.00`, `RecentlyUpdated`, `UPDATE_CASH` audit row | **Awaiting manual team test** |
| 3 | Positive | Deposit `20` × `₹500` | Snapshot total = `60,000.00` (`500` = `120` notes); prior snapshot unchanged | **Awaiting manual team test** |
| 4 | Positive | Withdraw `10` × `₹500` | Snapshot total = `55,000.00` (`500` = `110` notes); prior snapshots unchanged | **Awaiting manual team test** |
| 5 | Negative | Withdraw `111` × `₹500` | Rejected (`Insufficient ₹500 notes: available 110, requested withdrawal 111.`); no new snapshot/audit | **Awaiting manual team test** |
| 6 | Positive | Partial entry (e.g., deposit `5` × `₹100` while omitting `₹200` and `₹500`) | New snapshot retains `₹500` (`110` notes) & `₹200` (`0` notes) alongside `₹100` (`5` notes) = `55,500.00` | **Awaiting manual team test** |
| 7 | Negative | Zero transaction (all counts `0`) | Rejected (`Enter at least one note to deposit or withdraw.`) | **Awaiting manual team test** |
| 8 | Negative | Duplicate, unknown (`99999`), or inactive denomination ID | Rejected cleanly; posted `DenominationValue` / totals ignored | **Awaiting manual team test** |
| 9 | Negative | Negative count (`-5`) or extreme count (`999999999` × `₹500`) | Rejected cleanly (validation / overflow message); no 500 error | **Awaiting manual team test** |
| 10 | Concurrency | Two Update tabs open; save Tab 1, then submit Tab 2 | Tab 2 rejected with stale balance concurrency conflict message | **Awaiting manual team test** |
| 11 | Freshness | No snapshot vs recent (<24h) vs old (>24h via SQL test update) | `NotAvailable` (`Unknown`), `RecentlyUpdated`, `Outdated (>24h)`; `0.00` displayed distinctly from `Unknown` | **Awaiting manual team test** |
| 12 | Auth | Guest / Customer accesses `/Cash`, `/Cash/Update/{id}`, `/Cash/History/{id}` or POSTs | Guest → Login; Customer → AccessDenied (403) | **Awaiting manual team test** |
| 13 | Data | Verify `dbo.CashUpdates`, `dbo.CashUpdateDetails`, `dbo.AuditLogs` | Immutable rows, `decimal(12,2)` totals, UTC timestamps, valid actor FK, no old row mutated/deleted | **Awaiting manual team test** |

## Known Issues / Limitations
1. **DI hook still pending in `Program.cs`:** Vaishnavi must add `builder.Services.AddAtmModule();` (registers Modules 5, 6, and 7 together) before runtime testing.
2. **Module 6 uncommitted:** Module 6 changes remain in the working tree alongside Module 7. Review carefully in Git Changes before committing.
3. **Optional nav link in `_Layout.cshtml`:** Ask Vaishnavi if she wants a top-nav **Cash** link inside the `OpsAdmin || SysAdmin` block (`asp-controller="Cash" asp-action="Index"`).
4. **No automated test project yet:** xUnit tests were not added because `CashRadar.slnx` has no test project yet.

## Suggested Commit Message
`Implement immutable cash snapshot transactions and history (Module 7)`
