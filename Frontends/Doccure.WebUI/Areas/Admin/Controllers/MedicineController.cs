using Microsoft.AspNetCore.Authorization;
using Doccure.WebUI.Dtos.PharmacyDtos;
using Doccure.WebUI.Services.MedicineServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class MedicineController(IMedicineService medicineService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> MedicineList()
    {
        try
        {
            var values = await medicineService.GetAllMedicinesAsync();
            return View(values);
        }
        catch (Exception ex)
        {
            ViewBag.ApiError = GetUserMessage(ex);
            return View(new List<ResultMedicineDto>());
        }
    }

    [HttpGet]
    public IActionResult CreateMedicine() => View(new CreateMedicineDto
    {
        ExpirationDate = DateTime.Today.AddYears(1),
        Status = true
    });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMedicine(CreateMedicineDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await medicineService.CreateMedicineAsync(dto);
            TempData["SuccessMessage"] = "İlaç başarıyla eklendi.";
            return RedirectToAction(nameof(MedicineList));
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            if (IsForbidden(ex))
            {
                TempData["ErrorMessage"] = "Bu işlem için yönetici yetkisi gerekiyor.";
                return RedirectToAction(nameof(MedicineList));
            }
            ModelState.AddModelError(string.Empty, GetUserMessage(ex));
            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> UpdateMedicine(int id)
    {
        try
        {
            var value = await medicineService.GetMedicineByIdAsync(id);
            var dto = new UpdateMedicineDto
            {
                MedicineId = value.MedicineId,
                MedicineName = value.MedicineName,
                Barcode = value.Barcode,
                Stock = value.Stock,
                CriticalStockLevel = value.CriticalStockLevel,
                UnitPrice = value.UnitPrice,
                ExpirationDate = value.ExpirationDate,
                Status = value.Status
            };
            return View(dto);
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            TempData["ErrorMessage"] = IsForbidden(ex)
                ? "Bu işlem için yönetici yetkisi gerekiyor."
                : GetUserMessage(ex);
            return RedirectToAction(nameof(MedicineList));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMedicine(UpdateMedicineDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await medicineService.UpdateMedicineAsync(dto);
            TempData["SuccessMessage"] = "İlaç bilgileri güncellendi.";
            return RedirectToAction(nameof(MedicineList));
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            if (IsForbidden(ex))
            {
                TempData["ErrorMessage"] = "Bu işlem için yönetici yetkisi gerekiyor.";
                return RedirectToAction(nameof(MedicineList));
            }
            ModelState.AddModelError(string.Empty, GetUserMessage(ex));
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMedicine(int id)
    {
        try
        {
            await medicineService.DeleteMedicineAsync(id);
            TempData["SuccessMessage"] = "İlaç kaydı silindi.";
        }
        catch (Exception ex)
        {
            if (IsUnauthorized(ex)) return RedirectToAction("SignIn", "Login", new { area = "" });
            TempData["ErrorMessage"] = IsForbidden(ex)
                ? "Bu işlem için yönetici yetkisi gerekiyor."
                : GetUserMessage(ex);
        }

        return RedirectToAction(nameof(MedicineList));
    }

    private static bool IsUnauthorized(Exception ex) =>
        ex is UnauthorizedAccessException && ex.Message == "401";

    private static bool IsForbidden(Exception ex) =>
        ex is UnauthorizedAccessException && ex.Message == "403";

    private static string GetUserMessage(Exception ex) => ex switch
    {
        UnauthorizedAccessException when ex.Message == "403" => "Bu işlem için yönetici yetkisi gerekiyor.",
        UnauthorizedAccessException when ex.Message == "401" => "Oturumunuz sona ermiş. Lütfen yeniden giriş yapın.",
        HttpRequestException => "İlaç servisine şu anda ulaşılamıyor. Lütfen daha sonra tekrar deneyin.",
        _ => "İşlem sırasında beklenmeyen bir hata oluştu."
    };
}
