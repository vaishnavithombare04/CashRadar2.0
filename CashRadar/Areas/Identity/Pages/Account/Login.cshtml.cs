using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashRadar.Areas.Identity.Pages.Account
{
    /// <summary>
    /// Redirects built-in Identity UI login route to AccountController so IsActive and lockout rules cannot be bypassed.
    /// </summary>
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        public IActionResult OnGet(string? returnUrl = null)
        {
            return RedirectToAction("Login", "Account", new { area = "", returnUrl });
        }

        public IActionResult OnPost(string? returnUrl = null)
        {
            return RedirectToAction("Login", "Account", new { area = "", returnUrl });
        }
    }
}

