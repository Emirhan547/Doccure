using Doccure.WebUI.Dtos.BranchDtos;
using Doccure.WebUI.Dtos.DoctorDtos;
using Doccure.WebUI.Services.BranchServices;
using Doccure.WebUI.Services.DoctorServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class DoctorController(IDoctorService doctorService,IBranchService branchService,ILogger<DoctorController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> DoctorList()
    {
        try
        {
            var doctors = await doctorService.GetAllDoctorsAsync();
            try
            {
                var branches = await branchService.GetAllBranchesAsync();
                ViewBag.BranchNames = branches.ToDictionary(branch => branch.BranchId,branch => branch.BranchName,StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
            {
                logger.LogWarning(exception, "Doktor listesi için branş adları alınamadı.");
                ViewBag.BranchNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }

            return View(doctors);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Doktor listesi yüklenemedi.");
            ViewBag.ApiError = GetUserMessage(exception);
            return View(new List<ResultDoctorDto>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> CreateDoctor()
    {
        await LoadBranchesAsync();
        return View(new CreateDoctorDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDoctor(CreateDoctorDto dto)
    {
        NormalizeCollections(dto);
        if (!ModelState.IsValid)
        {
            await LoadBranchesAsync();
            return View(dto);
        }

        try
        {
            await doctorService.CreateDoctorAsync(dto);
            TempData["SuccessMessage"] = "Doktor başarıyla oluşturuldu.";
            return RedirectToAction(nameof(DoctorList));
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, GetUserMessage(exception));
            await LoadBranchesAsync();
            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> UpdateDoctor(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();

        try
        {
            var value = await doctorService.GetDoctorByIdAsync(id);
            var dto = new UpdateDoctorDto
            {
                DoctorId = value.DoctorId,
                Name = value.Name,
                Surname = value.Surname,
                BranchId = value.BranchId,
                Email = value.Email,
                Phone = value.Phone,
                ImageUrl = value.ImageUrl,
                About = value.About,
                ExperienceYear = value.ExperienceYear,
                PricePerHour = value.PricePerHour,
                Educations = value.Educations ?? [],
                Experiences = value.Experiences ?? [],
                Awards = value.Awards ?? [],
                Locations = value.Locations ?? [],
                Services = value.Services ?? [],
                Specializations = value.Specializations ?? []
            };

            await LoadBranchesAsync();
            return View(dto);
        }
        catch (Exception exception)
        {
            TempData["ErrorMessage"] = GetUserMessage(exception);
            return RedirectToAction(nameof(DoctorList));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDoctor(UpdateDoctorDto dto)
    {
        NormalizeCollections(dto);
        if (!ModelState.IsValid)
        {
            await LoadBranchesAsync();
            return View(dto);
        }

        try
        {
            await doctorService.UpdateDoctorAsync(dto);
            TempData["SuccessMessage"] = "Doktor bilgileri güncellendi.";
            return RedirectToAction(nameof(DoctorList));
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, GetUserMessage(exception));
            await LoadBranchesAsync();
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();

        try
        {
            await doctorService.DeleteDoctorAsync(id);
            TempData["SuccessMessage"] = "Doktor kaydı silindi.";
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Doktor kaydı silinemedi: {DoctorId}", id);
            TempData["ErrorMessage"] = GetUserMessage(exception);
        }

        return RedirectToAction(nameof(DoctorList));
    }

    private async Task LoadBranchesAsync()
    {
        try
        {
            ViewBag.Branches = await branchService.GetAllBranchesAsync();
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Doktor formu için branş listesi yüklenemedi.");
            ViewBag.Branches = new List<ResultBranchDto>();
            ModelState.AddModelError(string.Empty, "Branş listesi yüklenemedi. Branş servisini kontrol edin.");
        }
    }

    private static void NormalizeCollections(CreateDoctorDto dto)
    {
        dto.Educations ??= [];
        dto.Experiences ??= [];
        dto.Awards ??= [];
        dto.Locations ??= [];
        dto.Services = (dto.Services ?? [])
            .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToList();
        dto.Specializations = (dto.Specializations ?? [])
            .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToList();
    }

    private static void NormalizeCollections(UpdateDoctorDto dto)
    {
        dto.Educations ??= [];
        dto.Experiences ??= [];
        dto.Awards ??= [];
        dto.Locations ??= [];
        dto.Services = (dto.Services ?? [])
            .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToList();
        dto.Specializations = (dto.Specializations ?? [])
            .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToList();
    }

    private static string GetUserMessage(Exception exception) => exception switch
    {
        UnauthorizedAccessException when exception.Message == "401" => "Oturumunuz sona erdi. Yeniden giriş yapın.",
        UnauthorizedAccessException when exception.Message == "403" => "Bu işlem için yönetici yetkisi gerekiyor.",
        HttpRequestException => "Doktor servisine ulaşılamıyor.",
        _ => "Doktor işlemi sırasında beklenmeyen bir hata oluştu."
    };
}
