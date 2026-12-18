namespace ShopArchitecture.Infrastructure.Messaging;

// تنظیمات اتصال و نام‌گذاری اجزای RabbitMQ در یک محل نگهداری می‌شوند.
public sealed class RabbitMqOptions
{
    // نشانی رایانه یا میزبان اجرای RabbitMQ.
    public string HostName { get; init; } = "localhost";

    // درگاه پیش‌فرض ارتباط با RabbitMQ.
    public int Port { get; init; } = 5672;

    // نام کاربری اتصال.
    public string UserName { get; init; } = "guest";

    // گذرواژه اتصال؛ مقدار واقعی باید در تنظیمات امن محیط اجرا قرار بگیرد.
    public string Password { get; init; } = "guest";

    // فضای مجازی برای جداسازی صف‌ها و پیام‌ها.
    public string VirtualHost { get; init; } = "/";

    // نام تبادل‌گر پیام‌ها.
    public string ExchangeName { get; init; } = "shop.events";

    // نام صفی که پیام‌های کاهش موجودی در آن قرار می‌گیرند.
    public string ProductStockDecreasedQueue { get; init; } = "shop.product-stock-decreased";

    // تا وقتی این گزینه خاموش است، برنامه برای اتصال به RabbitMQ تلاش نمی‌کند.
    public bool Enabled { get; init; }
}
