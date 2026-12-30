# CashRadar 2.0 — Vaishnavi — Authentication, Security & Database Lead

**Your branch:** vaish  
**Integration branch:** develop  
**Stable branch:** main  
**Project:** Existing CashRadar MVC solution, net10.0, SQL Server LocalDB CashRadarDB.  
**Team:** Three members, including Vaishnavi.

> Standalone member guide. Copy the Master Prompt and only one eligible module prompt. These are development instructions, not an already built app. A module is complete only when you and your teammate manually approve its tests.

## Your responsibility and dependencies
Own Identity, security, audit, SysAdmin, Auth API/JWT. You alone coordinate database model and migrations, shared Program.cs/DI and layout. Review B/C model requests before coding the combined schema.

**Start:** Your initial MVC project and CashRadarDB are already verified. Confirm the pushed baseline is in develop, then begin Module 2. Do not create another project or initial migration.

**Parallel-development order:** 2 → 3 → 4, then 12 → 14A. Merge the schema into develop so B/C can work. After 14A merge, tell B the valid JWT scheme/DTO contract. Review C’s PRs; ask B or C to review yours.

**Required handoff:** Send agreed roles and admin seeding instructions (no real credentials), entity/FK contract, audit interface signature, merged migration name and actual auth/API routes to B/C.

| Sequence | Module | Prerequisite |
|---|---|---|
| 1 | 0 — Project and Git verification | Existing repository |
| 2 | 1 — Database and EF Core verification | 0 |
| 3 | 2 — Customer registration, login and logout | 1 |
| 4 | 3 — Role authorization and account security | 2 |
| 5 | 4 — Shared schema and audit foundation | 3; B/C approve schema |
| 6 | 12 — System admin and audit viewer | 4 |
| 7 | 14A — Authentication API and JWT | 3 + 12 |
| 8 | 15 — UI integration | Relevant features merged |
| 9 | 16 — Integration testing and release | All modules merged |

## Your progress tracker
- [ ] Module 0 — Project and Git verification
- [ ] Module 1 — Database and EF Core verification
- [ ] Module 2 — Customer registration, login and logout
- [ ] Module 3 — Role authorization and account security
- [ ] Module 4 — Shared schema and audit foundation
- [ ] Module 12 — System admin and audit viewer
- [ ] Module 14A — Authentication API and JWT
- [ ] Module 15 — UI integration
- [ ] Module 16 — Integration testing and release

## Common requirements and initial setup

- Windows 11 64-bit; Visual Studio 2026 Community, ASP.NET and web development workload; SQL Server Express LocalDB and SQL Server Data Tools. Recommended quad-core CPU, 16 GB RAM and sufficient SSD space.
- .NET 10, EF Core 10.x, SQL Server LocalDB, C#, ASP.NET Core MVC + Razor views, Bootstrap, Identity and JWT. Antigravity for code, Visual Studio for runs, NuGet, database and Git; Postman optional for API testing or use Visual Studio .http files.
- GitHub account with collaborator access to Cashradar2.0. Use a separate local clone per teammate, not another member's shared/synced working folder. Do not create another solution.

### First session (Visual Studio only for project/Git/DB)
1. Open Visual Studio and clone team repository using its real HTTPS URL if not cloned already. Open the existing CashRadar solution.
2. View → Git Repository. Fetch, check out/pull develop. Confirm it includes the latest tested database baseline. Create or check out your assigned branch from current develop; never recreate an existing personal branch.
3. Build → Build Solution (Ctrl+Shift+B) then Ctrl+F5. Verify localhost. Trust only the locally generated ASP.NET Core certificate if prompted.
4. View → SQL Server Object Explorer, connect to (localdb)\MSSQLLocalDB using Windows Authentication. Tools → NuGet Package Manager → Package Manager Console; Default project CashRadar. Run Get-Migration and Update-Database for existing merged migrations. Refresh CashRadarDB → Tables. Check all existing migrations applied=True. Do not run Add-Migration for an existing schema.
5. Verify .gitignore and Git Changes. No .vs, bin, obj, *.user, DB files, credentials or tokens tracked. Each laptop has its own CashRadarDB and independent data; Git shares schema/migrations and agreed seed code.

### Every module: plan → implement → manually test → review
1. Open the repository root (folder containing .git and CashRadar/) in Antigravity. Paste the master prompt and only one eligible module prompt. Use the original Java ZIP as a read-only reference outside the repo if accessible.
2. Check branch, prerequisites, plan and files to edit. Let Antigravity implement only that module. It must describe changes, actual build/test outcomes, precise URLs and database checks, then stop.
3. In Visual Studio review Git Changes, build and run. Follow module-specific tests. In SQL Server Object Explorer inspect relevant data, using test records only. If any test fails, use the Fix Prompt. Never paste the next module prompt while current tests are failing or not done.
4. On pass, use the Approval Prompt, review diff, manually commit and push your personal branch in Git Changes. Create PR into develop and request another team member to review.
5. After the PR merges, fetch/pull develop and merge current develop into your branch. Build, apply merged migrations locally, and check dependencies. Only then request the next eligible module.


## Shared data and permission contract (verify against approved code)

| Entity | Core fields / rule |
|---|---|
| ApplicationUser | string Id, FullName, IsActive, CreatedAtUtc; Identity-managed roles |
| Atm | long AtmId, unique AtmCode, branch/address/area/city/state/PIN/contact, OperationalStatus, IsActive, CreatedAtUtc |
| AtmServiceType / AtmServiceMapping | unique ServiceName; mapping composite AtmId + ServiceId |
| CashDenomination | unique positive DenominationValue, IsActive; 100, 200, 500 |
| CashUpdate | CashUpdateId, AtmId, string UpdatedByUserId, TransactionType, TotalEstimatedCash decimal(12,2), Remarks, UpdateTimeUtc |
| CashUpdateDetail | DetailId, CashUpdateId, DenominationId, NoteCount, decimal EstimatedAmount; unique update+denomination |
| IssueReport | IssueId, unique reference, AtmId, string CustomerId, IssueType, Description, Status, ResolutionNotes, UTC dates |
| IssueHistory | HistoryId, IssueId, OldStatus nullable, NewStatus, string ChangedByUserId, Notes, ChangedAtUtc |
| AuditLog | AuditId, ActorUserId string nullable, Action, EntityType, EntityId string nullable, safe Details, CreatedAtUtc |

- Guest searches; Customer only creates/sees their own issues; OpsAdmin manages ATM/services/cash/issues/reports; SysAdmin adds user and audit administration.
- ATM soft activation and operational status separate. No hard-delete history.
- Deposits add note counts, withdrawals subtract; reject insufficient notes. Each successful cash update stores a complete immutable resulting snapshot. Current values and reports use latest snapshot only, with 24-hour freshness and missing distinct from zero.
- Issue lifecycle Open → InProgress → Resolved, required resolution notes, immutable status history. Direct resolution or reopen only after team agrees.
- Shared IAuditService and authenticated actor ID; atomic data + audit writes. Use Identity cookies for MVC, JWT bearer for API, server-side authorization.
- A alone creates migrations and changes central DbContext/Program or layout after coordination. B/C apply only approved merged migrations. If actual contract differs, stop and agree before editing.


## MASTER PROMPT — copy first in each Antigravity session

```text
I am Vaishnavi — Authentication, Security & Database Lead. My assigned active branch is vaish. My individual modules are 2, 3, 4, 12, 14A and common tasks are 0, 1, 15, 16. Work only on this member’s currently assigned module.

I am the only migration coordinator. A common schema gate must be reviewed by B and C before implementation. Coordinate their feature registration and shared-file requests; do not implement their owned business workflows.

Act as a senior ASP.NET Core MVC engineer and a careful coding partner. Help our three-person team migrate our existing CashRadar Spring Boot project into the EXISTING CashRadar 2.0 .NET repository. Work in the currently opened repository, not a new project. The user will provide exactly one module prompt at a time.

CURRENT BASELINE (verify, do not assume):
- GitHub repo Cashradar2.0; existing solution/project CashRadar inside the clone. Module 0 and 1 were completed by the lead and pushed; teammates must verify their own clone, branch and local DB.
- Visual Studio 2026 Community, Windows, C#, ASP.NET Core MVC, target net10.0, Razor .cshtml, Bootstrap, EF Core 10.x, SQL Server LocalDB, Windows Authentication, CashRadarDB.
- Existing project was created using Individual Accounts. Current baseline has ApplicationDbContext : IdentityDbContext, AddDefaultIdentity<IdentityUser>, UseSqlServer and initial CreateIdentitySchema migration. Do not regenerate or delete them; extend them safely in the specified module.
- Three roles: Customer, OpsAdmin, SysAdmin. Preserve public ATM search; customers register/login and track only their own complaints; OpsAdmin manages ATMs/services/cash/issues/reports; SysAdmin also manages users/roles/audit.
- Existing Java reference (if supplied read-only) is Cashradar-final.zip; preserve its final features and business rules, but use native .NET code, not Java/JSP.
- Cash is an estimated balance, not actual banking transactions. Deposit adds denomination note counts and withdrawal subtracts. Each operation creates a complete immutable resulting balance snapshot. Current balances and reports use only the latest snapshot per ATM. 24-hour cash freshness; no update is unknown, not zero.

BEFORE EDITING:
1. Read the solution, csproj, Program.cs, appsettings configuration, Data, Models, Views, existing migrations, git status and active branch. Read any existing documentation and prior module test notes. Do not read or print local secrets.
2. Check that the selected module is assigned to this branch and every prerequisite is available and tested. If prerequisites, shared files or repository state conflict, stop and report exactly what is missing. Do not implement a workaround by duplicating tables or architecture.
3. State a concise implementation plan, list files to add/edit and existing functionality to preserve. If changes need shared files, schema, packages, secrets or risky migrations, explicitly identify these before touching them. Ask us before destructive or cross-owner changes.

IMPLEMENTATION RULES:
- Implement ONLY the currently requested module. Do not start or scaffold future business features automatically. No sweeping rewrites, no new solution, no framework upgrade, no switching to Blazor, SQLite, MySQL, minimal APIs or Thymeleaf.
- Use controller -> service -> repository/EF Core -> SQL Server layering, DI, async EF queries, MVC ViewModels/DTOs, strongly typed Razor views, model validation and appropriate HTTP methods/status codes. Reuse existing classes rather than duplicate them.
- Use Identity's password hashing, UserManager/SignInManager, secure role and resource authorization, anti-forgery for MVC POSTs, server-generated actor ID, validated input and transactions. JWT only for REST APIs; MVC cookie auth remains. Do not expose hashes, secret keys, credentials, tokens or sensitive fields.
- Keep Identity string user IDs; business IDs long. Use decimal for money, UTC timestamps, FK relationships and unique constraints. No hardcoded users/passwords or live keys. Use Visual Studio Manage User Secrets for secrets; no production credentials in Git.
- Branch policy: A = vaish (Identity/roles/audit/system admin/JWT/schema coordinator); B = feature/atm-cash; C = feature/issues-reports. main is stable; develop is integration. Do not change another owner's implementation without permission. A owns Program.cs, ApplicationDbContext, Data/Migrations, shared layout/nav and central DI registrations; B/C can propose exact snippets in their module notes. Prefer a per-feature DI extension class to minimize shared edits, with the coordinator adding one registration call. B/C may implement local feature code but must not generate migrations, change shared schema, push, merge or force-push automatically.
- Only A generates migrations on an up-to-date agreed schema branch, reviews Up/Down + snapshot, then asks the team to apply locally. Never drop/reset an existing DB, delete applied migrations, use EnsureCreated with migrations or change migration history. Do not apply changes to remote/shared databases. Treat demo seed data as idempotent and use local secrets for admin accounts.
- Keep Git history safe. Do NOT auto commit, push, merge, switch branches, delete unrelated work or run destructive commands. We will perform commits and PRs ourselves in Visual Studio. No unnecessary packages; match 10.x package versions to target. Respect .gitignore.
- Provide clean, functional UI where requested (Bootstrap and Razor), consistent names, understandable error messages and no placeholder features presented as finished.
- Add/extend tests for this module. Run a build and available tests if possible. Distinguish ACTUALLY run checks from steps only proposed, and report exact failures. Do not suppress errors to claim success.
- Maintain progress in docs/progress/<your-branch-with-slashes-replaced>-module-<number>.md with goal, prerequisites, files + purpose, code flow, DB changes, commands, test cases and actual results, manual testing checklist, known issues, suggested commit message. Avoid simultaneous edits to the central IMPLEMENTATION_PROGRESS.md; coordinator updates it after approved PRs.

MANDATORY MANUAL GATE:
At the end of EACH module, show:
1. Summary of changes; exact added/modified files and why; request flow.
2. All Visual Studio steps from build/run to testing, expected URLs (use actual launch settings) and database checks. If a migration is needed, provide exact Package Manager Console command and who may run it.
3. Table of positive, negative, authorization and data-integrity cases, with actual statuses or "Awaiting manual team test".
4. Git Changes review instructions, suggested commit message, target develop PR and any dependencies.
5. Remaining issues or assumptions.
Then STOP and say: "MODULE <number> IMPLEMENTED — AWAITING TEAM TEST AND APPROVAL. I will not start another module until you confirm the current one passed and explicitly request the next module."

Never consider a module complete merely because code builds. Only mark TEAM_APPROVED after we report manual test evidence. Do not proceed automatically even if tests pass. If our manual test fails, fix only the current module and repeat this checkpoint.
```

---

## Module 0 — Project and Git verification
**Prerequisite:** Existing repository

### Expected files / implementation scope
Existing solution, .gitignore, README, Git state (inspection only).

### Copy-paste development prompt
```text
Execute Module 0 only: verify the existing CashRadar 2.0 project and team Git baseline. Do not scaffold a new solution.

Inspect the repository root, .gitignore, current branch, remote, solution path and net10.0 target. Check that the existing MVC template, Identity infrastructure and migration are present. Confirm that no .vs, bin, obj, *.user, database files or secrets are tracked. Do not reveal credentials. Preserve the current repository and existing changes.

Give precise Visual Studio instructions to obtain develop, create/check out the assigned branch if needed, build and run using Ctrl+F5. If the user's branch already exists, tell them how to verify and sync it; do not recreate it. Check home page, Register/Login links and HTTPS local development. If BrowserRefresh tooling logs recur but the page works, distinguish tooling errors from app errors.

Deliver a baseline checklist and suggested instructions for the lead to publish the shared baseline through a reviewed PR (if needed). Do not perform Git remote mutations, app code changes or new modules. STOP for team verification.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Verify assigned branch and shared develop baseline.
- [ ] Build and launch with Ctrl+F5.
- [ ] Home and Register/Login links work.
- [ ] No generated files or secrets tracked.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Verify project and Git baseline

---

## Module 1 — Database and EF Core verification
**Prerequisite:** 0

### Expected files / implementation scope
appsettings.json; ApplicationDbContext.cs; Program.cs; existing Identity migrations.

### Copy-paste development prompt
```text
Execute Module 1 only: verify the existing database setup. Do not create duplicate migrations.

Inspect DefaultConnection, UseSqlServer, ApplicationDbContext, EF package versions and CreateIdentitySchema. Expect SQL Server LocalDB (localdb)\MSSQLLocalDB, CashRadarDB, Windows Authentication. Preserve that existing configuration unless a real issue is found; report any mismatch. Do not print credentials.

Provide exact Visual Studio instructions: View > SQL Server Object Explorer > Add SQL Server, connect using Windows Authentication; Package Manager Console with default project CashRadar; Get-Migration, Update-Database for existing merged migrations; refresh database and verify tables. Do not run Add-Migration, drop tables or use EnsureCreated.

Check AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, AspNetRoleClaims, AspNetUserLogins, AspNetUserTokens and __EFMigrationsHistory. Confirm CreateIdentitySchema applied=True. Each member has their own database with shared schema, not shared live records.

If any teammate is missing SQL Server LocalDB or EF tools, identify the exact missing dependency and safe Visual Studio action. STOP after verification; do not build auth yet.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Connect SQL Server Object Explorer to (localdb)\MSSQLLocalDB.
- [ ] Run Get-Migration then Update-Database for existing merged migrations.
- [ ] Verify CashRadarDB, all Identity tables and applied=True.
- [ ] No duplicate initial migration.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Verify local database

---

## Module 2 — Customer registration, login and logout
**Prerequisite:** 1

### Expected files / implementation scope
ApplicationUser.cs, ApplicationDbContext.cs, Program.cs, Register/Login ViewModels, AuthService, AccountController, Views/Account, _LoginPartial, AddApplicationUser migration (A only).

### Copy-paste development prompt
```text
Execute Module 2 only: implement custom CashRadar customer registration, login and logout on the existing Identity project, preserving MVC and Razor views.

Verify prior modules and current branch. Create ApplicationUser : IdentityUser with FullName (2-100), IsActive=true, CreatedAtUtc. Change ApplicationDbContext to IdentityDbContext<ApplicationUser>, register AddDefaultIdentity<ApplicationUser> with role support and EF stores, explicit authentication before authorization and update all UserManager/SignInManager generic references. Preserve initial migration and existing users; propose AddApplicationUser migration for coordinator approval. Review generated migration for safe additive schema changes.

Create RegisterViewModel, LoginViewModel, AuthService/interface, AccountController and strongly typed Register/Login views; safe logout POST. Validate [Required], EmailAddress, StringLength, Compare, minimum secure password policy. Require unique email through Identity, normalize input, hash using UserManager, use sanitized returnUrl, generic login errors and lockout on failures. Ensure no public role chooser; registration always assigns Customer using Identity roles. Ensure Customer exists idempotently and handle failed role assignment safely. Implement local demo sign-in without email confirmation only if no mail sender is configured (document the setting); if real confirmation is required, implement actual confirmation and do not bypass it.

Ensure any built-in Identity UI registration/login endpoints cannot bypass custom role assignment or inactive-user checks, and update _LoginPartial consistently; preserve other account pages that are safe. Use anti-forgery, HTTPS and validated model binding. Do not implement admin management or JWT yet.

Test registration, required fields, invalid/duplicate email, password mismatch, invalid password, login success/failure, logout, no role self-selection and password hash in AspNetUsers. Validate Customer role mapping; verify Account views and direct alternate routes cannot bypass rules. Report migration steps and stop for manual approval.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Register demo customer.
- [ ] Verify AspNetUsers and Customer mapping.
- [ ] Test blank/invalid/duplicate inputs and password mismatch.
- [ ] Login/logout.
- [ ] Invalid credentials denied.
- [ ] Confirm hashed password without exposing value.
- [ ] Alternate routes cannot bypass rules.
- [ ] A reviews additive migration before applying.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Add customer registration and Identity authentication

---

## Module 3 — Role authorization and account security
**Prerequisite:** 2

### Expected files / implementation scope
Security/AppRoles.cs, IdentitySeeder.cs, identity registration, cookie validation, role-aware navigation.

### Copy-paste development prompt
```text
Execute Module 3 only after Module 2 approval. Add role security for CashRadar: Customer, OpsAdmin, SysAdmin using constants Security/AppRoles.cs and ASP.NET Core Identity. Ensure AddRoles is configured and register IdentitySeeder idempotently. Create/preserve exactly one initial SysAdmin account from Visual Studio Manage User Secrets values (no hardcoded password, no password logging); provision an optional OpsAdmin demo account only by explicit team request. Ensure regular registration always produces Customer.

Implement role-based redirects and navbar/links scoped to roles, proper AccessDenied/Login paths, and authorization policies/attributes for role-specific areas. Do not build full admin dashboard yet; use a safe default or placeholder route clearly labeled as future if necessary, not a fake completed feature. Check IsActive on login and authenticated cookie requests, and define a mechanism for security stamp/session invalidation after user changes. Do not add JWT or new business tables.

Tests: customer registers; SysAdmin and OpsAdmin login if seeded; direct customer access to admin-only test endpoints denied; unauthorized user redirects to login; role mappings populated and no role escalation through client data; inactive account denied. Test safe redirect behavior. Explain local user secrets keys and instructions without exposing values. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Set initial SysAdmin credentials only in local Manage User Secrets.
- [ ] Run seeder twice and verify no duplicate roles/user.
- [ ] Test customer/admin logins, direct protected URL, inactive user and role injection.
- [ ] Check AspNetRoles and AspNetUserRoles.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Configure CashRadar roles and account security

---

## Module 4 — Shared schema and audit foundation
**Prerequisite:** 3; B/C approve schema

### Expected files / implementation scope
Nine domain entities, enums, Data/Configurations, ApplicationDbContext, IAuditService/AuditService, DataSeeder, AddDomainSchema migration.

### Copy-paste development prompt
```text
Execute Module 4 only. Before writing code, present a shared domain model and ownership contract for the three of us to review. Wait for explicit schema-design approval before creating model files. Vaishnavi is the only migration coordinator. This module builds the domain schema and audit foundation, NOT ATM CRUD, cash forms, issue UI, reports or admin management.

Use long PKs for domain IDs, Identity string FK user IDs and UTC timestamps. Domain models and expected fields:
- Atm: AtmId, unique AtmCode(50), BranchName(150), AddressLine(255), Area/City/State(100), PinCode string(10), nullable ContactDetails(150), OperationalStatus, IsActive, CreatedAtUtc.
- AtmServiceType: ServiceId, unique ServiceName(100); AtmServiceMapping: composite key (AtmId, ServiceId).
- CashDenomination: DenominationId, unique positive DenominationValue int, IsActive.
- CashUpdate: CashUpdateId, AtmId, UpdatedByUserId, TransactionType, TotalEstimatedCash decimal(12,2), Remarks(255), UpdateTimeUtc.
- CashUpdateDetail: DetailId, CashUpdateId, DenominationId, NoteCount int, EstimatedAmount decimal(12,2); unique update+denomination.
- IssueReport: IssueId, unique ReferenceNumber(30), AtmId, CustomerId, IssueType, Description(1000), Status, ResolutionNotes(1000), CreatedAtUtc, UpdatedAtUtc, nullable ResolvedAtUtc.
- IssueHistory: HistoryId, IssueId, nullable OldStatus, NewStatus, ChangedByUserId, Notes(1000), ChangedAtUtc.
- AuditLog: AuditId, nullable ActorUserId, Action(80), EntityType(50), nullable EntityId string (supports both domain and user IDs), Details(1000), CreatedAtUtc.

Enums: OperationalStatus {Active,OutOfService,TemporarilyClosed}; CashTransactionType {CashDeposit,CashWithdrawal}; FreshnessStatus {RecentlyUpdated,Outdated,NotAvailable}; IssueType {AtmOutOfService,CashUnavailable,CashNotDispensed,Other}; IssueStatus {Open,InProgress,Resolved}. Freshness calculated, not stored as authoritative value.

Configure DbSets and IEntityTypeConfiguration classes, ApplyConfigurationsFromAssembly, appropriate precision/constraints/indexes, FK navigations and restricted deletes to preserve history and avoid SQL Server multiple cascade paths; call base.OnModelCreating. Use unique ATM code, mapping, denominations, reference and latest snapshot ordering indexes. Confirm behavior for deactivation, current record vs history and concurrency: agree schema-level concurrency strategy with B/C before finalizing. Seed sample master values idempotently (services: Cash Withdrawal, Balance Enquiry, Cash Deposit, Mini Statement, PIN Change; denominations 100,200,500). No real sample customer credentials.

Create IAuditService and AuditService shared contract, writing action/entity/entity ID/details/actor/UTC, staging log together with business transaction. Never store credentials/token/PII beyond needed actor/target data. Agree on action constants CREATE_ATM, UPDATE_ATM, ATM_STATUS_CHANGE, ACTIVATE_ATM, DEACTIVATE_ATM, UPDATE_CASH, CREATE_ISSUE_REPORT, UPDATE_ISSUE_STATUS, UPDATE_USER_ROLE, ACTIVATE_USER, DEACTIVATE_USER.

After team approves schema, build; coordinator alone creates one AddDomainSchema migration (after verifying previous migration status), reviews migration and applies it on local DB after approval. Verify nine domain tables and FKs, precision, unique constraints, master seed rows and migration snapshot. Do not generate duplicate migrations. This is a shared gate; other members can use the schema only after reviewed merge into develop and Update-Database on their own computers. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Review contract with B/C BEFORE schema creation.
- [ ] A generates one AddDomainSchema migration, reviews Up/Down then applies locally.
- [ ] Inspect all nine domain tables, PK/FK, uniqueness, decimal precision, denominations 100/200/500, five service rows, initial audit contract.
- [ ] Merge to develop, tell all to apply migration locally.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Add shared domain schema and audit logging foundation

---

## Module 12 — System admin and audit viewer
**Prerequisite:** 4

### Expected files / implementation scope
UserManagementService, SystemAdminController, user/role/audit ViewModels, Users and AuditLogs views.

### Copy-paste development prompt
```text
Execute Module 12 only after shared role/audit schema and service are approved. Implement SysAdmin-only SystemAdminController, UserManagementService, user list/role change/status toggle ViewModels and views; audit search/view using existing IAuditService and repository.

List safe user fields, use Identity UserManager and RoleManager, enforce exactly one valid application role; role changes are POST and anti-forgery, validate target role, prevent SysAdmin demoting/deactivating self or last active SysAdmin. Ensure concurrent admin changes cannot violate last-admin rule. Update active state, invalidate existing sessions/security stamps promptly; define compatibility for upcoming JWT revocation; do not physically delete users. Audit role transition and active toggle in the same transaction where appropriate. No password hashes/tokens visible.

Audit viewer filters action/entity/actor/date range, validates From <= To, paginates and orders latest first, displays safe action details/time; normal OpsAdmin cannot access system audit user detail. Admin-only navbar link. Do not create a second audit table/service or skip audit of role changes.

Test role promote/demote, invalid role, target not found, self/last admin protection, inactive user cannot login or keep stale privileged session, customer and OpsAdmin denied, audit filters show real events. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] SysAdmin promotes/demotes test customer, toggle inactive/active.
- [ ] Old privileged sessions denied.
- [ ] Invalid role, self/last SysAdmin protection.
- [ ] Filter actual audit by actor/date/action.
- [ ] Customer/OpsAdmin access denied.
- [ ] No hash/token exposed.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Add system admin user management and audit viewer

---

## Module 14A — Authentication API and JWT
**Prerequisite:** 3 + 12

### Expected files / implementation scope
AuthApiController, request/response DTOs, JwtTokenService, Program.cs, JWT bearer package if required, local secrets, .http examples.

### Copy-paste development prompt
```text
Execute Module 14A only after authentication, roles and system admin approval. Implement REST auth API and JWT infrastructure reusable by B. Keep standard Identity cookie MVC authentication unchanged. Install only compatible Microsoft.AspNetCore.Authentication.JwtBearer 10.x if needed, via supported NuGet workflow; configure key/issuer/audience through local user secrets, never hardcode or commit keys.

Create API DTOs, AuthApiController [ApiController] [Route("api/auth")], JwtTokenService. POST /api/auth/register reuses Identity registration (Customer only); POST /api/auth/login validates credentials/lockout/IsActive and returns signed short-lived JWT with sub/user ID, roles, issuer, audience and expiry. No sensitive response fields. Configure JwtBearer validation of issuer, audience, expiry/signature; API must use explicit bearer authentication scheme, no cookie redirect. Resolve current active user/role and security stamp/token version at validation to avoid stale tokens after deactivation/demotion; ensure revocation policy documented and tested. Keep MVC defaults and anti-forgery for MVC. Add MapControllers as needed; avoid duplicated auth stack.

Provide secure .http request examples with placeholders, test success, duplicate/invalid registration, wrong password, missing/expired/tampered JWT, inactive user and role revocation. Never put actual token in source or logs. Share exact authorization attributes/role and DTO contract with B before PR merge. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Set signing settings in Manage User Secrets.
- [ ] POST /api/auth/register and /api/auth/login.
- [ ] Test wrong credentials, missing/expired/tampered/wrong issuer/audience JWT, role demotion and inactive user stale token.
- [ ] MVC cookie login still works.
- [ ] No token/key in Git.
- [ ] Share actual JWT contract.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Add JWT authentication and auth REST API

---

## Module 15 — UI integration
**Prerequisite:** Relevant features merged

### Expected files / implementation scope
Owned Razor views and feature CSS; only A edits shared layout/navbar/site CSS.

### Copy-paste development prompt
```text
Execute Module 15 only after all prerequisite feature modules are approved/merged. Inspect existing Razor UI, layouts, route links and role navigation. Improve UI without changing business rules or database schema. A alone edits Views/Shared/_Layout.cshtml, _LoginPartial and shared site styles; B/C edit only owned views unless coordinated.

Create a consistent original CashRadar look with Bootstrap, readable navigation, responsive forms/tables/cards, accessible labels, error/validation and empty-state messages, success alerts, status/freshness badges. Public home/search/details and login/register visible; Customer sees My Issues and issue report; OpsAdmin sees dashboard/ATM/services/cash/issues/reports; SysAdmin additionally sees users and audit. Hide unauthorized links but retain actual server checks. Check all existing route/action names against controller source; no dead or placeholder links. Preserve all functionality and do not copy an existing proprietary UI.

Test all roles, desktop/mobile viewport, form validation, logout, search pagination, ATM and issue flows, dashboard/reports, access denied/404. Fix only UI/integration errors within authorized scope; report remaining issues. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Verify Guest, Customer, OpsAdmin, SysAdmin navigation.
- [ ] No broken routes.
- [ ] Responsive desktop/mobile.
- [ ] Validation, alerts, status/freshness badges.
- [ ] Direct route protection remains.
- [ ] No business logic changes.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Integrate role-based UI and navigation

---

## Module 16 — Integration testing and release
**Prerequisite:** All modules merged

### Expected files / implementation scope
Owned test classes, README and project/API/DB/testing docs; shared edits coordinated.

### Copy-paste development prompt
```text
Execute Module 16 only after all feature modules and UI integration are individually approved and merged into develop. This is testing and documentation, not a rewrite. Review solution, build and run all existing tests; create missing xUnit/Moq service and integration tests as appropriate with separate test database, never destructive tests on developer CashRadarDB. Ensure no pending model changes, all migrations merge cleanly and apply on a clean dedicated test database if approved. Do not automatically reset or delete any DB.

End-to-end manual script: register Customer; login as SysAdmin, create/promote OpsAdmin; OpsAdmin adds ATM with multiple services; deposit 100 x 500 then 20 x 500, withdraw 10 x 500 => 55,000 current; reject excessive withdrawal; verify history and audit; public search shows correct active ATM/cash; Customer raises complaint; OpsAdmin In Progress then Resolved with notes; Customer sees own complaint history; SysAdmin views audit/role changes; dashboard/reports reconcile; API JWT Customer GET allowed, all writes denied, admin writes allowed; invalid/stale tokens and cross-customer access denied. Verify deactivate/reactivate, freshness no/old update, invalid inputs and no secrets tracked.

Update README.md, PROJECT_PLAN/TEAM_RESPONSIBILITIES, DATABASE_DESIGN, API_DOCUMENTATION, IMPLEMENTATION_PROGRESS and testing report with exact steps to clone, restore, build, migrate, seed via local secrets, run, URLs, role behavior, workflow, dependencies, and actual test evidence. No hardcoded credentials, real tokens or callback URLs. Record limitations (LocalDB separate per member, estimated cash, no production deployment).

Create final release checklist and PR recommendation develop -> main. Do not actually merge/push/tag without human approval. Do not claim completion if any manual test is outstanding. STOP for full team sign-off.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Integrated demo: register, roles, ATM/services, 55,000 latest cash after deposit/deposit/withdraw, search, Open/InProgress/Resolved issue, audit and report values, JWT role checks.
- [ ] Run Test Explorer, verify migrations on all laptops, no secrets.
- [ ] Team reviews PR develop to main.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Complete integrated tests and release documentation

---

## FIX PROMPT — when a module fails manual testing
```text
We tested Module [number] and found a failure. Current branch: [branch].
Reproduction steps: [steps].
Expected result: [expected].
Actual result / error: [paste error or screenshot description, no secrets].

Do not start a new module. Inspect and diagnose only the current module and relevant existing dependencies. Explain root cause, minimal safe fix and files affected. Ask before schema/destructive/shared-file changes. Implement the fix, rerun available build/tests and provide precise manual retest instructions. Update the current module progress file with actual status. STOP until our manual retest passes.
```

## MANUAL APPROVAL PROMPT — after a module passes
```text
We manually tested Module [number] on branch [branch]. Confirmed passing: [list acceptance scenarios]. Database checks: [results or N/A]. Build/test results: [results]. Known limitations: [none or list].

Mark only this module TEAM_APPROVED in its own progress file; summarize files and actual test evidence. Provide a suggested commit message, Visual Studio Git Changes review and push/PR instructions targeting develop. Do NOT make a commit/push/merge or start the next module automatically. Wait for our explicit next module request after the required PR is merged/reviewed.
```

## PR / integration review prompt (coordinator or teammate)
```text
Review these changes for Module [number] against current develop before merging. Compare the intended module scope, touched files and tests. Check branch ownership, business rules, authorization, anti-forgery, input validation, async data access, data integrity, secrets, transaction logic and migration snapshot if applicable. Identify unintended changes, duplicate classes, untracked required files and integration conflicts. Do not edit another member's branch, resolve migration conflicts blindly, auto-merge or approve on our behalf. Produce findings by severity and exact manual verification steps. If clean, say ready for human reviewer; otherwise request a fix. STOP.
```

## Module sign-off record

- Branch: vaish
- Module:
- Commit / PR link:
- Build/test result (actual):
- Manual cases passed/failed:
- DB checks or migration result:
- Reviewer:
- Blockers / limitations:
- Manual team approval date:

Do not begin another module until the current module is tested, approved and required PRs are merged.
