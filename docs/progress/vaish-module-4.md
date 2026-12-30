# Module 4 Progress — Shared Schema and Audit Foundation

- **Branch:** `vaish`
- **Owner:** Vaishnavi (Authentication, Security & Database Lead / Migration Coordinator)
- **Status:** Implemented — Awaiting Migration Creation, Local DB Verification & Team Approval

## Goal
Implement the approved shared domain models, EF Core `IEntityTypeConfiguration<T>` mappings, `ApplicationDbContext` DbSets, idempotent master lookup seeder, and `IAuditService` / `AuditService` + `AuditActions` shared contract.

## Prerequisites
- Module 3 approved.
- Team schema-design and ownership contract explicitly confirmed before implementation.

## Files Added / Modified
- `CashRadar/Models/Enums/DomainEnums.cs` (added): `OperationalStatus`, `CashTransactionType`, `FreshnessStatus` (calculated only), `IssueType`, `IssueStatus`.
- `CashRadar/Models/Domain/Atm.cs` (added): `Atm` entity with `RowVersion` optimistic concurrency.
- `CashRadar/Models/Domain/AtmServiceType.cs` (added): `AtmServiceType` and `AtmServiceMapping` (composite key).
- `CashRadar/Models/Domain/CashModels.cs` (added): `CashDenomination`, `CashUpdate`, `CashUpdateDetail`.
- `CashRadar/Models/Domain/IssueAndAuditModels.cs` (added): `IssueReport` (with `RowVersion`), `IssueHistory`, `AuditLog`.
- `CashRadar/Data/Configurations/AtmConfigurations.cs`, `CashConfigurations.cs`, `IssueAndAuditConfigurations.cs` (added): `IEntityTypeConfiguration<T>` classes with `DeleteBehavior.Restrict`, `decimal(12,2)` precision, check constraints, unique constraints, and search/snapshot/history indexes.
- `CashRadar/Data/ApplicationDbContext.cs` (modified): Added 9 `DbSet<T>` properties and `ApplyConfigurationsFromAssembly`.
- `CashRadar/Data/DomainMasterSeeder.cs` (added): Idempotently seeds `AtmServiceTypes` (`Cash Withdrawal`, `Balance Enquiry`, `Cash Deposit`, `Mini Statement`, `PIN Change`) and `CashDenominations` (`100`, `200`, `500`).
- `CashRadar/Security/AuditActions.cs` (added): Shared action constants (`CREATE_ATM`, `UPDATE_ATM`, `ATM_STATUS_CHANGE`, `ACTIVATE_ATM`, `DEACTIVATE_ATM`, `UPDATE_CASH`, `CREATE_ISSUE_REPORT`, `UPDATE_ISSUE_STATUS`, `UPDATE_USER_ROLE`, `ACTIVATE_USER`, `DEACTIVATE_USER`).
- `CashRadar/Services/IAuditService.cs` & `CashRadar/Services/AuditService.cs` (added): Stages `AuditLog` entries onto `ApplicationDbContext` for atomic transaction commits.
- `CashRadar/Program.cs` (modified): Registers `IAuditService` and runs `DomainMasterSeeder.SeedAsync` on startup.

## Database / Migration Changes (Coordinator Only)
1. Verify previous migrations are applied (`Get-Migration`).
2. Run `Add-Migration AddDomainSchema` in Visual Studio Package Manager Console (Default project: `CashRadar`).
3. Review generated `Up` / `Down` and `ApplicationDbContextModelSnapshot` for all 9 tables, `DeleteBehavior.Restrict`, `decimal(12,2)`, unique indexes, and check constraints.
4. Run `Update-Database`.

## Shared Handoff Contract (After PR Merges to `develop`)
- B and C must pull `develop`, run `Update-Database` locally (never `Add-Migration`), and use `ApplicationDbContext`, `CashRadar.Models.Domain.*`, `CashRadar.Models.Enums.*`, `CashRadar.Security.AuditActions`, and `CashRadar.Services.IAuditService`.

## Suggested Commit Message
`feat(schema): add shared domain models, EF configurations, master seeder, and IAuditService (Module 4)`

