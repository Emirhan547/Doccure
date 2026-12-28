using System.Text.Json;
using Doccure.Contracts.Orders;
using Doccure.OrderService.Context;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Doccure.OrderService.Services;

public sealed class OrderOutboxDispatcherBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<OrderOutboxDispatcherBackgroundService> logger) : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(2);
    private const int BatchSize = 20;
    private const int MaxRetryCount = 10;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while dispatching order outbox messages.");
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

    private async Task DispatchBatchAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<OrderContext>();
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
            await DispatchOneAsync(context, publishEndpoint, messageId, cancellationToken);
        }
    }

    private async Task DispatchOneAsync(
        OrderContext context,
        IPublishEndpoint publishEndpoint,
        Guid messageId,
        CancellationToken cancellationToken)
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
                .SetProperty(message => message.LockedUntilUtc, now.Add(LockDuration)),
                cancellationToken);

        if (claimedRows == 0)
        {
            return;
        }

        var message = await context.OutboxMessages
            .SingleAsync(item => item.Id == messageId && item.LockToken == lockToken, cancellationToken);

        try
        {
            if (message.EventType != typeof(OrderPlacedIntegrationEvent).FullName)
            {
                throw new NotSupportedException($"Order outbox event type '{message.EventType}' is not registered.");
            }

            var integrationEvent = JsonSerializer.Deserialize<OrderPlacedIntegrationEvent>(message.Payload, JsonOptions)
                ?? throw new InvalidOperationException($"Outbox message '{message.Id}' contains an invalid OrderPlaced payload.");

            await publishEndpoint.Publish(integrationEvent, cancellationToken);

            message.ProcessedOnUtc = DateTime.UtcNow;
            message.LockToken = null;
            message.LockedUntilUtc = null;
            message.LastError = null;
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            message.RetryCount++;
            message.LastError = exception.Message.Length <= 4000
                ? exception.Message
                : exception.Message[..4000];
            message.LockToken = null;
            message.LockedUntilUtc = null;

            if (message.RetryCount >= MaxRetryCount)
            {
                message.DeadLetteredOnUtc = DateTime.UtcNow;
                logger.LogCritical(
                    exception,
                    "Order outbox message {OutboxMessageId} was dead-lettered after {RetryCount} attempts.",
                    message.Id,
                    message.RetryCount);
            }
            else
            {
                var delaySeconds = Math.Min(Math.Pow(2, message.RetryCount), 300);
                message.NextAttemptOnUtc = DateTime.UtcNow.AddSeconds(delaySeconds);
                logger.LogError(
                    exception,
                    "Order outbox message {OutboxMessageId} failed. Retry {RetryCount} scheduled in {DelaySeconds} seconds.",
                    message.Id,
                    message.RetryCount,
                    delaySeconds);
            }

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
