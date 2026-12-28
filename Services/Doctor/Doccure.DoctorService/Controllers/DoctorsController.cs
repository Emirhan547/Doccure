using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Doccure.DoctorService.Dtos.DoctorDtos;
using Doccure.DoctorService.Services.DoctorServices;

using Microsoft.AspNetCore.Mvc;

namespace Doccure.DoctorService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController(IDoctorService _doctorService) : ControllerBase
    {

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllDoctors()
        {
            var values = await _doctorService.GetAllAsync();
            return Ok(values);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctorById(string id)
        {
            var value = await _doctorService.GetByIdAsync(id);
            if (value == null)
                return NotFound("Doctor not found");
            return Ok(value);
        }

        [AllowAnonymous]
        [HttpGet("{id}/summary")]
        public async Task<IActionResult> GetDoctorSummary(string id)
        {
            var value = await _doctorService.GetDoctorByIdAsync(id);
            if (value is null)
            {
                return NotFound("Doctor not found");
            }

            return Ok(value);
        }

        [AllowAnonymous]
        [HttpGet("{id}/branch")]
        public async Task<IActionResult> GetDoctorBranch(string id)
        {
            var appointmentDetails = await _doctorService.GetAppointmentDetailsAsync(id);
            if (appointmentDetails is null)
            {
                return NotFound(new { message = "Active doctor or branch assignment was not found." });
            }

            return Ok(appointmentDetails);
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("me/signalr-membership")]
        public async Task<IActionResult> GetMySignalRMembership()
        {
            var email = User.FindFirstValue(ClaimTypes.Email)?? User.FindFirstValue("email");

            if (string.IsNullOrWhiteSpace(email))
            {
                return Forbid();
            }
            var membership = await _doctorService.GetSignalRMembershipByEmailAsync(email);
            return membership is null ? NotFound() : Ok(membership);
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<IActionResult> CreateDoctor(CreateDoctorDto dto)
        {
            await _doctorService.CreateAsync(dto);
            return Ok("Doctor created successfully");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut]
        public async Task<IActionResult> UpdateDoctor(UpdateDoctorDto dto)
        {
            await _doctorService.UpdateAsync(dto);
            return Ok("Doctor updated successfully");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(string id)
        {
            await _doctorService.DeleteAsync(id);
            return Ok("Doctor deleted successfully");
        }
    }
}
