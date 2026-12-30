# Module 2 Progress — Customer Registration, Login and Logout

- **Branch:** `vaish`
- **Owner:** Vaishnavi (Authentication, Security & Database Lead)
- **Status:** Implemented — Awaiting Manual Team Test & Approval

## Goal
Implement custom CashRadar customer registration, login, and logout on the existing ASP.NET Core Identity MVC project using `ApplicationUser`, `Customer` role assignment, lockout, anti-forgery, and route protection against built-in Identity UI bypass.

## Prerequisites
- Module 0 (Project & Git baseline) verified.
- Module 1 (`CashRadarDB` LocalDB + `CreateIdentitySchema` migration) verified.

## Files Added / Modified
- `CashRadar/Models/ApplicationUser.cs` (added): Extends `IdentityUser` with `FullName` (2–100), `IsActive` (default `true`), `CreatedAtUtc` (default `DateTime.UtcNow`).
- `CashRadar/Models/RoleNames.cs` (added): Canonical role constants (`Customer`, `OpsAdmin`, `SysAdmin`).
- `CashRadar/Data/ApplicationDbContext.cs` (modified): Inherits `IdentityDbContext<ApplicationUser>` and configures `FullName`, `IsActive`, `CreatedAtUtc` column constraints.
- `CashRadar/Program.cs` (modified): Configures `AddDefaultIdentity<ApplicationUser>` with `.AddRoles<IdentityRole>()`, `.AddEntityFrameworkStores<ApplicationDbContext>()`, unique email, password policy (min 8, upper/lower/digit/special), lockout (5 attempts / 15 min), `RequireConfirmedAccount = false` (no mail sender configured for local demo), `ConfigureApplicationCookie` (`/Account/Login`, `/Account/Logout`, `/Account/AccessDenied`), `IAuthService` DI registration, and explicit `UseAuthentication()` before `UseAuthorization()`.
- `CashRadar/ViewModels/Account/RegisterViewModel.cs` (added): Validated registration view model without any role field.
- `CashRadar/ViewModels/Account/LoginViewModel.cs` (added): Validated login view model with `RememberMe` and `ReturnUrl`.
- `CashRadar/Services/IAuthService.cs` & `CashRadar/Services/AuthService.cs` (added): Idempotent `Customer` role creation, transactional user creation + role assignment, `IsActive` check, `PasswordSignInAsync` with `lockoutOnFailure: true`, generic login error, and sign-out.
- `CashRadar/Controllers/AccountController.cs` (added): `Register` (GET/POST), `Login` (GET/POST), `Logout` (POST with `[Authorize]` + `[ValidateAntiForgeryToken]`), `AccessDenied` (GET), and `Url.IsLocalUrl` returnUrl sanitization.
- `CashRadar/Views/Account/Register.cshtml`, `Login.cshtml`, `AccessDenied.cshtml` (added): Strongly typed Bootstrap Razor views with client/server validation.
- `CashRadar/Views/Shared/_LoginPartial.cshtml` (modified): Updated generic `IdentityUser` to `ApplicationUser` and wired `Register`, `Login`, and POST `Logout` to `AccountController`.
- `CashRadar/Areas/Identity/Pages/Account/Register.cshtml(.cs)`, `Login.cshtml(.cs)`, `Logout.cshtml(.cs)` (added): Overrides built-in Identity UI routes so `/Identity/Account/Register` and `/Identity/Account/Login` redirect to `AccountController` and cannot bypass custom rules, while preserving `/Identity/Account/Manage/*`.

## Database / Migration Changes
- Preserved `00000000000000_CreateIdentitySchema`.
- Coordinator-only migration required in Visual Studio Package Manager Console (Default project: `CashRadar`):
  1. `Add-Migration AddApplicationUser`
  2. Review `Up` / `Down` (additive columns on `AspNetUsers`: `FullName`, `IsActive`, `CreatedAtUtc`) and `ApplicationDbContextModelSnapshot`.
  3. `Update-Database`

## Manual Testing Checklist
1. Register new customer via `/Account/Register` -> verify `AspNetUsers` has hashed `PasswordHash`, `FullName`, `IsActive = 1`, `CreatedAtUtc`, and `AspNetUserRoles` maps to `Customer`.
2. Verify missing required fields, invalid email, duplicate email, password mismatch, and weak password are rejected.
3. Verify `/Identity/Account/Register` and `/Identity/Account/Login` redirect to `/Account/Register` and `/Account/Login` (no bypass).
4. Verify login success, generic error on wrong password, lockout after 5 failed attempts, and `IsActive = 0` rejection.
5. Verify POST `/Account/Logout` signs out and GET `/Account/Logout` is not allowed.

## Suggested Commit Message
`feat(auth): implement ApplicationUser and custom customer Register/Login/Logout (Module 2)`

