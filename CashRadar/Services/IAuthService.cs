using CashRadar.ViewModels.Account;

namespace CashRadar.Services
{
    public record AuthResult(bool Succeeded, bool IsLockedOut, IReadOnlyList<string> Errors)
    {
        public static AuthResult Success() => new(true, false, Array.Empty<string>());
        public static AuthResult LockedOut(string message) => new(false, true, new[] { message });
        public static AuthResult Failure(params string[] errors) => new(false, false, errors);
        public static AuthResult Failure(IEnumerable<string> errors) => new(false, false, errors.ToArray());
    }

    public interface IAuthService
    {
        Task<AuthResult> RegisterCustomerAsync(RegisterViewModel model);
        Task<AuthResult> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
    }
}

