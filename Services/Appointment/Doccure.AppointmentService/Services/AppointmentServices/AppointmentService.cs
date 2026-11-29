using AutoMapper;
using Doccure.AppointmentService.Context;
using Doccure.AppointmentService.Dtos.AppointmentDtos;
using Doccure.AppointmentService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.AppointmentService.Services.AppointmentServices
{
    public class AppointmentService(AppointmentContext context, IMapper mapper) : IAppointmentService
    {
        public async Task CreateAsync(CreateAppointmentDto dto)
        {
            var value = mapper.Map<Appointment>(dto);
            value.Status = "Pending";
            await context.Appointments.AddAsync(value);
            await context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var value = await context.Appointments.FindAsync(id);
            context.Appointments.Remove(value);
            await context.SaveChangesAsync();
        }
        public async Task<List<ResultAppointmentDto>> GetAllAsync()
        {
            var values = await context.Appointments.ToListAsync();
            return mapper.Map<List<ResultAppointmentDto>>(values);
        }
        public async Task<GetAppointmentByIdDto> GetByIdAsync(int id)
        {
            var value = await context.Appointments.FindAsync(id);
            return mapper.Map<GetAppointmentByIdDto>(value);
        }
        public async Task UpdateAsync(UpdateAppointmentDto dto)
        {
            var value = await context.Appointments.FindAsync(dto.AppointmentId);
            context.Appointments.Update(value);
            await context.SaveChangesAsync();
        }
        public async Task<LastAppointmentDto> GetLastAppointmentByPatientIdAsync(string patientId)
        {
            var value = await context.Appointments
         .Include(x => x.AppointmentDetail)
         .Where(x => x.PatientId == patientId)
         .OrderByDescending(x => x.AppointmentDate)
         .FirstOrDefaultAsync();

            if (value == null)
                return null;

            return new LastAppointmentDto
            {
                AppointmentId = value.AppointmentId,
                DoctorId = value.DoctorId,
                BranchId = value.BranchId,
                AppointmentDate = value.AppointmentDate,
                Diagnosis = value.AppointmentDetail?.Diagnosis,
                Status = value.Status
            };
        }
    }
}