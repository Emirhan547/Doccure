using Microsoft.AspNetCore.Authorization;
using Doccure.SearchService.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doccure.SearchService.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorDatasController(SearchDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await _context.Doctors.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
            return Ok(doctors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctor(int id)
        {
            var doctor = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (doctor == null)
            {
                return NotFound("Doktor bulunamadı.");
            }
            return Ok(doctor);
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetDoctorCount()
        {
            var count = await _context.Doctors.CountAsync();
            return Ok(new
            {
                DoctorCount = count
            });
        }
    }
}
