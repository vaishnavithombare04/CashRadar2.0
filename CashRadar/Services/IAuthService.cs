using CashRadar.ViewModels.Account;

namespace CashRadar.Services
{
    public record AuthResult(bool Succeeded, bool IsLockedOut, IReadOnlyList<string> Errors, IReadOnlyList<string> Roles)
    {
        public static AuthResult Success(IReadOnlyList<string>? roles = null) =>
            new(true, false, Array.Empty<string>(), roles ?? Array.Empty<string>());

        public static AuthResult LockedOut(string message) =>
            new(false, true, new[] { message }, Array.Empty<string>());

        public static AuthResult Failure(params string[] errors) =>
            new(false, false, errors, Array.Empty<string>());

        public static AuthResult Failure(IEnumerable<string> errors) =>
            new(false, false, errors.ToArray(), Array.Empty<string>());
    }

    public interface IAuthService
    {
        Task<AuthResult> RegisterCustomerAsync(RegisterViewModel model);
        Task<AuthResult> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
    }
}
