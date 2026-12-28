using Doccure.WebUI.Dtos.AdvancedSearchDtos;
using Doccure.WebUI.Dtos.BranchDtos;
using Doccure.WebUI.Services.AdvancedSearchServices;
using Doccure.WebUI.Services.BranchServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Doccure.WebUI.Controllers;

[AllowAnonymous]
public sealed class PublicDirectoryController(
    IAdvancedSearchService advancedSearchService,
    IBranchService branchService,
    ILogger<PublicDirectoryController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Specialities()
    {
        try
        {
            var json = await advancedSearchService.GetAggregationsAsync(HttpContext.RequestAborted);
            var result = JsonConvert.DeserializeObject<PublicSearchAggregationsDto>(json);
            return View(result?.Specialities
                .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                .OrderByDescending(x => x.Count)
                .ToList() ?? []);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException)
        {
            logger.LogWarning(exception, "Public speciality directory could not be loaded.");
            ViewBag.ApiError = "Uzmanlık alanları şu anda yüklenemiyor. Lütfen daha sonra tekrar deneyin.";
            return View(new List<PublicSearchAggregationBucketDto>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Branches()
    {
        try
        {
            var branches = await branchService.GetAllBranchesAsync();
            return View(branches.Where(x => x.Status).OrderBy(x => x.BranchName).ToList());
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Public branch directory could not be loaded.");
            ViewBag.ApiError = "Kurum ve branş bilgileri şu anda yüklenemiyor.";
            return View(new List<ResultBranchDto>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> BranchDetails(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();

        try
        {
            var branch = await branchService.GetBranchByIdAsync(id);
            if (!branch.Status) return NotFound();
            return View(branch);
        }
        catch (Exception exception) when (exception is HttpRequestException or InvalidOperationException)
        {
            logger.LogWarning(exception, "Public branch details could not be loaded for {BranchId}.", id);
            return NotFound();
        }
    }

    [HttpGet]
    public async Task<IActionResult> Cities()
    {
        try
        {
            var json = await advancedSearchService.GetAggregationsAsync(HttpContext.RequestAborted);
            var result = JsonConvert.DeserializeObject<PublicSearchAggregationsDto>(json);
            return View(result?.Cities
                .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                .OrderByDescending(x => x.Count)
                .ToList() ?? []);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException)
        {
            logger.LogWarning(exception, "Public city directory could not be loaded.");
            ViewBag.ApiError = "Şehir listesi şu anda yüklenemiyor.";
            return View(new List<PublicSearchAggregationBucketDto>());
        }
    }
}
