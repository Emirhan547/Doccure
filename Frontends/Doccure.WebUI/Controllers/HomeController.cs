using Doccure.WebUI.Dtos.AdvancedSearchDtos;
using Doccure.WebUI.Services.AdvancedSearchServices;
using Doccure.WebUI.ViewModels;
using Doccure.WebUI.ViewModels.Public;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;

namespace Doccure.WebUI.Controllers;

[AllowAnonymous]
public class HomeController(
    IAdvancedSearchService advancedSearchService,
    ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "Home", new { area = "Admin" });
            // Doctors can browse the public homepage and return to their workspace
            // through the public header's "Panelim" link. Patients keep their dashboard redirect.
            if (User.IsInRole("Patient")) return RedirectToAction("Index", "Dashboard");
        }

        var model = new PublicHomeViewModel();

        var aggregationTask = advancedSearchService.GetAggregationsAsync();
        var doctorsTask = advancedSearchService.SearchDoctorsAsync(
            "sortBy=rating&sortOrder=desc&page=1&pageSize=6");

        try
        {
            var aggregations = JsonConvert.DeserializeObject<PublicSearchAggregationsDto>(
                await aggregationTask);
            if (aggregations is not null)
            {
                model.TotalDoctors = aggregations.TotalDoctor;
                model.AverageRating = aggregations.AverageRating;
                model.Specialities = aggregations.Specialities
                    .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                    .OrderByDescending(x => x.Count)
                    .Take(8)
                    .Select(x => new PublicSearchBucketViewModel { Name = x.Name, Count = x.Count })
                    .ToList();
                model.Cities = aggregations.Cities
                    .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                    .OrderByDescending(x => x.Count)
                    .Take(8)
                    .Select(x => new PublicSearchBucketViewModel { Name = x.Name, Count = x.Count })
                    .ToList();
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException)
        {
            logger.LogWarning(exception, "Public homepage aggregations could not be loaded.");
            ViewBag.DiscoveryUnavailable = true;
        }

        try
        {
            var search = JsonConvert.DeserializeObject<PublicDoctorSearchResponseDto>(await doctorsTask);
            if (search is not null)
            {
                if (model.TotalDoctors == 0)
                    model.TotalDoctors = search.Pagination?.Total ?? 0;

                model.FeaturedDoctors = search.Data
                    .Where(x => x.Doctor is not null && x.Doctor.DoctorId > 0)
                    .Select(x => new PublicDoctorCardViewModel
                    {
                        DoctorId = x.Doctor!.DoctorId,
                        FullName = x.Doctor.FullName,
                        Speciality = x.Doctor.Speciality,
                        BranchName = x.Doctor.BranchName,
                        City = x.Doctor.City,
                        ImageUrl = x.Doctor.ImageUrl,
                        Rating = x.Doctor.Rating,
                        ExperienceYear = x.Doctor.ExperienceYear,
                        IsAvailable = x.Doctor.IsAvailable
                    })
                    .ToList();
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException)
        {
            logger.LogWarning(exception, "Public homepage featured doctors could not be loaded.");
            ViewBag.DiscoveryUnavailable = true;
        }

        return View(model);
    }

    public IActionResult Privacy() => View();
    public IActionResult About() => View();
    public IActionResult HowItWorks() => View();
    public IActionResult Faq() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
