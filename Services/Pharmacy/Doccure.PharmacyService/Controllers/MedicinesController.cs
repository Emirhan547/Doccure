using Microsoft.AspNetCore.Authorization;
using Doccure.PharmacyService.Dtos.MedicineDtos;
using Doccure.PharmacyService.Services.MedicineServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.PharmacyService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MedicinesController(IMedicineService _medicineService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAllMedicines()
    {
        var values = await _medicineService.GetAllMedicineAsync();
        return Ok(values);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMedicineById(int id)
    {
        var value = await _medicineService.GetByIdMedicineAsync(id);
        return Ok(value);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    public async Task<IActionResult> CreateMedicine(CreateMedicineDto createMedicineDto)
    {
        await _medicineService.CreateMedicineAsync(createMedicineDto);
        return Ok("Medicine added successfully");
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPut]
    public async Task<IActionResult> UpdateMedicine(UpdateMedicineDto updateMedicineDto)
    {
        await _medicineService.UpdateMedicineAsync(updateMedicineDto);
        return Ok("Medicine updated successfully");
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMedicine(int id)
    {
        await _medicineService.DeleteMedicineAsync(id);
        return Ok("Medicine deleted successfully");
    }
}
