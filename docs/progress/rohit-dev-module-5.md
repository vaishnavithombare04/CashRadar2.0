# Module 5 Progress — ATM Management (OpsAdmin / SysAdmin)

- **Branch:** `rohit-dev` (assigned branch per guide: `feature/atm-cash`)
- **Owner:** Member 2 (ATM, Services, Cash & REST API)
- **Status:** `AWAITING_TEAM_TEST` (pending Coordinator DI registration in `Program.cs`, optional nav link in `_Layout.cshtml`, local DB migration check, and manual team test)
- **Date:** 2026-12-31

## Goal
Implement ATM master-data management for `OpsAdmin` and `SysAdmin` reusing the merged Module 4 `Atm` entity, `OperationalStatus` enum, `ApplicationDbContext`, `IAuditService`, and `AuditActions` — with **no** new migrations, **no** edits to shared files owned by Member 1, and **no** cash/service-mapping/search features yet. Expose the active-ATM read contract for Member 3's customer issue selection.

## Prerequisites (Verified in Repo)
- `0a09d0a` merged `origin/vaish` (Modules 2, 3, and 4) into `rohit-dev`:
  - `ApplicationUser`, `AppRoles`, `AppPolicies.OpsAdminOrSysAdmin`
  - `Atm`, `OperationalStatus`, `AtmConfiguration` (unique `IX_Atms_AtmCode`, `RowVersion`)
  - `ApplicationDbContext` (`Atms`, `AuditLogs`)
  - `IAuditService` / `AuditService` + `AuditActions`
  - Migrations: `CreateIdentitySchema`, `AddApplicationUser`, `AddDomainSchema`
- **Still pending before runtime test:**
  1. Member 1 (Vaishnavi) must add `builder.Services.AddAtmModule();` in `CashRadar/Program.cs` (and optional nav link in `Views/Shared/_Layout.cshtml`).
  2. Each developer must run `Update-Database` in Visual Studio PMC to ensure `AddApplicationUser` and `AddDomainSchema` are applied locally.

## Files Added (No Shared Files Modified)
| File | Purpose |
|---|---|
| `CashRadar/Repositories/IAtmRepository.cs` | Repository contract for ATM queries, active-ATM selection, ID lookup, duplicate code check, and add |
| `CashRadar/Repositories/AtmRepository.cs` | EF Core async implementation reusing `ApplicationDbContext` (`AsNoTracking` for reads) |
| `CashRadar/ViewModels/Atm/AtmFormViewModel.cs` | Create/Edit form ViewModel (excludes server-controlled `AtmId`, `IsActive`, `CreatedAtUtc`; includes Base64 `RowVersion` for Edit concurrency) |
| `CashRadar/ViewModels/Atm/AtmListViewModel.cs` | `AtmListItemViewModel`, `AtmListViewModel` (filters + items), and `ActiveAtmOptionDto` (handoff contract for Member 3) |
| `CashRadar/Services/AtmOperationResult.cs` | Typed result wrapper (`Validation`, `DuplicateCode`, `NotFound`, `ConcurrencyConflict`) |
| `CashRadar/Services/IAtmService.cs` | Service contract including `GetActiveAtmsForIssueSelectionAsync()` for Member 3 |
| `CashRadar/Services/AtmService.cs` | Normalization/trim/uppercase code, required/regex/enum validation, duplicate check + SQL 2601/2627 handling, optimistic concurrency (`RowVersion`), atomic DB transactions with `IAuditService.StageAsync(...)`, explicit property mapping (no over-posting), no hard delete |
| `CashRadar/DependencyInjection/AtmModuleServiceCollectionExtensions.cs` | Per-feature DI extension (`services.AddAtmModule()`) |
| `CashRadar/Controllers/AdminAtmController.cs` | `[Authorize(Policy = AppPolicies.OpsAdminOrSysAdmin)]`, `[ValidateAntiForgeryToken]` on all POSTs, `[Bind(...)]`, server-derived actor ID from `ClaimTypes.NameIdentifier`, invalid ID checks, PRG + `TempData` feedback |
| `CashRadar/Views/AdminAtm/_AtmFormFields.cshtml` | Shared ATM form inputs partial (Bootstrap 5 + validation messages) |
| `CashRadar/Views/AdminAtm/Index.cshtml` | List + GET filter bar + Edit link + inline Change Status POST + soft Deactivate/Reactivate POST |
| `CashRadar/Views/AdminAtm/Create.cshtml` | Create ATM form with anti-forgery & unobtrusive validation |
| `CashRadar/Views/AdminAtm/Edit.cshtml` | Edit ATM form with hidden `RowVersion`, Reload Latest button, anti-forgery & validation |

## Shared-File Registration Requests for Coordinator (Member 1 — Vaishnavi)
1. **`CashRadar/Program.cs`** (required before running `/AdminAtm`):
   ```csharp
   using CashRadar.DependencyInjection;
   // ...
   builder.Services.AddAtmModule();
   ```
2. **`CashRadar/Views/Shared/_Layout.cshtml`** (optional nav link inside `OpsAdmin || SysAdmin` block):
   ```html
   <li class="nav-item">
       <a class="nav-link text-dark" asp-area="" asp-controller="AdminAtm" asp-action="Index">Manage ATMs</a>
   </li>
   ```

## Active-ATM Read Contract Handoff (for Member 3)
- Inject `IAtmService` and call:
  ```csharp
  IReadOnlyList<ActiveAtmOptionDto> atms = await _atmService.GetActiveAtmsForIssueSelectionAsync(cancellationToken);
  ```
- Returns soft-active ATMs (`IsActive = true`) ordered by `City`, `BranchName`, `AtmCode`, carrying `(AtmId, AtmCode, BranchName, Area, City, PinCode, OperationalStatus)` so customers can report `AtmOutOfService` / `CashUnavailable` issues against enabled ATMs.

## Request & Transaction Flow
- `AdminAtmController` (`OpsAdminOrSysAdmin`, `[ValidateAntiForgeryToken]`, `[Bind]`, actor from `ClaimTypes.NameIdentifier`)
  → `AtmService` (trim/uppercase/validate → check duplicate code → `CreateExecutionStrategy` + `BeginTransactionAsync` → `SaveChangesAsync` to persist/generate `AtmId` on create → `IAuditService.StageAsync(...)` → `SaveChangesAsync` → `CommitAsync`)
  → `AtmRepository` → `ApplicationDbContext` → SQL Server (`Atms` + `AuditLogs`).
- All write exceptions (`DbUpdateConcurrencyException`, SQL `2601`/`2627` unique violation) roll back cleanly and return friendly errors.

## DB Changes
- **None.** No migrations created or modified. Reuses `dbo.Atms` and `dbo.AuditLogs` from `AddDomainSchema`.

## Commands Actually Run & Results
| Command | Result |
|---|---|
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore` (initial) | **Succeeded** — `0 Warning(s), 0 Error(s)` (13.21s) |
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore` (after Razor alert/confirm edits) | **Succeeded** — `0 Warning(s), 0 Error(s)` (40.34s) |
| Automated unit/integration tests | **Not run** — no test project exists in `CashRadar.slnx` yet (avoided modifying shared `.slnx` or adding NuGet packages without approval) |

## Test Cases & Status
| # | Type | Scenario | Expected | Actual Status |
|---|---|---|---|---|
| 1 | Auth | Guest visits `/AdminAtm` | Redirects to `/Account/Login` | **Awaiting manual team test** |
| 2 | Auth | Customer visits `/AdminAtm`, `/AdminAtm/Create`, or POSTs | Redirects to `/Account/AccessDenied` (403) | **Awaiting manual team test** |
| 3 | Auth | OpsAdmin & SysAdmin visit `/AdminAtm` | HTTP 200 list view | **Awaiting manual team test** |
| 4 | Positive | Create ` atm-pun-test01 ` with valid fields & `Active` | Saved as `ATM-PUN-TEST01`, `IsActive = 1`, PRG redirect, `CREATE_ATM` audit row with real `AtmId` and actor ID | **Awaiting manual team test** |
| 5 | Negative | Create duplicate `ATM-PUN-TEST01` (or lowercase `atm-pun-test01`) | Rejected cleanly with field error; no duplicate row, no audit row | **Awaiting manual team test** |
| 6 | Negative | Create/Edit with missing required fields or invalid 5-digit/alpha PIN | Client & server validation errors; nothing saved | **Awaiting manual team test** |
| 7 | Negative | Tampered `OperationalStatus=999` POST | Rejected (`Select a valid operational status.` / invalid status) | **Awaiting manual team test** |
| 8 | Negative | `/AdminAtm/Edit/0`, `/AdminAtm/Edit/-1`, `/AdminAtm/Edit/999999` | HTTP 400 (`<= 0`) or HTTP 404 (not found) | **Awaiting manual team test** |
| 9 | Positive | Edit branch/location/status & save | Updated row, `UPDATE_ATM` audit row with change summary; `CreatedAtUtc` and `IsActive` unchanged | **Awaiting manual team test** |
| 10 | Concurrency | Open Edit in two tabs, save Tab 1, then save Tab 2 | Tab 2 rejected cleanly with concurrency conflict message (no lost update) | **Awaiting manual team test** |
| 11 | Positive | Change operational status inline (`Active` → `OutOfService`) | Status updated, `ATM_STATUS_CHANGE` audit row | **Awaiting manual team test** |
| 12 | Positive | Deactivate then Reactivate ATM | Row retained (`IsActive = 0` then `1`); `DEACTIVATE_ATM` and `ACTIVATE_ATM` audit rows; no hard delete | **Awaiting manual team test** |
| 13 | Security | Over-posting `IsActive=false` or `CreatedAtUtc` on Create/Edit | Ignored by `[Bind]` and explicit service mapping | **Awaiting manual team test** |
| 14 | Data Integrity | Check `dbo.Atms` & `dbo.AuditLogs` in SSMS / SQL Server Object Explorer | Exact normalized values, UTC timestamps, valid `ActorUserId` FK | **Awaiting manual team test** |

## Known Issues / Limitations
1. **DI hook not yet added to `Program.cs`:** Per branch ownership rules, `Program.cs` and `_Layout.cshtml` were NOT edited. Requests to `/AdminAtm` will throw a DI resolution error (`Unable to resolve service for type 'CashRadar.Services.IAtmService'`) until Vaishnavi adds `builder.Services.AddAtmModule();` in `Program.cs`.
2. **No automated test project yet:** `CashRadar.slnx` contains only the web project; adding an xUnit test project requires coordinator agreement on `.slnx` and NuGet packages.
3. **PIN regex rule:** `PinCode` enforces 6 digits (`^\d{6}$`) matching Indian postal codes; confirm with team if non-6-digit codes are ever needed (DB column allows `nvarchar(10)`).
4. **Branch name mismatch:** Work done on `rohit-dev` because `develop` and `feature/atm-cash` do not exist yet.

## Suggested Commit Message
`Implement admin ATM management (Module 5)`
