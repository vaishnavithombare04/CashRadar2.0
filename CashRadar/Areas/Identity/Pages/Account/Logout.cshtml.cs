using CashRadar.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashRadar.Areas.Identity.Pages.Account
{
    /// <summary>
    /// Handles or redirects built-in Identity UI logout route to AccountController.
    /// </summary>
    [Authorize]
    public class LogoutModel : PageModel
    {
        private readonly IAuthService _authService;

        public LogoutModel(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult OnGet()
        {
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        public async Task<IActionResult> OnPost()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}

