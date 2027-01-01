using CashRadar.Services;
using CashRadar.Repositories;
using CashRadar.ViewModels.Issue;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CashRadar.Controllers
{
    [Authorize(Roles = "Customer")]
    public class IssueController : Controller
    {
        //Declare the dependency
        private readonly IIssueService _issueService;
        //You need the ATM repository to retrieve active ATMs.
        private readonly IAtmRepository _atmRepository;

        //Inject it through the constructor
        public IssueController(
            IIssueService issueService,
            IAtmRepository atmRepository)
        {
            _issueService = issueService;
            _atmRepository = atmRepository;
        }
        //display complaint form, which is in view
        [HttpGet]
        [Authorize(Roles ="Customer")]
        public async Task<IActionResult> Report(long? atmId)
        {
            //Retrive all active atms
            var atms = await _atmRepository.GetActiveForSelectionAsync();

           

            //create an empty complaint form model
            var model = new IssueReportViewModel();

            //Preselect ATM if it exists in the active Atm list
            if (atmId.HasValue && atms.Any(a=>a.AtmId==atmId.Value))
            {
                model.AtmId = atmId.Value;
                //Whether the customer has provided an ATM ID.
                //Whether that ATM exists in the active ATM list.
            }
            //prepare ATM dropdown
            ViewBag.Atms = new SelectList(
                atms,
                "AtmId",
                "AtmCode",
                model.AtmId);
            return View(model);
        }

        //Display customer's complaints
        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> My()
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Verify customer identity
            if (string.IsNullOrEmpty(customerId))
            {
                return Unauthorized();
            }
            // Retrieve all complaints belonging to this customer
            var issues = await _issueService.GetMyIssueAsync(customerId);
            // Pass complaints to the Razor View
            return View(issues);
        }

        //Display complaint details and history
        [HttpGet]
        [Authorize(Roles ="Customer")]
        public async Task<IActionResult> Details(long id)
        {
            // 1. Retrieve authenticated customer ID
            var customerId =  User.FindFirstValue(ClaimTypes.NameIdentifier);
            // 2. Validate customer identity
            if (string.IsNullOrEmpty(customerId))
            {
                return Unauthorized(); //	401 — authentication required
            }
            // 3. Retrieve the specific complaint
            var issue = await _issueService.GetIssueDetailsAsync(id,customerId);
            // 4. Return NotFound() if complaint is null
            if (issue == null)
            {
                return NotFound(); //404 — resource not found
            }
            // 5. Return the complaint to the View
            return View(issue);
            
        }

    }
}
