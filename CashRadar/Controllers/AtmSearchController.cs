using CashRadar.Services;
using CashRadar.ViewModels.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CashRadar.Controllers
{
    [AllowAnonymous]
    public class AtmSearchController : Controller
    {
        private readonly IAtmSearchService _searchService;

        public AtmSearchController(IAtmSearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            [FromQuery] AtmSearchCriteriaViewModel criteria,
            CancellationToken cancellationToken = default)
        {
            var viewModel = await _searchService.SearchAsync(criteria, cancellationToken);
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var viewModel = await _searchService.GetPublicDetailsAsync(id, cancellationToken);
            if (viewModel is null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}
