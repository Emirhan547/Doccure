using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment;
using Doccure.Appointment.Domain.Entities;
using NSubstitute;

namespace Doccure.Appointment.UnitTests.Features.Appointments.Commands.UpdateAppointment;

public sealed class UpdateAppointmentCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenAppointmentExists_ShouldUpdateAppointmentAndSaveChanges()
    {
        // Arrange
        var appointmentRepository = Substitute.For<IAppointmentRepository>();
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

        appointmentRepository
            .GetByIdAsync(42, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Domain.Entities.Appointment?>(appointment));
        appointmentRepository
            .UpdateAsync(appointment, Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        unitOfWork
            .SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(1));

        var newAppointmentDate = DateTime.UtcNow.AddDays(5);
        var handler = new UpdateAppointmentCommandHandler(appointmentRepository, unitOfWork);

        // Act
        await handler.Handle(
            new UpdateAppointmentCommand(42, newAppointmentDate, "Approved"),
            CancellationToken.None);

        // Assert
        Assert.Equal(newAppointmentDate, appointment.AppointmentDate);
        Assert.Equal("Approved", appointment.Status);
        await appointmentRepository.Received(1).UpdateAsync(
            appointment,
            Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenAppointmentDoesNotExist_ShouldThrowAndNotSaveChanges()
    {
        // Arrange
        var appointmentRepository = Substitute.For<IAppointmentRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();

        appointmentRepository
            .GetByIdAsync(404, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Domain.Entities.Appointment?>(null));

        var handler = new UpdateAppointmentCommandHandler(appointmentRepository, unitOfWork);

        // Act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(
                new UpdateAppointmentCommand(404, DateTime.UtcNow.AddDays(1), "Approved"),
                CancellationToken.None));

        // Assert
        Assert.Contains("404", exception.Message);
        await appointmentRepository.DidNotReceive().UpdateAsync(
            Arg.Any<Domain.Entities.Appointment>(),
            Arg.Any<CancellationToken>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
