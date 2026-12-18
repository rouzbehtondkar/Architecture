using System.Text.Json;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using ShopArchitecture.Application.Messaging;

namespace ShopArchitecture.Infrastructure.Messaging;

// این کلاس نقش فرستنده را دارد و رویدادهای برنامه را به RabbitMQ تحویل می‌دهد.
public sealed class RabbitMqEventPublisher(
    RabbitMqOptions options,
    ILogger<RabbitMqEventPublisher> logger) : IEventPublisher
{
    // رویداد را به پیام متنی تبدیل می‌کند و آن را به تبادل‌گر می‌فرستد.
    public async Task PublishAsync<TEvent>(
        TEvent integrationEvent,
        CancellationToken cancellationToken)
        where TEvent : IIntegrationEvent
    {
        // تنظیمات اتصال را به کتابخانه RabbitMQ معرفی می‌کنیم.
        var factory = new ConnectionFactory
        {
            HostName = options.HostName,
            Port = options.Port,
            UserName = options.UserName,
            Password = options.Password,
            VirtualHost = options.VirtualHost
        };

        // برای این نمونه آموزشی، اتصال و کانال هنگام ارسال ساخته و پس از آن آزاد می‌شوند.
        // در سامانه پرترافیک بهتر است اتصال مدیریت‌شده و قابل استفاده مجدد داشته باشیم.
        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        // تبادل‌گر از نوع موضوعی پیام را بر اساس مسیر آن هدایت می‌کند.
        await channel.ExchangeDeclareAsync(
            exchange: options.ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        // شیء رویداد را به بایت‌های قابل انتقال تبدیل می‌کنیم.
        var messageBody = JsonSerializer.SerializeToUtf8Bytes(integrationEvent);

        // پیام را ماندگار علامت می‌زنیم تا RabbitMQ بتواند آن را پس از راه‌اندازی مجدد حفظ کند.
        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            MessageId = Guid.NewGuid().ToString()
        };

        // مسیر رویداد تعیین می‌کند پیام برای کدام مصرف‌کننده در نظر گرفته شده است.
        await channel.BasicPublishAsync(
            exchange: options.ExchangeName,
            routingKey: integrationEvent.RoutingKey,
            mandatory: false,
            basicProperties: properties,
            body: messageBody,
            cancellationToken: cancellationToken);

        logger.LogInformation(
            "رویداد {EventType} با مسیر {RoutingKey} به RabbitMQ ارسال شد.",
            typeof(TEvent).Name,
            integrationEvent.RoutingKey);
    }
}
