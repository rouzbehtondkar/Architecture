using Microsoft.Extensions.Logging;
using ShopArchitecture.Application.Messaging;

namespace ShopArchitecture.Infrastructure.Messaging;

// وقتی RabbitMQ در تنظیمات غیرفعال است، این پیاده‌سازی جایگزین فرستنده واقعی می‌شود.
// به این ترتیب برنامه بدون نصب یا اجرای RabbitMQ هم قابل اجرا و آموزش است.
public sealed class DisabledEventPublisher(ILogger<DisabledEventPublisher> logger) : IEventPublisher
{
    // رویداد را ارسال نمی‌کند و فقط غیرفعال بودن پیام‌رسان را در گزارش ثبت می‌کند.
    public Task PublishAsync<TEvent>(
        TEvent integrationEvent,
        CancellationToken cancellationToken)
        where TEvent : IIntegrationEvent
    {
        logger.LogInformation(
            "RabbitMQ غیرفعال است؛ رویداد {EventType} ارسال نشد.",
            typeof(TEvent).Name);

        return Task.CompletedTask;
    }
}
