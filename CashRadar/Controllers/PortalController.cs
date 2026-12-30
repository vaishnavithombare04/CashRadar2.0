using CashRadar.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CashRadar.Controllers
{
    /// <summary>
    /// Role-protected placeholder routes for verifying role-based authorization until full feature modules are built.
    /// </summary>
    [Authorize]
    public class PortalController : Controller
    {
        [HttpGet]
        [Authorize(Policy = AppPolicies.CustomerOnly)]
        public IActionResult Customer()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Policy = AppPolicies.OpsAdminOrSysAdmin)]
        public IActionResult Ops()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Policy = AppPolicies.SysAdminOnly)]
        public IActionResult SysAdmin()
        {
            return View();
        }
    }
}

