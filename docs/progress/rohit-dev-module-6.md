# Module 6 Progress — ATM Service Management

- **Branch:** `rohit-dev` (assigned branch per guide: `feature/atm-cash`)
- **Owner:** Member 2 (ATM, Services, Cash & REST API)
- **Status:** `AWAITING_TEAM_TEST` (pending Coordinator DI registration `builder.Services.AddAtmModule();` in `Program.cs`, stopping running app before VS rebuild, and manual team test)
- **Date:** 2026-12-31

## Goal
Reuse existing `AtmServiceType`, `AtmServiceMapping` (composite PK `AtmId + ServiceId`, `DeleteBehavior.Restrict`), and seeded master services (`Cash Withdrawal`, `Balance Enquiry`, `Cash Deposit`, `Mini Statement`, `PIN Change`) to implement:
1. Supported-service checkbox assignment on ATM Create and Edit forms with existing selections preserved.
2. Strict server-side validation rejecting invalid (`<= 0`), duplicate, and unknown service IDs.
3. Atomic persistence of ATM + service mapping changes + `AuditLog` entries in the same DB transaction.
4. Supported service labels displayed on the ATM list (`/AdminAtm`).
5. Safe service-type master management (`/AdminAtm/Services`: List, Add, Rename; **no hard-delete**) protected by `OpsAdminOrSysAdmin` and anti-forgery.

## Prerequisites
- Module 5 committed on `rohit-dev` (`3b4a023 module 5 completed`).
- Module 4 schema (`AtmServiceTypes`, `AtmServiceMappings` + `DomainMasterSeeder`) merged and intact.
- **Still pending before runtime testing:**
  - Member 1 (Vaishnavi) still needs to add `builder.Services.AddAtmModule();` to `CashRadar/Program.cs` (no new DI call required for Module 6 — it reuses the same `AddAtmModule()` extension).

## Files Added / Modified (No Shared Files or Migrations Modified)
| File | Action | Purpose |
|---|---|---|
| `CashRadar/ViewModels/Atm/ServiceSelectionViewModel.cs` | Added | `ServiceCheckboxOptionViewModel`, `AtmServiceTypeItemViewModel`, `AtmServiceTypeFormViewModel`, `AtmServiceTypesPageViewModel` |
| `CashRadar/ViewModels/Atm/AtmFormViewModel.cs` | Modified | Added `SelectedServiceIds` (posted checkbox values) and `AvailableServices` (display-only) |
| `CashRadar/ViewModels/Atm/AtmListViewModel.cs` | Modified | Added `SupportedServices` list of assigned service names |
| `CashRadar/Repositories/IAtmRepository.cs` & `AtmRepository.cs` | Modified | Added service-type list/usage/lookup/exists/add and ATM mapping query/add/remove methods; included `ServiceMappings.ServiceType` in `GetAllAsync` |
| `CashRadar/Services/IAtmService.cs` & `AtmService.cs` | Modified | Added `GetServiceCheckboxOptionsAsync`, `GetServiceTypesPageAsync`, `CreateServiceTypeAsync`, `RenameServiceTypeAsync`; strict `ValidateSelectedServicesAsync` (invalid/duplicate/unknown); explicit `AllowEmptyServiceSelection = true`; atomic mapping create/diff + `AuditLog` inside existing transaction; `RowVersion` check protecting mapping-only edits |
| `CashRadar/Controllers/AdminAtmController.cs` | Modified | Extended existing controller (no duplicate controller): binds `SelectedServiceIds`, preserves checkbox selections on validation errors, adds `GET /AdminAtm/Services`, `POST /AdminAtm/CreateService`, `POST /AdminAtm/RenameService/{id}` (no delete endpoint) |
| `CashRadar/Views/AdminAtm/_AtmFormFields.cshtml` | Modified | Renders available services as Bootstrap 5 checkboxes preserving selections |
| `CashRadar/Views/AdminAtm/Index.cshtml` | Modified | Displays **Supported Services** badges per ATM and **Manage Services** button |
| `CashRadar/Views/AdminAtm/Services.cshtml` | Added | Master service type list (with assigned ATM count), Add form, inline Rename form, no hard delete |

## Request & Transaction Flow
- **ATM Create/Edit with services:** `AdminAtmController` (`OpsAdminOrSysAdmin`, `[ValidateAntiForgeryToken]`, `[Bind]`) → `AtmService.ValidateSelectedServicesAsync` (rejects `<= 0`, duplicates, unknown IDs) → single DB transaction (`Atm` insert/update + `AtmServiceMappings` insert/diff + `IAuditService.StageAsync` with service names) → `SaveChangesAsync` → `CommitAsync`.
- **Service Master Add/Rename:** `AdminAtmController` (`OpsAdminOrSysAdmin`, `[ValidateAntiForgeryToken]`) → `AtmService` (trim, length, uniqueness check + SQL `2601`/`2627` catch) → transaction (`AtmServiceTypes` insert/update + `AuditLog` with `CREATE_ATM_SERVICE_TYPE` / `UPDATE_ATM_SERVICE_TYPE`).

## DB Changes
- **None.** No migrations created or edited. Reuses existing `dbo.AtmServiceTypes`, `dbo.AtmServiceMappings` (composite PK `AtmId + ServiceId`, `DeleteBehavior.Restrict`), and `dbo.AuditLogs`.

## Commands Actually Run & Results
| Command | Result |
|---|---|
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore` (default output) | Caught `CS0162` warning on `const bool AllowEmptyServiceSelection` (now fixed) + `MSB3027`/`MSB3021` file lock because `bin\Debug\net10.0\CashRadar.exe` is currently running on host |
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore -o <scratch>\build-m6` (after changing to `static readonly bool`) | **Succeeded** — `0 Warning(s), 0 Error(s)` (5.81s) |
| Automated unit/integration tests | **Not run** — no test project exists in `CashRadar.slnx` |

## Test Cases & Status
| # | Type | Scenario | Expected | Actual Status |
|---|---|---|---|---|
| 1 | Build | Isolated compile after CS0162 fix | `0 Warning(s), 0 Error(s)` | **PASS** |
| 2 | Positive | Open `/AdminAtm/Services` | Displays 5 seeded services (`Balance Enquiry`, `Cash Deposit`, `Cash Withdrawal`, `Mini Statement`, `PIN Change`) with ATM counts | **Awaiting manual team test** |
| 3 | Positive | Create ATM with 3 services checked | ATM + 3 `AtmServiceMappings` rows saved atomically; `CREATE_ATM` audit lists service names; Index shows 3 badges | **Awaiting manual team test** |
| 4 | Positive | Reopen `/AdminAtm/Edit/{id}` | Same 3 checkboxes pre-checked | **Awaiting manual team test** |
| 5 | Positive | Edit selections (add 1, remove 1) and save | Mapping rows updated atomically; `UPDATE_ATM` audit logs `added services` / `removed services`; Index badges match | **Awaiting manual team test** |
| 6 | Positive | Clear all checkboxes and save (`AllowEmptyServiceSelection = true`) | All `AtmServiceMappings` rows removed for ATM; Index shows `None` | **Awaiting manual team test** |
| 7 | Negative | Tampered POST with unknown `SelectedServiceIds=99999` | Rejected (`One or more selected services do not exist.`); nothing saved; valid selections preserved | **Awaiting manual team test** |
| 8 | Negative | Tampered POST with duplicate `SelectedServiceIds=1&SelectedServiceIds=1` or `0`/`-1` | Rejected (`Duplicate service selections...` / `invalid`); nothing saved | **Awaiting manual team test** |
| 9 | Auth | Guest / Customer accesses `/AdminAtm/Services` or POSTs `CreateService` / `RenameService` | Guest → Login; Customer → AccessDenied (403) | **Awaiting manual team test** |
| 10 | Integrity | Add duplicate service name or rename to existing name | Rejected cleanly (no 500, no duplicate row) | **Awaiting manual team test** |
| 11 | Integrity | Rename a referenced service | Updates `ServiceName`; all ATM mappings still linked via `ServiceId`; badges reflect new name; no hard-delete endpoint exists | **Awaiting manual team test** |
| 12 | Concurrency | Two Edit tabs open; Tab 1 saves scalar edit, Tab 2 submits service-only edit | Tab 2 rejected with concurrency conflict message (`RowVersion` check before mapping changes) | **Awaiting manual team test** |

## Known Issues / Assumptions
1. **Empty service selection rule:** `AllowEmptyServiceSelection` is set to `true` (`static readonly bool` in `AtmService.cs`) so ATMs may have 0 services / be cleared. Confirm with the team — flip to `false` if every ATM must have ≥1 service.
2. **DI registration still missing in `Program.cs`:** Per branch policy, `Program.cs` was not modified. `/AdminAtm` and `/AdminAtm/Services` require Vaishnavi to add `builder.Services.AddAtmModule();` in `Program.cs`.
3. **Running `CashRadar.exe` lock:** Stop the running app in Visual Studio before rebuilding with `Ctrl+Shift+B`.
4. **Module-local audit action strings:** Uses `"CREATE_ATM_SERVICE_TYPE"` and `"UPDATE_ATM_SERVICE_TYPE"` (without editing Vaishnavi's `AuditActions.cs`).

## Suggested Commit Message
`Implement ATM service types and supported-service assignment (Module 6)`
