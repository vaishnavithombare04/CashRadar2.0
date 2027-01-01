using System.Security.Claims;
using CashRadar.Models.Enums;
using CashRadar.Security;
using CashRadar.Services;
using CashRadar.ViewModels.Atm;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CashRadar.Controllers
{
    [Authorize(Policy = AppPolicies.OpsAdminOrSysAdmin)]
    public class AdminAtmController : Controller
    {
        private readonly IAtmService _atmService;

        public AdminAtmController(IAtmService atmService)
        {
            _atmService = atmService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? search = null,
            OperationalStatus? operationalStatus = null,
            bool? isActive = null,
            CancellationToken cancellationToken = default)
        {
            var viewModel = await _atmService.GetAdminListAsync(search, operationalStatus, isActive, cancellationToken);
            PopulateStatusOptions();
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
        {
            PopulateStatusOptions();
            var model = new AtmFormViewModel
            {
                OperationalStatus = OperationalStatus.Active,
                AvailableServices = await _atmService.GetServiceCheckboxOptionsAsync(cancellationToken: cancellationToken)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("AtmCode,BranchName,AddressLine,Area,City,State,PinCode,ContactDetails,OperationalStatus,SelectedServiceIds")]
            AtmFormViewModel model,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            if (actorUserId is null)
            {
                return Forbid();
            }

            if (!Enum.IsDefined(model.OperationalStatus))
            {
                ModelState.AddModelError(nameof(model.OperationalStatus), "Select a valid operational status.");
            }

            if (!ModelState.IsValid)
            {
                PopulateStatusOptions();
                model.AvailableServices = await _atmService.GetServiceCheckboxOptionsAsync(model.SelectedServiceIds, cancellationToken);
                return View(model);
            }

            var result = await _atmService.CreateAtmAsync(model, actorUserId, cancellationToken);
            if (!result.Succeeded)
            {
                ApplyErrorsToModelState(result);
                PopulateStatusOptions();
                model.AvailableServices = await _atmService.GetServiceCheckboxOptionsAsync(model.SelectedServiceIds, cancellationToken);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var model = await _atmService.GetForEditAsync(id, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            ViewData["AtmId"] = id;
            PopulateStatusOptions();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            long id,
            [Bind("AtmCode,BranchName,AddressLine,Area,City,State,PinCode,ContactDetails,OperationalStatus,RowVersion,SelectedServiceIds")]
            AtmFormViewModel model,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var actorUserId = GetCurrentUserId();
            if (actorUserId is null)
            {
                return Forbid();
            }

            if (!Enum.IsDefined(model.OperationalStatus))
            {
                ModelState.AddModelError(nameof(model.OperationalStatus), "Select a valid operational status.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["AtmId"] = id;
                PopulateStatusOptions();
                model.AvailableServices = await _atmService.GetServiceCheckboxOptionsAsync(model.SelectedServiceIds, cancellationToken);
                return View(model);
            }

            var result = await _atmService.UpdateAtmAsync(id, model, actorUserId, cancellationToken);
            if (!result.Succeeded)
            {
                if (result.ErrorType == AtmOperationErrorType.NotFound)
                {
                    return NotFound();
                }

                ApplyErrorsToModelState(result);
                ViewData["AtmId"] = id;
                PopulateStatusOptions();
                model.AvailableServices = await _atmService.GetServiceCheckboxOptionsAsync(model.SelectedServiceIds, cancellationToken);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Services(CancellationToken cancellationToken = default)
        {
            var viewModel = await _atmService.GetServiceTypesPageAsync(cancellationToken);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateService(
            [Bind(Prefix = "NewService")] AtmServiceTypeFormViewModel model,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            if (actorUserId is null)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                var pageModel = await _atmService.GetServiceTypesPageAsync(cancellationToken);
                pageModel.NewService = model;
                return View(nameof(Services), pageModel);
            }

            var result = await _atmService.CreateServiceTypeAsync(model.ServiceName, actorUserId, cancellationToken);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(Services));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RenameService(
            long id,
            string serviceName,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid service ID.";
                return RedirectToAction(nameof(Services));
            }

            var actorUserId = GetCurrentUserId();
            if (actorUserId is null)
            {
                return Forbid();
            }

            var result = await _atmService.RenameServiceTypeAsync(id, serviceName, actorUserId, cancellationToken);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(Services));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(
            long id,
            OperationalStatus operationalStatus,
            string? rowVersion,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ATM ID.";
                return RedirectToAction(nameof(Index));
            }

            var actorUserId = GetCurrentUserId();
            if (actorUserId is null)
            {
                return Forbid();
            }

            var result = await _atmService.ChangeOperationalStatusAsync(
                id, operationalStatus, rowVersion, actorUserId, cancellationToken);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(
            long id,
            string? rowVersion,
            CancellationToken cancellationToken = default)
        {
            return await ToggleActiveStateAsync(id, isActive: false, rowVersion, cancellationToken);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(
            long id,
            string? rowVersion,
            CancellationToken cancellationToken = default)
        {
            return await ToggleActiveStateAsync(id, isActive: true, rowVersion, cancellationToken);
        }

        private async Task<IActionResult> ToggleActiveStateAsync(
            long id,
            bool isActive,
            string? rowVersion,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ATM ID.";
                return RedirectToAction(nameof(Index));
            }

            var actorUserId = GetCurrentUserId();
            if (actorUserId is null)
            {
                return Forbid();
            }

            var result = await _atmService.SetActiveStateAsync(id, isActive, rowVersion, actorUserId, cancellationToken);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private void ApplyErrorsToModelState(AtmOperationResult result)
        {
            foreach (var (field, error) in result.FieldErrors)
            {
                ModelState.AddModelError(field, error);
            }

            if (result.FieldErrors.Count == 0 && !string.IsNullOrWhiteSpace(result.Message))
            {
                ModelState.AddModelError(string.Empty, result.Message);
            }
        }

        private void PopulateStatusOptions()
        {
            ViewBag.OperationalStatusOptions = new List<SelectListItem>
            {
                new("Active", OperationalStatus.Active.ToString()),
                new("Out of Service", OperationalStatus.OutOfService.ToString()),
                new("Temporarily Closed", OperationalStatus.TemporarilyClosed.ToString())
            };
        }
    }
}
