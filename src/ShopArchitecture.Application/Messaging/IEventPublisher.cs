namespace ShopArchitecture.Application.Messaging;

// این قرارداد روش انتشار رویدادها را تعریف می‌کند.
// لایه برنامه به RabbitMQ یا هیچ ابزار پیام‌رسانی خاصی وابسته نیست.
public interface IEventPublisher
{
    // یک رویداد را برای ارسال به سامانه پیام‌رسان تحویل می‌گیرد.
    Task PublishAsync<TEvent>(
        TEvent integrationEvent,
        CancellationToken cancellationToken)
        where TEvent : IIntegrationEvent;
}
