using Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment;

namespace Doccure.Appointment.UnitTests.Features.Appointments.Commands.CreateAppointment;

public sealed class CreateAppointmentCommandValidatorTests
{
    private readonly CreateAppointmentCommandValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_WhenCommandIsValid_ShouldPass()
    {
        // Arrange
        var command = new CreateAppointmentCommand(
            DoctorId: "doctor-42",
            PatientId: "patient-18",
            AppointmentDate: DateTime.UtcNow.AddDays(2),
            Price: 250m);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ValidateAsync_WhenRequiredFieldsAreMissingOrPriceIsNegative_ShouldFail()
    {
        // Arrange
        var command = new CreateAppointmentCommand(
            DoctorId: string.Empty,
            PatientId: string.Empty,
            AppointmentDate: default,
            Price: -1m);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.False(result.IsValid);

        var invalidProperties = result.Errors
            .Select(error => error.PropertyName)
            .Distinct()
            .ToArray();

        Assert.Contains(nameof(CreateAppointmentCommand.DoctorId), invalidProperties);
        Assert.Contains(nameof(CreateAppointmentCommand.PatientId), invalidProperties);
        Assert.Contains(nameof(CreateAppointmentCommand.AppointmentDate), invalidProperties);
        Assert.Contains(nameof(CreateAppointmentCommand.Price), invalidProperties);
    }
}
