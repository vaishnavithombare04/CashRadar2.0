# Module 3 Progress — Role Authorization and Account Security

- **Branch:** `vaish`
- **Owner:** Vaishnavi (Authentication, Security & Database Lead)
- **Status:** Implemented — Awaiting Manual Team Test & Approval

## Goal
Implement role-based authorization (`Customer`, `OpsAdmin`, `SysAdmin`), idempotent `IdentitySeeder` using Visual Studio User Secrets for the initial `SysAdmin` (and optional opt-in `OpsAdmin`), role-based post-login redirects, role-scoped navbar links, authorization policies, and `IsActive` + security stamp validation on authenticated cookie requests.

## Prerequisites
- Module 2 (`ApplicationUser`, `AddApplicationUser` migration, `AccountController`, `AuthService`) approved and migrated.

## Files Added / Modified
- `CashRadar/Security/AppRoles.cs` (added): Canonical role constants (`Customer`, `OpsAdmin`, `SysAdmin`, `All`).
- `CashRadar/Security/AppPolicies.cs` (added): Policy name constants (`CustomerOnly`, `OpsAdminOrSysAdmin`, `SysAdminOnly`).
- `CashRadar/Models/RoleNames.cs` (removed): Replaced by `Security/AppRoles.cs` to avoid duplicate role constants.
- `CashRadar/Data/IdentitySeeder.cs` (added): Idempotently seeds `Customer`, `OpsAdmin`, `SysAdmin` roles and one initial `SysAdmin` from User Secrets (`Seed:SysAdmin:Email`, `Seed:SysAdmin:Password`, optional `Seed:SysAdmin:FullName`). Optional `OpsAdmin` is seeded only if `Seed:OpsAdmin:Enabled` is `true` and its User Secrets are set.
- `CashRadar/Program.cs` (modified): Added `SecurityStampValidatorOptions` (`ValidationInterval = 30s`), `OnValidatePrincipal` cookie event checking `SecurityStampValidator.ValidatePrincipalAsync` + `user.IsActive`, `AddAuthorization` policies, and `IdentitySeeder.SeedAsync` on startup.
- `CashRadar/Services/IAuthService.cs` & `CashRadar/Services/AuthService.cs` (modified): Updated to `AppRoles` and returns user roles in `AuthResult` for role-based login redirects.
- `CashRadar/Controllers/AccountController.cs` (modified): `RedirectAfterLogin` honors local `returnUrl` or redirects `SysAdmin` → `/Portal/SysAdmin`, `OpsAdmin` → `/Portal/Ops`, `Customer` → `/`.
- `CashRadar/Controllers/PortalController.cs` & `CashRadar/Views/Portal/{Customer,Ops,SysAdmin}.cshtml` (added): Policy-protected placeholder routes clearly labeled as future workspaces for authorization verification.
- `CashRadar/Views/Shared/_Layout.cshtml` (modified): Role-scoped navbar links.

## Database / Migration Changes
- None. No new tables or columns added in Module 3.

## Local User Secrets Keys (Visual Studio → Right-click `CashRadar` → Manage User Secrets)
```json
{
  "Seed": {
    "SysAdmin": {
      "Email": "<your-local-sysadmin-email>",
      "Password": "<strong-local-password>",
      "FullName": "System Administrator"
    }
  }
}
```
Optional `OpsAdmin` (only if team explicitly requests a demo OpsAdmin):
```json
{
  "Seed": {
    "OpsAdmin": {
      "Enabled": true,
      "Email": "<your-local-opsadmin-email>",
      "Password": "<strong-local-password>",
      "FullName": "Operations Administrator"
    }
  }
}
```

## Manual Testing Checklist
1. Configure `Seed:SysAdmin:Email` and `Seed:SysAdmin:Password` in Manage User Secrets, run app, and confirm `AspNetRoles` has `Customer`, `OpsAdmin`, `SysAdmin` and `AspNetUsers` has the seeded `SysAdmin`.
2. Log in as `SysAdmin` → redirects to `/Portal/SysAdmin`; navbar shows `Ops Portal` and `SysAdmin Portal` (not `Customer Portal`).
3. Register/log in as `Customer` → redirects to `/`; navbar shows `Customer Portal` only; direct access to `/Portal/Ops` or `/Portal/SysAdmin` redirects to `/Account/AccessDenied`.
4. Access `/Portal/SysAdmin` while logged out → redirects to `/Account/Login?ReturnUrl=...`.
5. Set `IsActive = 0` on a logged-in user in `AspNetUsers` and refresh → cookie principal is rejected and user is signed out.
6. Test safe redirect (`/Account/Login?returnUrl=https://evil.com`) → redirects safely to role default, not external URL.

## Suggested Commit Message
`feat(security): add AppRoles, IdentitySeeder, policies, and IsActive cookie validation (Module 3)`

