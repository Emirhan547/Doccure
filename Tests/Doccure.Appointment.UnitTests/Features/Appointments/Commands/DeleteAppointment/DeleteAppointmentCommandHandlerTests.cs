using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Features.Appointments.Commands.DeleteAppointment;
using Doccure.Appointment.Domain.Entities;
using Doccure.Contracts.Appointments;
using NSubstitute;

namespace Doccure.Appointment.UnitTests.Features.Appointments.Commands.DeleteAppointment;

public sealed class DeleteAppointmentCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCancelAppointmentAndWriteOutboxEvent()
    {
        var repository = Substitute.For<IAppointmentRepository>();
        var outbox = Substitute.For<IOutboxWriter>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var appointment = new Domain.Entities.Appointment
        {
            AppointmentId = 7,
            DoctorId = "doctor-1",
            PatientId = "patient-1",
            BranchId = "branch-1",
            AppointmentDate = DateTime.UtcNow.AddDays(2),
            Status = "Pending",
            Price = 150m
        };

        repository.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(appointment);
        repository.UpdateAsync(appointment, Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        outbox.AddAsync(Arg.Any<AppointmentCancelledIntegrationEvent>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1);
        unitOfWork.ExecuteInTransactionAsync(
                Arg.Any<Func<CancellationToken, Task<bool>>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Func<CancellationToken, Task<bool>>>()(call.Arg<CancellationToken>()));

        var handler = new DeleteAppointmentCommandHandler(repository, outbox, unitOfWork);
        await handler.Handle(new DeleteAppointmentCommand(7), CancellationToken.None);

        Assert.Equal("Cancelled", appointment.Status);
        await repository.Received(1).UpdateAsync(appointment, Arg.Any<CancellationToken>());
        await outbox.Received(1).AddAsync(
            Arg.Is<AppointmentCancelledIntegrationEvent>(message =>
                message.AppointmentId == 7 && message.EventId != Guid.Empty),
            Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
