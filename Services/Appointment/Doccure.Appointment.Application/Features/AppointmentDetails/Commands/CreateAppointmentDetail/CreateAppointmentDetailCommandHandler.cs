using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Domain.Entities;
using MediatR;

namespace Doccure.Appointment.Application.Features.AppointmentDetails.Commands.CreateAppointmentDetail;

public sealed class CreateAppointmentDetailCommandHandler(IAppointmentRepository appointmentRepository,IAppointmentDetailRepository appointmentDetailRepository,IUnitOfWork unitOfWork): IRequestHandler<CreateAppointmentDetailCommand, int>
{
    public async Task<int> Handle(CreateAppointmentDetailCommand request,CancellationToken cancellationToken)
    {
        _ = await appointmentRepository.GetByIdAsync(request.AppointmentId, cancellationToken)?? throw new KeyNotFoundException($"Appointment '{request.AppointmentId}' was not found.");
        var existingDetail = await appointmentDetailRepository.GetByAppointmentIdAsync(request.AppointmentId,cancellationToken);

        if (existingDetail is not null)
        {
            throw new InvalidOperationException("An appointment detail already exists for this appointment.");
        }

        var detail = new AppointmentDetail
        {
            AppointmentId = request.AppointmentId,
            Complaint = request.Complaint,
            Notes = request.Notes,
            Diagnosis = request.Diagnosis,
            Prescription = request.Prescription,
            IsFirstVisit = request.IsFirstVisit,
            CompletedDate = null
        };
        await appointmentDetailRepository.AddAsync(detail, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return detail.AppointmentDetailId;
    }
}
