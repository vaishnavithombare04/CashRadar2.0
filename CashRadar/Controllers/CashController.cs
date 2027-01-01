using System.Security.Claims;
using CashRadar.Models.Enums;
using CashRadar.Security;
using CashRadar.Services;
using CashRadar.ViewModels.Cash;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CashRadar.Controllers
{
    [Authorize(Policy = AppPolicies.OpsAdminOrSysAdmin)]
    public class CashController : Controller
    {
        private readonly ICashAvailabilityService _cashService;

        public CashController(ICashAvailabilityService cashService)
        {
            _cashService = cashService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var viewModel = await _cashService.GetAdminOverviewAsync(cancellationToken);
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Update(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var model = await _cashService.BuildUpdateViewModelAsync(id, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            PopulateTransactionTypes();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            long id,
            [Bind("TransactionType,Remarks,ExpectedLatestCashUpdateId,Entries")]
            CashUpdateViewModel model,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (actorUserId is null)
            {
                return Forbid();
            }

            if (!Enum.IsDefined(model.TransactionType))
            {
                ModelState.AddModelError(nameof(model.TransactionType), "Select a valid cash transaction type.");
            }

            if (!ModelState.IsValid)
            {
                var hydrated = await HydrateUpdateModelAsync(id, model, cancellationToken);
                if (hydrated is null)
                {
                    return NotFound();
                }

                PopulateTransactionTypes();
                return View(hydrated);
            }

            var result = await _cashService.RecordCashTransactionAsync(id, model, actorUserId, cancellationToken);
            if (!result.Succeeded)
            {
                if (result.ErrorType == CashOperationErrorType.NotFound)
                {
                    return NotFound();
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }

                var hydrated = await HydrateUpdateModelAsync(id, model, cancellationToken);
                if (hydrated is null)
                {
                    return NotFound();
                }

                PopulateTransactionTypes();
                return View(hydrated);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(History), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> History(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var viewModel = await _cashService.GetHistoryViewModelAsync(id, cancellationToken);
            if (viewModel is null)
            {
                return NotFound();
            }

            return View(viewModel);
        }

        private async Task<CashUpdateViewModel?> HydrateUpdateModelAsync(
            long atmId,
            CashUpdateViewModel posted,
            CancellationToken cancellationToken)
        {
            var fresh = await _cashService.BuildUpdateViewModelAsync(atmId, cancellationToken);
            if (fresh is null)
            {
                return null;
            }

            // Preserve user's posted transaction inputs while keeping current trusted display data from DB.
            fresh.TransactionType = posted.TransactionType;
            fresh.Remarks = posted.Remarks;

            var postedCounts = (posted.Entries ?? [])
                .GroupBy(e => e.DenominationId)
                .ToDictionary(g => g.Key, g => g.First().NoteCount);

            foreach (var entry in fresh.Entries)
            {
                if (postedCounts.TryGetValue(entry.DenominationId, out var count))
                {
                    entry.NoteCount = count;
                }
            }

            return fresh;
        }

        private void PopulateTransactionTypes()
        {
            ViewBag.TransactionTypeOptions = new List<SelectListItem>
            {
                new("Cash Deposit (Add Notes)", CashTransactionType.CashDeposit.ToString()),
                new("Cash Withdrawal (Subtract Notes)", CashTransactionType.CashWithdrawal.ToString())
            };
        }
    }
}
