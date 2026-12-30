# Module 1 — Database and EF Core Verification

- **Status:** `AWAITING_TEAM_TEST` (not `TEAM_APPROVED` yet)
- **Active branch checked:** `rohit-dev` (assigned branch per guide: `feature/atm-cash`; `develop` not yet created)
- **Prerequisite status:** Module 0 is still `AWAITING_TEAM_TEST` (no manual approval evidence submitted yet)
- **Date:** 2026-12-31

## Goal
Verify the existing SQL Server LocalDB, `DefaultConnection`, `UseSqlServer`, `ApplicationDbContext`, EF Core 10.x package versions, and `CreateIdentitySchema` migration without creating duplicate migrations, modifying schema, dropping tables, calling `EnsureCreated`, or starting auth implementation.

## Inspected Files (Unmodified)
| Path | Finding |
|---|---|
| `CashRadar/appsettings.json` | Active `DefaultConnection`: `Server=(localdb)\MSSQLLocalDB;Database=CashRadarDB;Trusted_Connection=True;MultipleActiveResultSets=true` (matches expected LocalDB + Windows Auth + `CashRadarDB`; no credentials). Top 12 lines contain a commented-out original template block — preserved as-is. |
| `CashRadar/appsettings.Development.json` | Logging settings only (no connection string override). |
| `CashRadar/Program.cs` | Calls `GetConnectionString("DefaultConnection")`, registers `AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString))`, `AddDatabaseDeveloperPageExceptionFilter()`, `AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDbContext>()`, and `app.UseMigrationsEndPoint()` in Development. |
| `CashRadar/Data/ApplicationDbContext.cs` | `public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)` (no domain `DbSet`s yet — expected until Member 1 merges Module 4). |
| `CashRadar/CashRadar.csproj` | Target `net10.0`; all EF/Identity packages aligned at `10.0.16`: `Diagnostics.EntityFrameworkCore`, `Identity.EntityFrameworkCore`, `Identity.UI`, `EntityFrameworkCore.SqlServer`, `EntityFrameworkCore.Design` (`PrivateAssets="all"`), `EntityFrameworkCore.Tools`. |
| `CashRadar/Data/Migrations/00000000000000_CreateIdentitySchema.cs` | Creates all 7 Identity tables (`AspNetRoles`, `AspNetUsers`, `AspNetRoleClaims`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserRoles`, `AspNetUserTokens`), FKs, and indexes (`RoleNameIndex` unique, `UserNameIndex` unique, `EmailIndex`). `Down()` cleanly drops all 7 tables. |
| `CashRadar/Data/Migrations/00000000000000_CreateIdentitySchema.Designer.cs` | `[DbContext(typeof(ApplicationDbContext))]`, `[Migration("00000000000000_CreateIdentitySchema")]`. |
| `CashRadar/Data/Migrations/ApplicationDbContextModelSnapshot.cs` | Targets `ApplicationDbContext`; contains scaffolded template annotation `ProductVersion: "3.0.0"` (do not regenerate/edit). |
| `CashRadar/Properties/serviceDependencies.json` & `serviceDependencies.local.json` | Linked to `mssql.local` using `ConnectionStrings:DefaultConnection`. |

## DB Changes
- **None.** No migrations created, altered, or deleted. No tables dropped. No `EnsureCreated`.

## Commands Actually Run & Results
| Command | Result |
|---|---|
| `sqllocaldb info` | `sqllocaldb` binary is present, but listing instances failed inside the sandbox due to restricted Windows registry access (`Unexpected error occurred while trying to access the LocalDB instance registry configuration`). Must be verified in Visual Studio / local Windows session. |
| `Get-Command sqlcmd` | Found: `C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE` |
| `dotnet tool list --global` / `--local` | `dotnet-ef` CLI tool is not installed globally or locally (not required for Visual Studio PMC, since `Microsoft.EntityFrameworkCore.Tools` `10.0.16` is installed in `CashRadar.csproj`). |

## Test Cases & Status
| # | Type | Scenario | Expected | Actual Status |
|---|---|---|---|---|
| 1 | Config | `DefaultConnection` uses LocalDB, `CashRadarDB`, Windows Auth | Matches `(localdb)\MSSQLLocalDB`, `CashRadarDB`, `Trusted_Connection=True` | **PASS** |
| 2 | Config | `UseSqlServer` & `ApplicationDbContext` wired in `Program.cs` | `AddDbContext<ApplicationDbContext>` + `UseSqlServer` + `AddEntityFrameworkStores` | **PASS** |
| 3 | Packages | EF/Identity packages match `net10.0` | All aligned at `10.0.16`, including `EntityFrameworkCore.Tools` & `Design` | **PASS** |
| 4 | Migration | Single baseline `CreateIdentitySchema` intact (no duplicates) | Creates 7 Identity tables + indexes + `Down()` + Designer + Snapshot | **PASS** |
| 5 | Manual (VS) | LocalDB `(localdb)\MSSQLLocalDB` connects via Windows Auth | Connects in SQL Server Object Explorer | **Awaiting manual team test** |
| 6 | Manual (VS) | PMC `Get-Migration` (Default project: `CashRadar`) | Lists `00000000000000_CreateIdentitySchema` with `Applied = True` (after `Update-Database` if not yet applied) | **Awaiting manual team test** |
| 7 | Manual (VS) | Verify all 8 tables in `CashRadarDB` | `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `__EFMigrationsHistory` exist | **Awaiting manual team test** |
| 8 | Manual (VS) | Confirm `__EFMigrationsHistory` row | Contains `00000000000000_CreateIdentitySchema` | **Awaiting manual team test** |
| 9 | Integrity | No duplicate migrations added; no `EnsureCreated` or dropped tables | `CashRadar/Data/Migrations/` unchanged | **PASS** |

## Manual Testing Checklist (Visual Studio)
- [ ] View → SQL Server Object Explorer → Add SQL Server → `(localdb)\MSSQLLocalDB`, Windows Authentication → Connect.
- [ ] Tools → NuGet Package Manager → Package Manager Console → Default project: `CashRadar`.
- [ ] Run `Get-Migration`.
- [ ] If `CreateIdentitySchema` is `Applied = False` (or `CashRadarDB` does not exist yet on your machine), run `Update-Database`. Do **not** run `Add-Migration`.
- [ ] Re-run `Get-Migration` and confirm `00000000000000_CreateIdentitySchema` has `Applied = True`.
- [ ] Refresh `CashRadarDB` → `Tables` and confirm all 7 `AspNet*` tables + `__EFMigrationsHistory`.
- [ ] Right-click `dbo.__EFMigrationsHistory` → View Data → confirm `00000000000000_CreateIdentitySchema` row exists.
- [ ] Confirm app runs (`Ctrl+F5`) and no unrelated DB/app errors occur.

## Known Issues / Notes
1. **Module 0 sign-off pending:** Manual test results for Module 0 have not been reported yet, so Module 0 remains `AWAITING_TEAM_TEST`.
2. **Branch mismatch:** Active branch is `rohit-dev`; `develop` and `feature/atm-cash` do not exist yet.
3. **Sandbox limitation:** LocalDB instance listing and live `CashRadarDB` table queries could not run inside the sandbox due to registry restrictions. Run the Visual Studio checks above on each member's machine.
4. **Commented JSON block in `appsettings.json`** and **`ProductVersion: "3.0.0"` in `ApplicationDbContextModelSnapshot.cs`:** Preserved untouched; do not modify in Module 1.
5. **Each teammate has their own local `CashRadarDB`:** Only schema/migrations (and agreed idempotent seed code) are shared via Git — live rows are per-laptop.
6. **`dotnet-ef` CLI optional:** Not installed globally/locally; Visual Studio PMC uses `Microsoft.EntityFrameworkCore.Tools` (`10.0.16`) directly. If any teammate wants CLI commands outside VS: `dotnet tool install --global dotnet-ef --version 10.*`.

## Suggested Commit Message
`Verify local database`
