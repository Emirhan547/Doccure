using Doccure.BranchService.Dtos;
using Doccure.BranchService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.BranchService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BranchesController(IBranchService _branchService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> BrachList()
    {
        var values = await _branchService.GetAllAsync();
        return Ok(values);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    public async Task<IActionResult> CreateBranch(CreateBranchDto createBranchDto)
    {
        await _branchService.CreateAsync(createBranchDto);
        return Ok("Ekleme başarılı");
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpDelete]
    public async Task<IActionResult> DeleteBranch(string id)
    {
        await _branchService.DeleteAsync(id);
        return Ok("Silme başarılı");
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPut]
    public async Task<IActionResult> UpdateBranch(UpdateBranchDto updateBranchDto)
    {
        await _branchService.UpdateAsync(updateBranchDto);
        return Ok("Güncelleme başarılı");
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBranch(string id)
    {
        var value = await _branchService.GetByIdAsync(id);
        return Ok(value);
    }
}
