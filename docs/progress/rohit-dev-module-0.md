# Module 0 — Project and Git Baseline Verification

- **Status:** `AWAITING_TEAM_TEST` (not `TEAM_APPROVED` yet)
- **Active branch checked:** `rohit-dev` (tracks `origin/rohit-dev`, ahead by 1 commit: `70c116e Modue distributed`)
- **Expected assigned branch (per guide):** `feature/atm-cash` (does not exist yet locally or on `origin`)
- **Expected integration branch (per guide):** `develop` (does not exist yet locally or on `origin`)
- **Date:** 2026-12-31

## Goal
Verify the existing CashRadar 2.0 project structure, target framework, MVC + Identity + initial migration baseline, `.gitignore`, tracked files, build status, and Git branch setup — without scaffolding a new solution, modifying app code, or performing Git remote mutations.

## Prerequisites
- Existing repository `https://github.com/vaishnavithombare04/CashRadar2.0.git` cloned locally: **Present**

## Verified Files (Inspection Only — Unmodified)
| Path | Purpose / Finding |
|---|---|
| `.gitignore` | Present at repo root; ignores `.vs/`, `*.user`, `*.suo`, `*.rsuser`, `[Bb]in/`, `[Oo]bj/`, `[Dd]ebug/`, `[Rr]elease/`, `TestResults/`, `*.trx`, `*.coverage`, `*.mdf`, `*.ldf`, `*.db`, `*.db-shm`, `*.db-wal`, `.env`, `.env.*`, `secrets.json`, `appsettings.Local.json`, `*.log`, `Thumbs.db`, `.DS_Store` |
| `CashRadar/CashRadar.slnx` | Solution file pointing to `CashRadar.csproj` |
| `CashRadar/CashRadar.csproj` | Targets `net10.0`, `Nullable=enable`, `ImplicitUsings=enable`, `UserSecretsId` configured (value not inspected/printed), EF/Identity packages all at `10.0.16` |
| `CashRadar/Program.cs` | ASP.NET Core MVC + `ApplicationDbContext` (`UseSqlServer`) + `AddDefaultIdentity<IdentityUser>` (`RequireConfirmedAccount = true`) + `MapControllerRoute` + `MapRazorPages` |
| `CashRadar/appsettings.json` | `DefaultConnection` points to `(localdb)\MSSQLLocalDB`, database `CashRadarDB`, `Trusted_Connection=True` (also has a commented-out original template block at the top) |
| `CashRadar/appsettings.Development.json` | Standard logging configuration only |
| `CashRadar/Properties/launchSettings.json` | `http`: `http://localhost:5209`; `https`: `https://localhost:7115;http://localhost:5209` |
| `CashRadar/Data/ApplicationDbContext.cs` | Extends `IdentityDbContext` (baseline only; no domain `DbSet`s yet) |
| `CashRadar/Data/Migrations/00000000000000_CreateIdentitySchema.cs` (+ `.Designer.cs`, `ApplicationDbContextModelSnapshot.cs`) | Initial Identity migration intact (`Up` creates 7 Identity tables + indexes; `Down` drops them) |
| `CashRadar/Controllers/HomeController.cs` | Baseline `Index`, `Privacy`, `Error` actions |
| `CashRadar/Models/ErrorViewModel.cs` | Baseline error view model |
| `CashRadar/Views/` | Standard MVC layout, `_LoginPartial` (Register/Login/Logout/Manage), `_ValidationScriptsPartial`, `Home/Index`, `Home/Privacy`, `Shared/Error` |
| `CashRadar/Areas/Identity/Pages/_ViewStart.cshtml` | Sets layout to `/Views/Shared/_Layout.cshtml` |

## Code / Request Flow (Current Baseline)
- `Program.cs` wires `ApplicationDbContext` (SQL Server LocalDB) → `AddDefaultIdentity<IdentityUser>` → `AddControllersWithViews()` → `UseHttpsRedirection()` → `UseRouting()` → `UseAuthorization()` → `MapStaticAssets()` → default MVC route (`{controller=Home}/{action=Index}/{id?}`) and Identity Razor Pages (`MapRazorPages()`).

## DB Changes
- None. (Database verification belongs to Module 1.)

## Commands Actually Run & Results
| Command | Result |
|---|---|
| `git status --short --branch` | Clean working tree; `## rohit-dev...origin/rohit-dev [ahead 1]` |
| `git branch -a` | Local: `main`, `* rohit-dev`, `vaish`. Remote: `origin/main`, `origin/vaish`, `origin/rohit-dev`, `origin/deepak`. |
| `git remote -v` | `origin` → `https://github.com/vaishnavithombare04/CashRadar2.0.git` |
| `git ls-files \| Select-String ...` | **No** `.vs/`, `bin/`, `obj/`, `*.user`, `*.suo`, `*.rsuser`, `*.mdf`, `*.ldf`, `*.db`, `*.bak`, `.env`, `secrets.json`, `appsettings.Local.json`, `*.pfx`, `*.pem`, `*.key`, or zip files tracked |
| `dotnet --version` / `dotnet --list-sdks` | SDK `11.0.101` installed |
| `dotnet --list-runtimes` | `Microsoft.AspNetCore.App` `10.0.16`, `11.0.1`; `Microsoft.NETCore.App` `5.0.14`, `8.0.21`, `10.0.8`, `10.0.16`, `11.0.1` |
| `dotnet build "CashRadar\CashRadar.csproj" --no-restore` (with telemetry opt-out in sandbox) | **Succeeded** — `0 Warning(s), 0 Error(s)` (17.91s; note MSBuild server fell back to in-process build inside sandbox) |

## Test Cases & Status
| # | Type | Scenario | Expected | Actual Status |
|---|---|---|---|---|
| 1 | Baseline | Solution & `net10.0` target present | `CashRadar.slnx` → `CashRadar.csproj` (`net10.0`) | **PASS** |
| 2 | Baseline | MVC template, Identity & initial migration present | `HomeController`, `_LoginPartial`, `ApplicationDbContext`, `CreateIdentitySchema` | **PASS** |
| 3 | Security | No build artifacts, DB files, or secrets tracked | `git ls-files` clean of forbidden patterns | **PASS** |
| 4 | Build | Project builds cleanly | `0 Error(s)` | **PASS** (`0 Warning(s), 0 Error(s)`) |
| 5 | Branch | Active branch is `feature/atm-cash` synced with `develop` | `develop` and `feature/atm-cash` exist & aligned | **FAIL / MISMATCH** (on `rohit-dev`; `develop` & `feature/atm-cash` do not exist) |
| 6 | Manual | Build & launch via Visual Studio `Ctrl+F5` | App opens cleanly in browser | **Awaiting manual team test** |
| 7 | Manual | Home page renders over HTTPS (`https://localhost:7115`) | HTTP 200, CashRadar welcome page | **Awaiting manual team test** |
| 8 | Manual | Register & Login links work | Navigate to `/Identity/Account/Register` and `/Identity/Account/Login` | **Awaiting manual team test** |
| 9 | Manual | Confirm no app runtime errors (separate from BrowserRefresh tooling logs) | Pages load cleanly; console/output checked | **Awaiting manual team test** |

## Manual Testing Checklist (Visual Studio)
- [ ] Open `CashRadar\CashRadar.slnx` in Visual Studio 2026 Community.
- [ ] Align branch naming with team (`develop` + `feature/atm-cash` vs keeping `rohit-dev`).
- [ ] Build Solution (`Ctrl+Shift+B`) → 0 errors.
- [ ] Run with `Ctrl+F5` using the `https` profile (`https://localhost:7115`). Trust the local ASP.NET Core dev certificate if prompted.
- [ ] Verify Home (`https://localhost:7115/`), Privacy (`https://localhost:7115/Home/Privacy`), Register (`https://localhost:7115/Identity/Account/Register`), and Login (`https://localhost:7115/Identity/Account/Login`).
- [ ] If BrowserRefresh / Hot Reload tooling messages appear in logs while pages work normally, treat them as tooling noise (not app errors).
- [ ] Check Git Changes shows no unintended artifacts (`bin`, `obj`, `.vs`, `*.user`, DB files, or secrets).

## Known Issues / Notes
1. **Branch mismatch:** `develop` and `feature/atm-cash` do not exist on `origin` or locally. Current branch is `rohit-dev` (1 commit ahead of `origin/rohit-dev`, commit `70c116e Modue distributed`, which is the same commit as `origin/vaish`).
2. **Commented block in `CashRadar/appsettings.json`:** Original template JSON is commented out with `//` above the active config. ASP.NET Core parses it fine, but strict JSON validators may flag it. Do not change in Module 0.
3. **EF Snapshot `ProductVersion`:** `ApplicationDbContextModelSnapshot.cs` shows `ProductVersion: "3.0.0"` (typical of Visual Studio's scaffolded `CreateIdentitySchema` template file). Leave untouched; coordinate with Vaishnavi in Module 1/4 before any migration work.
4. **SDK version:** Local machine has .NET SDK `11.0.101` with `net10.0` (`10.0.16`) runtime installed. Build succeeded cleanly targeting `net10.0`.
5. **No `README.md` or `docs/progress/` existed prior to this file** (`README.md` was deleted in commit `71be2d2`).
6. **Note on filename:** Named `rohit-dev-module-0.md` to match the current active branch (`rohit-dev`). Rename to `feature-atm-cash-module-0.md` once the team creates/checks out `feature/atm-cash`.

## Suggested Commit Message
`Verify project and Git baseline`
