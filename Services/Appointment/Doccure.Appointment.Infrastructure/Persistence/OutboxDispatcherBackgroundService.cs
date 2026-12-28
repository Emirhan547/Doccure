using Doccure.Contracts.Appointments;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Doccure.Appointment.Infrastructure.Persistence;

public sealed class OutboxDispatcherBackgroundService(IServiceScopeFactory scopeFactory,ILogger<OutboxDispatcherBackgroundService> logger) : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(3);
    private const int BatchSize = 20;
    private const int MaxRetryCount = 10;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchPendingMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while dispatching outbox messages.");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
    private async Task DispatchPendingMessagesAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppointmentDbContext>();
        var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

        var now = DateTime.UtcNow;
        var messageIds = await context.OutboxMessages
            .AsNoTracking()
            .Where(message =>
                message.ProcessedOnUtc == null &&
                message.DeadLetteredOnUtc == null &&
                message.NextAttemptOnUtc <= now &&
                (message.LockedUntilUtc == null || message.LockedUntilUtc < now))
            .OrderBy(message => message.OccurredOnUtc)
            .Select(message => message.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var messageId in messageIds)
        {
            await DispatchMessageAsync(context, publishEndpoint, messageId, cancellationToken);
        }
    }
    private async Task DispatchMessageAsync(AppointmentDbContext context,IPublishEndpoint publishEndpoint,Guid messageId,CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var lockToken = Guid.NewGuid();
        var claimedRows = await context.OutboxMessages
            .Where(message =>
                message.Id == messageId &&
                message.ProcessedOnUtc == null &&
                message.DeadLetteredOnUtc == null &&
                message.NextAttemptOnUtc <= now &&
                (message.LockedUntilUtc == null || message.LockedUntilUtc < now))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(message => message.LockToken, lockToken)
                .SetProperty(message => message.LockedUntilUtc, now.AddMinutes(2)),
                cancellationToken);

        if (claimedRows == 0)
        {
            return;
        }

        var outboxMessage = await context.OutboxMessages
            .SingleAsync(message => message.Id == messageId && message.LockToken == lockToken, cancellationToken);

        try
        {
            await PublishKnownEventAsync(outboxMessage, publishEndpoint, cancellationToken);

            outboxMessage.ProcessedOnUtc = DateTime.UtcNow;
            outboxMessage.LockToken = null;
            outboxMessage.LockedUntilUtc = null;
            outboxMessage.LastError = null;
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            outboxMessage.RetryCount++;
            outboxMessage.LastError = exception.Message.Length <= 4000
                ? exception.Message
                : exception.Message[..4000];
            outboxMessage.LockToken = null;
            outboxMessage.LockedUntilUtc = null;

            if (outboxMessage.RetryCount >= MaxRetryCount)
            {
                outboxMessage.DeadLetteredOnUtc = DateTime.UtcNow;
                logger.LogCritical(
                    exception,
                    "Outbox message {OutboxMessageId} was dead-lettered after {RetryCount} attempts.",
                    outboxMessage.Id,
                    outboxMessage.RetryCount);
            }
            else
            {
                var delaySeconds = Math.Min(Math.Pow(2, outboxMessage.RetryCount), 300);
                outboxMessage.NextAttemptOnUtc = DateTime.UtcNow.AddSeconds(delaySeconds);
                logger.LogError(
                    exception,
                    "Outbox message {OutboxMessageId} could not be published. Retry {RetryCount} scheduled in {DelaySeconds} seconds.",
                    outboxMessage.Id,
                    outboxMessage.RetryCount,
                    delaySeconds);
            }

            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task PublishKnownEventAsync(OutboxMessage message,IPublishEndpoint publishEndpoint,CancellationToken cancellationToken)
    {
        if (message.EventType == typeof(AppointmentCreatedIntegrationEvent).FullName)
        {
            var integrationEvent = JsonSerializer.Deserialize<AppointmentCreatedIntegrationEvent>(
                message.Payload, JsonOptions)
                ?? throw new InvalidOperationException(
                    $"Outbox message '{message.Id}' contains an invalid AppointmentCreated payload.");

            await publishEndpoint.Publish(integrationEvent, cancellationToken);
            return;
        }
        if (message.EventType == typeof(AppointmentUpdatedIntegrationEvent).FullName)
        {
            var integrationEvent = JsonSerializer.Deserialize<AppointmentUpdatedIntegrationEvent>(
                message.Payload, JsonOptions)
                ?? throw new InvalidOperationException(
                    $"Outbox message '{message.Id}' contains an invalid AppointmentUpdated payload.");
            await publishEndpoint.Publish(integrationEvent, cancellationToken);
            return;
        }

        if (message.EventType == typeof(AppointmentCancelledIntegrationEvent).FullName)
        {
            var integrationEvent = JsonSerializer.Deserialize<AppointmentCancelledIntegrationEvent>(message.Payload, JsonOptions)
                ?? throw new InvalidOperationException( $"Outbox message '{message.Id}' contains an invalid AppointmentCancelled payload.");

            await publishEndpoint.Publish(integrationEvent, cancellationToken);
            return;
        }
        throw new NotSupportedException($"Outbox event type '{message.EventType}' is not registered in the dispatcher.");
    }
}
