using Doccure.BranchService.Dtos;
using Doccure.BranchService.Services;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.BranchService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BranchesController(IBranchService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await service.GetAllAsync();
        return Ok(result);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await service.GetByIdAsync(id);
        return Ok(result);
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateBranchDto dto)
    {
        await service.CreateAsync(dto);
        return Created();
    }
    [HttpPut]
    public async Task<IActionResult> Update(UpdateBranchDto dto)
    {
        await service.UpdateAsync(dto);
        return Ok();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await service.DeleteAsync(id);
        return Ok();
    }
}
