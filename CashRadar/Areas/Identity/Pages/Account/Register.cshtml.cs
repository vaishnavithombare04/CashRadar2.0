using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CashRadar.Areas.Identity.Pages.Account
{
    /// <summary>
    /// Redirects built-in Identity UI register route to AccountController so custom Customer role assignment cannot be bypassed.
    /// </summary>
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        public IActionResult OnGet(string? returnUrl = null)
        {
            return RedirectToAction("Register", "Account", new { area = "", returnUrl });
        }

        public IActionResult OnPost(string? returnUrl = null)
        {
            return RedirectToAction("Register", "Account", new { area = "", returnUrl });
        }
    }
}

