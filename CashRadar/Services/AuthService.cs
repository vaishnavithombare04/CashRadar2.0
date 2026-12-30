using CashRadar.Data;
using CashRadar.Models;
using CashRadar.Security;
using CashRadar.ViewModels.Account;
using Microsoft.AspNetCore.Identity;

namespace CashRadar.Services
{
    /// <summary>
    /// Handles customer registration, authentication, and logout using ASP.NET Core Identity.
    /// </summary>
    public class AuthService : IAuthService
    {
        private const string GenericLoginError = "Invalid login attempt.";
        private const string LockedOutError = "This account is temporarily locked due to multiple failed login attempts. Please try again later.";

        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthService(
            ApplicationDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        public async Task<AuthResult> RegisterCustomerAsync(RegisterViewModel model)
        {
            var normalizedName = model.FullName.Trim();
            var normalizedEmail = model.Email.Trim();

            if (!await _roleManager.RoleExistsAsync(AppRoles.Customer))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(AppRoles.Customer));
                if (!roleResult.Succeeded)
                {
                    return AuthResult.Failure(roleResult.Errors.Select(e => e.Description));
                }
            }

            var user = new ApplicationUser
            {
                UserName = normalizedEmail,
                Email = normalizedEmail,
                FullName = normalizedName,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return AuthResult.Failure(createResult.Errors.Select(e => e.Description));
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, AppRoles.Customer);
            if (!addRoleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return AuthResult.Failure("Registration could not be completed. Please try again.");
            }

            await transaction.CommitAsync();

            await _signInManager.SignInAsync(user, isPersistent: false);
            return AuthResult.Success(new[] { AppRoles.Customer });
        }

        public async Task<AuthResult> LoginAsync(LoginViewModel model)
        {
            var email = model.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null || !user.IsActive)
            {
                return AuthResult.Failure(GenericLoginError);
            }

            var signInResult = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (signInResult.IsLockedOut)
            {
                return AuthResult.LockedOut(LockedOutError);
            }

            if (!signInResult.Succeeded)
            {
                return AuthResult.Failure(GenericLoginError);
            }

            var roles = (await _userManager.GetRolesAsync(user)).ToArray();
            return AuthResult.Success(roles);
        }

        public Task LogoutAsync()
        {
            return _signInManager.SignOutAsync();
        }
    }
}

