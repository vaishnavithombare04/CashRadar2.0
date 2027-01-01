using CashRadar.Models;
using CashRadar.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CashRadar.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAtmSearchService _searchService;

        public HomeController(IAtmSearchService searchService)
        {
            _searchService = searchService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var viewModel = await _searchService.GetLandingPageAsync(recentCount: 6, cancellationToken);
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
