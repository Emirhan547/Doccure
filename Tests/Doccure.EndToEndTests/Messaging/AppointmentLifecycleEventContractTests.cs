using System.Text.Json;
using Doccure.Contracts.Appointments;
using Doccure.Contracts.Orders;

namespace Doccure.EndToEndTests.Messaging;

public sealed class AppointmentLifecycleEventContractTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public void AppointmentUpdatedEvent_ShouldRoundTripThroughJson()
    {
        var expected = new AppointmentUpdatedIntegrationEvent(
            Guid.NewGuid(), DateTime.UtcNow, 12, "doctor-1", "patient-1",
            DateTime.UtcNow.AddDays(1), "Approved", 250m, "branch-1");

        var payload = JsonSerializer.Serialize(expected, JsonOptions);
        var actual = JsonSerializer.Deserialize<AppointmentUpdatedIntegrationEvent>(payload, JsonOptions);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void AppointmentCancelledEvent_ShouldRoundTripThroughJson()
    {
        var now = DateTime.UtcNow;
        var expected = new AppointmentCancelledIntegrationEvent(
            Guid.NewGuid(), now, 12, "doctor-1", "patient-1", now.AddDays(1),
            250m, now, "Patient requested cancellation.", "branch-1");

        var payload = JsonSerializer.Serialize(expected, JsonOptions);
        var actual = JsonSerializer.Deserialize<AppointmentCancelledIntegrationEvent>(payload, JsonOptions);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void OrderPlacedEvent_ShouldRoundTripThroughJson()
    {
        var expected = new OrderPlacedIntegrationEvent(
            Guid.NewGuid(), DateTime.UtcNow, 501, 42, DateTime.UtcNow, 875.50m, 0L);

        var payload = JsonSerializer.Serialize(expected, JsonOptions);
        var actual = JsonSerializer.Deserialize<OrderPlacedIntegrationEvent>(payload, JsonOptions);

        Assert.Equal(expected, actual);
    }
}
