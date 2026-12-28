using Doccure.PrescriptionService.Context;
using Doccure.PrescriptionService.Dtos.PrescriptionDtos;
using Doccure.PrescriptionService.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Doccure.PrescriptionService.Services.PrescriptionServices;

public class PrescriptionService(PrescriptionContext context) : IPrescriptionService
{
    public async Task CreateAsync(CreatePrescriptionDto dto)
    {
        var entity = new Prescription
        {
            AppointmentId = dto.AppointmentId,
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId,
            CreatedDate = DateTime.UtcNow,

            PrescriptionItems = dto.PrescriptionItems.Select(x => new PrescriptionItem
            {
                MedicineName = x.MedicineName,
                Usage = x.Usage,
                Duration = x.Duration
            }).ToList()
        };

        await context.Prescriptions.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task<ResultPrescriptionDto?> GetByAppointmentIdAsync(int appointmentId)
    {
        var value = await context.Prescriptions
            .AsNoTracking()
            .Include(x => x.PrescriptionItems)
            .FirstOrDefaultAsync(x => x.AppointmentId == appointmentId);
        return value?.Adapt<ResultPrescriptionDto>();
    }

    public async Task<ResultPrescriptionDto?> GetByIdAsync(int id)
    {
        var value = await context.Prescriptions
            .AsNoTracking()
            .Include(x => x.PrescriptionItems)
            .FirstOrDefaultAsync(x => x.PrescriptionId == id);
        return value?.Adapt<ResultPrescriptionDto>();
    }

    public async Task<List<ResultPrescriptionDto>> GetByPatientIdAsync(string patientId)
    {
        var values = await context.Prescriptions
            .AsNoTracking()
            .Include(x => x.PrescriptionItems)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();

        return values.Adapt<List<ResultPrescriptionDto>>();
    }

    public async Task<List<ResultPrescriptionDto>> GetByDoctorIdAsync(string doctorId)
    {
        if (string.IsNullOrWhiteSpace(doctorId))
            return [];

        var values = await context.Prescriptions
            .AsNoTracking()
            .Include(x => x.PrescriptionItems)
            .Where(x => x.DoctorId == doctorId)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();

        return values.Adapt<List<ResultPrescriptionDto>>();
    }
}
