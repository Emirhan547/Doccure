using Doccure.Appointment.Application.Abstractions.Doctors;
using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Contracts.Appointments;
using MediatR;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment;

public sealed class CreateAppointmentCommandHandler(IAppointmentRepository appointmentRepository,IAppointmentDoctorDirectory doctorDirectory,IOutboxWriter outboxWriter,IUnitOfWork unitOfWork): IRequestHandler<CreateAppointmentCommand, int>
{
    public async Task<int> Handle(CreateAppointmentCommand request,CancellationToken cancellationToken)
    {
        var doctorDetails = await doctorDirectory.GetDoctorAppointmentDetailsAsync(request.DoctorId,cancellationToken)
            ?? throw new KeyNotFoundException($"Doctor '{request.DoctorId}' or its appointment details were not found.");

        var appointment = new Domain.Entities.Appointment
        {
            DoctorId = doctorDetails.DoctorId,
            PatientId = request.PatientId,
            BranchId = doctorDetails.BranchId,
            AppointmentDate = request.AppointmentDate,
            Price = doctorDetails.PricePerHour,
            Status = "Pending"
        };

        return await unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
        {
            await appointmentRepository.AddAsync(appointment, transactionToken);
            await unitOfWork.SaveChangesAsync(transactionToken);

            var integrationEvent = new AppointmentCreatedIntegrationEvent(EventId: Guid.NewGuid(),OccurredOnUtc: DateTime.UtcNow,AppointmentId: appointment.AppointmentId,
                DoctorId: appointment.DoctorId,
                PatientId: appointment.PatientId,
                AppointmentDate: appointment.AppointmentDate,
                Price: appointment.Price,
                BranchId: appointment.BranchId);
            await outboxWriter.AddAsync(integrationEvent, transactionToken);
            await unitOfWork.SaveChangesAsync(transactionToken);
            return appointment.AppointmentId;
        }, cancellationToken);
    }
}
