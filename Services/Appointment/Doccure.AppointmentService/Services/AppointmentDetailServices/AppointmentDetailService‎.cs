using Doccure.AppointmentService.Context;
using Doccure.AppointmentService.Dtos.AppointmentDetailDtos;
using Doccure.AppointmentService.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Doccure.AppointmentService.Services.AppointmentDetailServices;

public class AppointmentDetailService(AppointmentContext _context) : IAppointmentDetailService
{

    public async Task CreateAsync(CreateAppointmentDetailDto dto)
    {
        var value =dto.Adapt<AppointmentDetail>();
        value.CompletedDate = DateTime.Now;
        await _context.AppointmentDetails.AddAsync(value);
        var appointment = await _context.Appointments.FirstOrDefaultAsync(x => x.AppointmentId == dto.AppointmentId);
        await _context.SaveChangesAsync();
    }
    public async Task<ResultAppointmentDetailDto> GetByAppointmentIdAsync(int appointmentId)
    {
        var value = await _context.AppointmentDetails.FirstOrDefaultAsync(x => x.AppointmentId == appointmentId);
        return value.Adapt<ResultAppointmentDetailDto>();
    }
    public async Task UpdateAsync(UpdateAppointmentDetailDto dto)
    {
        var value = await _context.AppointmentDetails
           .FirstOrDefaultAsync(x => x.AppointmentDetailId == dto.AppointmentDetailId);

        if (value == null)
            return;

        value.Complaint = dto.Complaint;
        value.Notes = dto.Notes;
        value.Diagnosis = dto.Diagnosis;
        value.Prescription = dto.Prescription;

        _context.AppointmentDetails.Update(value);
        await _context.SaveChangesAsync();
    }
}
