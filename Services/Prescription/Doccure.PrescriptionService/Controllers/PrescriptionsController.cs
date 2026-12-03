using Doccure.PrescriptionService.Dtos.PrescriptionDtos;
using Doccure.PrescriptionService.Services.PrescriptionServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.PrescriptionService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionsController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePrescription(
            [FromBody] CreatePrescriptionDto createPrescriptionDto)
        {
            await _prescriptionService.CreateAsync(createPrescriptionDto);

            return Ok("Ekleme başarılı");
        }

        // Reçete ID'sine göre getirir.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var value = await _prescriptionService.GetByIdAsync(id);

            if (value == null)
                return NotFound("Reçete bulunamadı");

            return Ok(value);
        }

        // Randevu ID'sine göre reçete getirir.
        [HttpGet("ByAppointmentId/{appointmentId:int}")]
        public async Task<IActionResult> GetByAppointmentId(int appointmentId)
        {
            var value = await _prescriptionService.GetByAppointmentIdAsync(appointmentId);

            if (value == null)
                return NotFound("Reçete bulunamadı");

            return Ok(value);
        }

        // Hasta ID'sine göre reçeteleri getirir.
        [HttpGet("ByPatientId/{patientId}")]
        public async Task<IActionResult> GetByPatientId(string patientId)
        {
            var values = await _prescriptionService.GetByPatientIdAsync(patientId);

            return Ok(values);
        }
    }
}