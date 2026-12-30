# CashRadar 2.0 — Member 3 — Issues, Dashboard, Reports & UI

**Your branch:** feature/issues-reports  
**Integration branch:** develop  
**Stable branch:** main  
**Project:** Existing CashRadar MVC solution, net10.0, SQL Server LocalDB CashRadarDB.  
**Team:** Three members, including Vaishnavi.

> Standalone member guide. Copy the Master Prompt and only one eligible module prompt. These are development instructions, not an already built app. A module is complete only when you and your teammate manually approve its tests.

## Your responsibility and dependencies
Own customer complaints, admin queue/status history, dashboard, reports and UI quality review. Own issue/report/dashboard services, repos, controllers, views and tests. A owns shared layout and migrations.

**Start:** Clone/sync shared develop and verify Modules 0/1. While A/B prepare schema/ATM, review issue schema and report contracts. Start Module 9 only after Modules 4 and 5 are approved/merged.

**Parallel-development order:** 4 + 5 → 9 → 10; wait for B’s 7 before dashboard 11; 13 after 7/10/11. Review B’s ATM/cash/API PRs, ask A to review yours.

**Required handoff:** Tell B the actual issue-report route and ATM-ID parameter. Give A actual navigation routes, dashboard metrics and audit action names. Coordinate shared layout changes with A.

| Sequence | Module | Prerequisite |
|---|---|---|
| 1 | 0 — Project and Git verification | Existing repository |
| 2 | 1 — Database and EF Core verification | 0 |
| 3 | 9 — Customer issue reporting and tracking | 4 + 5 merged |
| 4 | 10 — Admin complaint queue and resolution | 9 |
| 5 | 11 — Admin dashboard | 7 + 10 merged |
| 6 | 13 — Reports and analytics | 7 + 10 + 11 |
| 7 | 15 — UI integration | Relevant features merged |
| 8 | 16 — Integration testing and release | All modules merged |

## Your progress tracker
- [ ] Module 0 — Project and Git verification
- [ ] Module 1 — Database and EF Core verification
- [ ] Module 9 — Customer issue reporting and tracking
- [ ] Module 10 — Admin complaint queue and resolution
- [ ] Module 11 — Admin dashboard
- [ ] Module 13 — Reports and analytics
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
I am Member 3 — Issues, Dashboard, Reports & UI. My assigned active branch is feature/issues-reports. My individual modules are 9, 10, 11, 13 and common tasks are 0, 1, 15, 16. Work only on this member’s currently assigned module.

Do not create migrations, change shared schema, edit Program.cs/ApplicationDbContext/shared layout or change Identity without Vaishnavi’s approval. Use module-specific DI extensions or report exact registration request to A. A module cannot pass until needed registrations and shared dependencies are available and tested.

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

## Module 9 — Customer issue reporting and tracking
**Prerequisite:** 4 + 5 merged

### Expected files / implementation scope
Existing IssueReport/IssueHistory; IssueRepository, IIssueService/IssueService, form/detail ViewModels, IssueController, Report/My/Details views.

### Copy-paste development prompt
```text
Execute Module 9 only after shared schema and Module 5 active-ATM contract are merged. Build customer complaint reporting and personal history using existing IssueReport/IssueHistory and enums. Create IssueRepository, IIssueService/IssueService, form and details ViewModels, IssueController, Report/My/Details Razor views.

Customer authorized routes only. Populate active ATMs with optional validated atmId preselection, categories ATM Out of Service, Cash Unavailable, Cash Not Dispensed, Other, Description required max 1000. Derive CustomerId from authenticated user, generate unique reference with DB collision safety, Status=Open, timestamps UTC. Store first history row and audit entry atomically. Use anti-forgery, valid enums/IDs, redirect to reference after success.

My Issues lists only current user's reports. Details query includes both ownership and issue ID (never trust route or posted owner); other customer cannot read another report. Show status, timestamps, category, ATM and history; do not allow customer to modify status. Agree/link B's search detail route only after it is ready.

Test valid complaint, invalid/inactive ATM, missing description, wrong category, unique reference, customer A vs B access to same ID, guest/admin role denied customer actions, initial history and audit. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Register two local customers.
- [ ] Customer A reports valid issue and gets unique ref.
- [ ] Verify Open, owner and first history/audit.
- [ ] Invalid ATM/category/description rejected.
- [ ] Login as B and try A URL.
- [ ] Verify own-only list, guest/admin denied customer action.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Implement customer issue reporting and ownership checks

---

## Module 10 — Admin complaint queue and resolution
**Prerequisite:** 9

### Expected files / implementation scope
AdminIssueController, IssueStatusUpdate/Queue ViewModels, existing IssueService, queue/details views.

### Copy-paste development prompt
```text
Execute Module 10 only after Module 9 approval. Add AdminIssueController, AdminIssue queue/details views and status-update ViewModel; reuse same IssueService/repository and audit service.

Protect OpsAdmin or SysAdmin. List/filter queue by status/type; show complaint history and safe customer info. Implement validated anti-forgery POST status updates. Default lifecycle Open -> InProgress -> Resolved; allow direct Open -> Resolved ONLY if team explicitly agrees; no reopening unless approved. Require nonempty resolution notes for Resolved, record old/new status, actor, notes and ChangedAtUtc, update UpdatedAtUtc and ResolvedAtUtc. Use transaction and concurrency safeguards; history and audit immutable, no fake status updates.

Test customer submits -> admin sets In Progress -> customer sees updated status -> admin resolves with notes -> customer sees notes/history. Reject resolving without notes, invalid/repeated transition, missing ID, forged customer POST, unauthorized admin route. Verify history and audit rows. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] OpsAdmin filters queue, changes Open to InProgress.
- [ ] Customer sees update.
- [ ] Try resolve without notes (reject), then resolve correctly.
- [ ] Inspect history actor/time, notes, ResolvedAtUtc, audit.
- [ ] Reject unsupported/repeated transition and forged customer POST.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Add admin complaint status management

---

## Module 11 — Admin dashboard
**Prerequisite:** 7 + 10 merged

### Expected files / implementation scope
DashboardController/Service/SummaryViewModel, Dashboard/Index view.

### Copy-paste development prompt
```text
Execute Module 11 only after Modules 7 and 10 approval/merge. Implement DashboardController, DashboardService, DashboardSummaryViewModel and dashboard Razor view; role restricted OpsAdmin/SysAdmin.

Show counts total/active/inactive ATMs, operational statuses, latest estimated cash across active ATMs, recent/outdated/missing cash updates, open/in-progress/resolved complaints; show system-only user metrics only for SysAdmin if agreed. Use existing data and correct LINQ projections; latest snapshot per ATM by timestamp then ID, not sum history; missing distinct from zero; show freshness. Do not build detailed reports yet. Coordinate shared navbar link with A. No fabricated demo totals.

Test dashboard against known seeded/manual sample records and cash/issue transitions, inactive ATM exclusion from current cash, empty DB, stale/missing updates, and customer/guest access denied. Reconcile exact counts with SQL Server Object Explorer. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Compare active/inactive ATM counts, operational status, latest balances, pending/resolved complaints with actual DB.
- [ ] Change status and reload.
- [ ] Test historical double-counting, inactive/missing/zero/stale.
- [ ] Guest and customer denied.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Implement admin dashboard metrics

---

## Module 13 — Reports and analytics
**Prerequisite:** 7 + 10 + 11

### Expected files / implementation scope
ReportController/Service, report ViewModels, Atms/Cash/Issues views.

### Copy-paste development prompt
```text
Execute Module 13 only after Modules 7/10/11 approval. Implement ReportController, ReportService, typed report ViewModels and Razor views for Atms, Cash and Issues. OpsAdmin and SysAdmin only (audit summary safe and no SysAdmin-only user details for OpsAdmin).

ATM report: by city/area, total, active/inactive, operational status. Cash report: per active ATM latest snapshot only, recent/outdated/missing count, total estimated cash, last updated; denomination aggregation only from details belonging to latest snapshots. Issue reports: count by type and status, optional filters/date range, pending/resolved. Audit activity aggregate count by entity/action without exposing sensitive detail. Use async LINQ, safe projections, bounded queries and consistent local time display; keep unknown missing separate from zero.

Test multiple ATMs/cash histories, inactive ATM, stale/missing cash, actual zero, all issue categories/statuses, report filter/date validation and admin-only access. Reconcile report totals against hand calculations and database queries; do not double-count older snapshots. STOP.
```

### Manual testing checklist (Visual Studio)
- [ ] Build Solution and run as required; use actual routes/port returned by Antigravity.
- [ ] Reconcile city/area/status grouping and issue counts.
- [ ] One ATM with 50k,60k,55k snapshots contributes only 55k.
- [ ] Aggregate only latest denomination details.
- [ ] Inactive ATM handling.
- [ ] Test stale/missing/zero and date filter.
- [ ] Admin-only access.
- [ ] Document actual pass/fail evidence and DB check results; verify no unrelated changes or data leaks.
- [ ] Ask team to approve; open reviewed PR before next module.

**Suggested commit:** Add ATM cash and issue reports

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

- Branch: feature/issues-reports
- Module:
- Commit / PR link:
- Build/test result (actual):
- Manual cases passed/failed:
- DB checks or migration result:
- Reviewer:
- Blockers / limitations:
- Manual team approval date:

Do not begin another module until the current module is tested, approved and required PRs are merged.
