using Doccure.WebUI.Services.AdvancedSearchServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers
{
    [AllowAnonymous]
    public class AdvancedSearchController(IAdvancedSearchService _advancedSearchService) : Controller
    {
        [HttpGet]
        public IActionResult Index(string? query, string? city)
        {
            ViewBag.InitialQuery = query?.Trim();
            ViewBag.InitialCity = city?.Trim();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? query, string? city, string? speciality, double? minRating, bool? isAvailable, int? minExperience, string sortBy = "score", string sortOrder = "desc", int page = 1, int pageSize = 10)
        {
            var queryParams = new List<string>();

            if (!string.IsNullOrWhiteSpace(query))
            {
                queryParams.Add(
                    $"query={Uri.EscapeDataString(query)}"
                );
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                queryParams.Add(
                    $"city={Uri.EscapeDataString(city)}"
                );
            }

            if (!string.IsNullOrWhiteSpace(speciality))
            {
                queryParams.Add(
                    $"speciality={Uri.EscapeDataString(speciality)}"
                );
            }

            if (minRating.HasValue)
            {
                queryParams.Add(
    $"minRating={minRating.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}"
);
            }

            if (isAvailable.HasValue)
            {
                queryParams.Add(
                    $"isAvailable={isAvailable.Value.ToString().ToLower()}"
                );
            }

            if (minExperience.HasValue)
            {
                queryParams.Add(
                    $"minExperience={minExperience.Value}"
                );
            }

            queryParams.Add($"sortBy={Uri.EscapeDataString(sortBy)}");
            queryParams.Add($"sortOrder={Uri.EscapeDataString(sortOrder)}");
            queryParams.Add($"page={page}");
            queryParams.Add($"pageSize={pageSize}");

            var queryString = string.Join("&", queryParams);

            var content =
                await _advancedSearchService.SearchDoctorsAsync(
                    queryString
                );

            return Content(
                content,
                "application/json"
            );
        }

        [HttpGet]
        public async Task<IActionResult> Aggregations()
        {
            var content = await _advancedSearchService.GetAggregationsAsync(HttpContext.RequestAborted);
            return Content(content, "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Json(Array.Empty<object>());
            }

            var content = await _advancedSearchService.AutocompleteAsync(term);

            return Content(content, "application/json");
        }
    }
}
