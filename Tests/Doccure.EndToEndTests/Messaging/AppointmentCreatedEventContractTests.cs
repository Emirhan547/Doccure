using System.Text.Json;
using Doccure.Contracts.Appointments;

namespace Doccure.EndToEndTests.Messaging;

public sealed class AppointmentCreatedEventContractTests
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    [Fact]
    public void AppointmentCreatedEvent_ShouldRoundTripThroughJson()
    {
        // Arrange
        var original = new AppointmentCreatedIntegrationEvent(
            EventId: Guid.NewGuid(),
            OccurredOnUtc: DateTime.UtcNow,
            AppointmentId: 123,
            DoctorId: "doctor-42",
            PatientId: "patient-18",
            AppointmentDate: DateTime.UtcNow.AddDays(2),
            Price: 275m,
            BranchId: "branch-7");

        // Act
        var json = JsonSerializer.Serialize(original, JsonOptions);
        var deserialized = JsonSerializer.Deserialize<AppointmentCreatedIntegrationEvent>(
            json,
            JsonOptions);

        // Assert
        Assert.NotNull(deserialized);
        Assert.Equal(original, deserialized);
    }

    [Fact]
    public void AppointmentCreatedEvent_ShouldReadPayloadWithoutOptionalBranchId()
    {
        // Arrange - represents a payload created before BranchId was added.
        var payload = $$"""
        {
          "eventId": "{{Guid.NewGuid()}}",
          "occurredOnUtc": "2026-12-15T10:00:00Z",
          "appointmentId": 123,
          "doctorId": "doctor-42",
          "patientId": "patient-18",
          "appointmentDate": "2026-12-17T10:00:00Z",
          "price": 275.00
        }
        """;

        // Act
        var deserialized = JsonSerializer.Deserialize<AppointmentCreatedIntegrationEvent>(
            payload,
            JsonOptions);

        // Assert
        Assert.NotNull(deserialized);
        Assert.Null(deserialized.BranchId);
        Assert.Equal(123, deserialized.AppointmentId);
    }
}
