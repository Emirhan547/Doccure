using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment;
using Doccure.Contracts.Appointments;
using NSubstitute;

namespace Doccure.Appointment.UnitTests.Features.Appointments.Commands.UpdateAppointment;

public sealed class UpdateAppointmentCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenAppointmentExists_ShouldUpdateAndWriteOutboxEventInTransaction()
    {
        var repository = Substitute.For<IAppointmentRepository>();
        var outbox = Substitute.For<IOutboxWriter>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var appointment = new Domain.Entities.Appointment
        {
            AppointmentId = 42,
            DoctorId = "doctor-1",
            PatientId = "patient-1",
            BranchId = "branch-1",
            AppointmentDate = DateTime.UtcNow.AddDays(1),
            Status = "Pending",
            Price = 100m
        };

        repository.GetByIdAsync(42, Arg.Any<CancellationToken>()).Returns(appointment);
        repository.UpdateAsync(appointment, Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        outbox.AddAsync(Arg.Any<AppointmentUpdatedIntegrationEvent>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1);
        unitOfWork.ExecuteInTransactionAsync(
                Arg.Any<Func<CancellationToken, Task<bool>>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Func<CancellationToken, Task<bool>>>()(call.Arg<CancellationToken>()));

        var newDate = DateTime.UtcNow.AddDays(5);
        var handler = new UpdateAppointmentCommandHandler(repository, outbox, unitOfWork);

        await handler.Handle(new UpdateAppointmentCommand(42, newDate, "Approved"), CancellationToken.None);

        Assert.Equal(newDate, appointment.AppointmentDate);
        Assert.Equal("Approved", appointment.Status);
        await repository.Received(1).UpdateAsync(appointment, Arg.Any<CancellationToken>());
        await outbox.Received(1).AddAsync(
            Arg.Is<AppointmentUpdatedIntegrationEvent>(message =>
                message.AppointmentId == 42 &&
                message.DoctorId == "doctor-1" &&
                message.PatientId == "patient-1" &&
                message.Status == "Approved" &&
                message.EventId != Guid.Empty),
            Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenStatusIsCancelled_ShouldWriteCancellationEvent()
    {
        var repository = Substitute.For<IAppointmentRepository>();
        var outbox = Substitute.For<IOutboxWriter>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        var appointment = new Domain.Entities.Appointment
        {
            AppointmentId = 42,
            DoctorId = "doctor-1",
            PatientId = "patient-1",
            AppointmentDate = DateTime.UtcNow.AddDays(1),
            Status = "Pending",
            Price = 100m
        };

        repository.GetByIdAsync(42, Arg.Any<CancellationToken>()).Returns(appointment);
        repository.UpdateAsync(appointment, Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        outbox.AddAsync(Arg.Any<AppointmentCancelledIntegrationEvent>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1);
        unitOfWork.ExecuteInTransactionAsync(
                Arg.Any<Func<CancellationToken, Task<bool>>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Func<CancellationToken, Task<bool>>>()(call.Arg<CancellationToken>()));

        var handler = new UpdateAppointmentCommandHandler(repository, outbox, unitOfWork);
        await handler.Handle(
            new UpdateAppointmentCommand(42, appointment.AppointmentDate, "Cancelled"),
            CancellationToken.None);

        await outbox.Received(1).AddAsync(
            Arg.Is<AppointmentCancelledIntegrationEvent>(message =>
                message.AppointmentId == 42 && message.CancelledAtUtc != default),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenAppointmentDoesNotExist_ShouldNotWriteOutbox()
    {
        var repository = Substitute.For<IAppointmentRepository>();
        var outbox = Substitute.For<IOutboxWriter>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        repository.GetByIdAsync(404, Arg.Any<CancellationToken>()).Returns((Domain.Entities.Appointment?)null);
        unitOfWork.ExecuteInTransactionAsync(
                Arg.Any<Func<CancellationToken, Task<bool>>>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Func<CancellationToken, Task<bool>>>()(call.Arg<CancellationToken>()));

        var handler = new UpdateAppointmentCommandHandler(repository, outbox, unitOfWork);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(
            new UpdateAppointmentCommand(404, DateTime.UtcNow.AddDays(1), "Approved"),
            CancellationToken.None));

        await outbox.DidNotReceive().AddAsync(
            Arg.Any<AppointmentUpdatedIntegrationEvent>(), Arg.Any<CancellationToken>());
    }
}
