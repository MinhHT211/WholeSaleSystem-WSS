using MassTransit;
using Microsoft.Extensions.Logging;

namespace MassTransitPublisher.Publishers
{
    public static class RabbitMQPublisher
    {
        public static async Task<bool> SendMessage<T>(
            T message,
            ILogger logger,
            IBus? bus = null,
            string? queueEndpoint = null)
            where T : class
        {
            try
            {
                if (bus != null)
                {
                    if (!string.IsNullOrWhiteSpace(queueEndpoint))
                    {
                        // Send to specific queue endpoint
                        var endpoint = await bus.GetSendEndpoint(new Uri($"queue:{queueEndpoint}"));
                        await endpoint.Send(message);
                        logger.LogInformation("Published message to queue: {QueueEndpoint}", queueEndpoint);

                        return true;
                    }

                    logger.LogWarning("Queue endpoint is not specified. Message was not sent.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while publishing message: {Message}", ex.Message);
            }
            return false;
        }

        public static async Task<bool> SendMessages<T>(
            List<T> messages,
            ILogger logger,
            IBus? bus = null,
            string? queueEndpoint = null)
            where T : class
        {
            try
            {
                if (bus != null && messages?.Count > 0)
                {
                    if (!string.IsNullOrWhiteSpace(queueEndpoint))
                    {
                        var endpoint = await bus.GetSendEndpoint(new Uri($"queue:{queueEndpoint}"));
                        foreach (var message in messages)
                        {
                            await endpoint.Send(message);
                        }
                        logger.LogInformation(
                            "Published {Count} messages to queue: {QueueEndpoint}",
                            messages.Count,
                            queueEndpoint);
                        return true;
                    }
                    logger.LogWarning("Queue endpoint is not specified. Messages were not sent.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while publishing messages: {Message}", ex.Message);
            }
            return false;
        }
    }
}
