using Microsoft.AspNetCore.Authorization;
using Doccure.WebUI.Dtos.BranchDtos;
using Doccure.WebUI.Services.BranchServices;
using Doccure.WebUI.Services.DoctorServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class BranchController(IBranchService branchService,IDoctorService doctorService,ILogger<BranchController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> BranchList()
    {
        try
        {
            var values = await branchService.GetAllBranchesAsync();
            try
            {
                var doctors = await doctorService.GetAllDoctorsAsync();
                var doctorCounts = doctors.Where(doctor => !string.IsNullOrWhiteSpace(doctor.BranchId))
                    .GroupBy(doctor => doctor.BranchId, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(group => group.Key, group => group.Count(), StringComparer.OrdinalIgnoreCase);

                values = values
                    .Select(branch => branch with
                    {
                        DoctorCount = doctorCounts.GetValueOrDefault(branch.BranchId)
                    })
                    .ToList();
            }
            catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
            {
                logger.LogWarning(exception, "Branş listesi için güncel doktor sayıları alınamadı.");
            }

            return View(values);
        }
        catch (Exception exception)
        {
            ViewBag.ApiError = GetUserMessage(exception);
            return View(new List<ResultBranchDto>());
        }
    }

    [HttpGet]
    public IActionResult CreateBranch() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBranch(CreateBranchDto createBranchDto)
    {
        if (!ModelState.IsValid)
        {
            return View(createBranchDto);
        }

        try
        {
            createBranchDto = createBranchDto with
            {
                Description = createBranchDto.Description?.Trim() ?? string.Empty,
                ImageUrl = createBranchDto.ImageUrl?.Trim() ?? string.Empty,
                ThemeColor = string.IsNullOrWhiteSpace(createBranchDto.ThemeColor)
                    ? "#3B82F6"
                    : createBranchDto.ThemeColor.Trim(),
                DoctorCount = 0
            };
            await branchService.CreateBranchAsync(createBranchDto);
            TempData["SuccessMessage"] = "Branş başarıyla oluşturuldu.";
            return RedirectToAction(nameof(BranchList));
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, GetUserMessage(exception));
            return View(createBranchDto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBranch(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest(new { message = "Branş kimliği zorunludur." });
        }

        try
        {
            var doctors = await doctorService.GetAllDoctorsAsync();
            var attachedDoctorCount = doctors.Count(doctor => string.Equals(doctor.BranchId,id,StringComparison.OrdinalIgnoreCase));
            if (attachedDoctorCount > 0)
            {
                return Conflict(new
                {
                    message = $"Bu şubeye bağlı {attachedDoctorCount} doktor var. Önce doktorları başka bir şubeye taşıyın."
                });
            }

            await branchService.DeleteBranchAsync(id);
            return NoContent();
        }
        catch (UnauthorizedAccessException exception) when (exception.Message == "401")
        {
            return Unauthorized(new { message = "Oturumunuz sona ermiş. Yeniden giriş yapın." });
        }
        catch (UnauthorizedAccessException exception) when (exception.Message == "403")
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Bu işlem için yönetici yetkisi gerekiyor." });
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Branş silme isteği başarısız oldu: {BranchId}", id);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Branş servisine şu anda ulaşılamıyor." });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Branş silinirken beklenmeyen hata oluştu: {BranchId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Branş silinirken beklenmeyen bir hata oluştu." });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetDoctors(string branchId)
    {
        if (string.IsNullOrWhiteSpace(branchId))
        {
            return BadRequest(new { message = "Branch id is required." });
        }

        try
        {
            var doctors = await doctorService.GetAllDoctorsAsync();
            var result = doctors.Where(doctor => string.Equals(doctor.BranchId,branchId,StringComparison.OrdinalIgnoreCase))
                .Select(doctor => new
                {
                    fullName = $"Dr. {doctor.Name} {doctor.Surname}".Trim(),
                    experienceYear = doctor.ExperienceYear,
                    pricePerHour = doctor.PricePerHour
                }).ToList();

            return Json(result);
        }
        catch (Exception exception) when (exception is HttpRequestException or UnauthorizedAccessException)
        {
            logger.LogWarning(exception, "Branşa bağlı doktorlar alınamadı: {BranchId}", branchId);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Doktor listesi şu anda alınamıyor." });
        }
    }

    [HttpGet]
    public async Task<IActionResult> UpdateBranch(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        try
        {
            var value = await branchService.GetBranchByIdAsync(id);
            var dto = new UpdateBranchDto(value.BranchId,value.BranchName,value.Description,value.ImageUrl,value.Status,value.BranchCode,
                value.DoctorCount,
                value.MonthlyAppointmentCount,
                value.BedCount,
                value.Rating,
                value.OccupancyRate,
                value.ThemeColor);
            return View(dto);
        }
        catch (Exception exception)
        {
            TempData["ErrorMessage"] = GetUserMessage(exception);
            return RedirectToAction(nameof(BranchList));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateBranch(UpdateBranchDto updateBranchDto)
    {
        if (!ModelState.IsValid)
        {
            return View(updateBranchDto);
        }
        try
        {
            var currentDoctors = await doctorService.GetAllDoctorsAsync();
            var actualDoctorCount = currentDoctors.Count(doctor => string.Equals(doctor.BranchId,updateBranchDto.BranchId,StringComparison.OrdinalIgnoreCase));

            updateBranchDto = updateBranchDto with
            {
                Description = updateBranchDto.Description?.Trim() ?? string.Empty,
                ImageUrl = updateBranchDto.ImageUrl?.Trim() ?? string.Empty,
                ThemeColor = string.IsNullOrWhiteSpace(updateBranchDto.ThemeColor)? "#3B82F6": updateBranchDto.ThemeColor.Trim(),
                DoctorCount = actualDoctorCount
            };
            await branchService.UpdateBranchAsync(updateBranchDto);
            TempData["SuccessMessage"] = "Branş bilgileri güncellendi.";
            return RedirectToAction(nameof(BranchList));
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, GetUserMessage(exception));
            return View(updateBranchDto);
        }
    }

    private static string GetUserMessage(Exception exception) => exception switch
    {
        UnauthorizedAccessException when exception.Message == "401" => "Oturumunuz sona erdi. Yeniden giriş yapın.",
        UnauthorizedAccessException when exception.Message == "403" => "Bu işlem için yönetici yetkisi gerekiyor.",
        HttpRequestException => "Branş servisine şu anda ulaşılamıyor. Lütfen daha sonra tekrar deneyin.",
        _ => "Branş işlemi sırasında beklenmeyen bir hata oluştu."
    };

}
