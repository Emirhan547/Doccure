using Doccure.WebUI.Dtos.PharmacyDtos;
using Doccure.WebUI.Services.MedicineServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.Controllers
{
    public class MedicineController(IMedicineService _medicineService) : Controller
    {
        public async Task<IActionResult> MedicineList()
        {
            var values = await _medicineService.GetAllMedicinesAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateMedicine()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMedicine(CreateMedicineDto createMedicineDto)
        {
            await _medicineService.CreateMedicineAsync(createMedicineDto);
            return RedirectToAction("MedicineList");
        }
    }
}
