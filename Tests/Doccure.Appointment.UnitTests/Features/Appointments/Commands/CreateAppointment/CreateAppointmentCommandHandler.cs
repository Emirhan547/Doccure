using Doccure.Appointment.Application.Abstractions.Doctors;
using Doccure.Appointment.Application.Abstractions.Messaging;
using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment;
using Doccure.Contracts.Appointments;
using NSubstitute;

namespace Doccure.Appointment.UnitTests.Features.Appointments.Commands.CreateAppointment;

public sealed class CreateAppointmentCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistAppointmentAndOutboxEventInsideUnitOfWork()
    {
        // Arrange
        var appointmentRepository = Substitute.For<IAppointmentRepository>();
        var doctorDirectory = Substitute.For<IAppointmentDoctorDirectory>();
        var outboxWriter = Substitute.For<IOutboxWriter>();
        var unitOfWork = Substitute.For<IUnitOfWork>();

        const int generatedAppointmentId = 501;
        const string doctorId = "doctor-42";
        const string patientId = "patient-18";
        const string branchId = "branch-7";
        var appointmentDate = DateTime.UtcNow.AddDays(3);

        doctorDirectory
            .GetDoctorAppointmentDetailsAsync(doctorId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<DoctorAppointmentDetails?>(
                new DoctorAppointmentDetails(doctorId, branchId, 325m)));

        appointmentRepository
            .AddAsync(Arg.Any<Domain.Entities.Appointment>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                callInfo.Arg<Domain.Entities.Appointment>().AppointmentId = generatedAppointmentId;
                return Task.CompletedTask;
            });

        outboxWriter
            .AddAsync(
                Arg.Any<AppointmentCreatedIntegrationEvent>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        unitOfWork
            .SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(1));

        // Execute the operation passed to the UnitOfWork substitute so the
        // handler's transaction callback is exercised as part of this unit test.
        unitOfWork
            .ExecuteInTransactionAsync(
                Arg.Any<Func<CancellationToken, Task<int>>>(),
                Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var operation = callInfo.Arg<Func<CancellationToken, Task<int>>>();
                var cancellationToken = callInfo.Arg<CancellationToken>();
                return operation(cancellationToken);
            });

        var handler = new CreateAppointmentCommandHandler(
            appointmentRepository,
            doctorDirectory,
            outboxWriter,
            unitOfWork);

        var command = new CreateAppointmentCommand(
            doctorId,
            patientId,
            appointmentDate);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(generatedAppointmentId, result);

        await appointmentRepository.Received(1).AddAsync(
            Arg.Is<Domain.Entities.Appointment>(appointment =>
                appointment.AppointmentId == generatedAppointmentId &&
                appointment.DoctorId == doctorId &&
                appointment.PatientId == patientId &&
                appointment.BranchId == branchId &&
                appointment.AppointmentDate == appointmentDate &&
                appointment.Status == "Pending" &&
                appointment.Price == 325m),
            Arg.Any<CancellationToken>());

        await outboxWriter.Received(1).AddAsync(
            Arg.Is<AppointmentCreatedIntegrationEvent>(integrationEvent =>
                integrationEvent.AppointmentId == generatedAppointmentId &&
                integrationEvent.DoctorId == doctorId &&
                integrationEvent.PatientId == patientId &&
                integrationEvent.BranchId == branchId &&
                integrationEvent.AppointmentDate == appointmentDate &&
                integrationEvent.Price == 325m &&
                integrationEvent.EventId != Guid.Empty),
            Arg.Any<CancellationToken>());

        await unitOfWork.Received(2).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
