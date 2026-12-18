using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ShopArchitecture.Application.Inventory.Events;

namespace ShopArchitecture.Infrastructure.Messaging;

// این سرویس در پس‌زمینه منتظر پیام‌های کاهش موجودی می‌ماند.
public sealed class ProductStockDecreasedConsumer(
    RabbitMqOptions options,
    ILogger<ProductStockDecreasedConsumer> logger) : BackgroundService
{
    // این متد با شروع برنامه اجرا می‌شود و تا زمان خاموش شدن برنامه فعال می‌ماند.
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // اگر ارتباط قطع شود، چند ثانیه صبر می‌کنیم و دوباره تلاش می‌کنیم.
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = options.HostName,
                    Port = options.Port,
                    UserName = options.UserName,
                    Password = options.Password,
                    VirtualHost = options.VirtualHost
                };

                // مصرف‌کننده یک اتصال و یک کانال برای دریافت پیام‌ها نگه می‌دارد.
                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(
                    cancellationToken: stoppingToken);

                // نام و نوع تبادل‌گر باید با تنظیمات فرستنده یکسان باشد.
                await channel.ExchangeDeclareAsync(
                    exchange: options.ExchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);

                // صف پایدار ساخته می‌شود تا با قطع و وصل شدن سرویس از بین نرود.
                await channel.QueueDeclareAsync(
                    queue: options.ProductStockDecreasedQueue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);

                // صف را به مسیر پیام‌های کاهش موجودی متصل می‌کنیم.
                await channel.QueueBindAsync(
                    queue: options.ProductStockDecreasedQueue,
                    exchange: options.ExchangeName,
                    routingKey: "product.stock-decreased",
                    arguments: null,
                    cancellationToken: stoppingToken);

                // تعداد پیام‌های هم‌زمان تحویل‌شده به این مصرف‌کننده را محدود می‌کنیم.
                await channel.BasicQosAsync(
                    prefetchSize: 0,
                    prefetchCount: 10,
                    global: false,
                    cancellationToken: stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(channel);

                // با رسیدن هر پیام، آن را باز می‌کنیم و پردازش می‌کنیم.
                consumer.ReceivedAsync += async (_, delivery) =>
                {
                    try
                    {
                        var stockEvent = JsonSerializer.Deserialize<ProductStockDecreasedEvent>(
                            delivery.Body.Span);

                        if (stockEvent is null)
                            throw new InvalidOperationException("محتوای پیام کاهش موجودی معتبر نیست.");

                        // فعلاً برای یادگیری، نتیجه دریافت پیام را در گزارش برنامه ثبت می‌کنیم.
                        logger.LogInformation(
                            "کاهش موجودی دریافت شد؛ محصول: {ProductId}، مقدار کاهش: {Quantity}، موجودی جدید: {CurrentStock}",
                            stockEvent.ProductId,
                            stockEvent.Quantity,
                            stockEvent.CurrentStock);

                        // فقط پس از پردازش موفق، دریافت پیام را تأیید می‌کنیم.
                        await channel.BasicAckAsync(
                            delivery.DeliveryTag,
                            multiple: false,
                            cancellationToken: stoppingToken);
                    }
                    catch (Exception exception)
                    {
                        logger.LogError(exception, "پردازش پیام کاهش موجودی ناموفق بود.");

                        // پیام نامعتبر یا پردازش‌نشده دوباره وارد صف نمی‌شود تا چرخه تکرار بی‌نهایت ایجاد نشود.
                        await channel.BasicNackAsync(
                            delivery.DeliveryTag,
                            multiple: false,
                            requeue: false,
                            cancellationToken: stoppingToken);
                    }
                };

                // دریافت پیام‌ها را با تأیید دستی فعال می‌کنیم.
                await channel.BasicConsumeAsync(
                    queue: options.ProductStockDecreasedQueue,
                    autoAck: false,
                    consumer: consumer,
                    cancellationToken: stoppingToken);

                logger.LogInformation(
                    "مصرف‌کننده صف {QueueName} آماده دریافت پیام است.",
                    options.ProductStockDecreasedQueue);

                // تا زمان توقف برنامه اتصال را باز نگه می‌داریم.
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // خاموش شدن برنامه پایان طبیعی کار مصرف‌کننده است.
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "اتصال مصرف‌کننده به RabbitMQ ناموفق بود؛ تلاش مجدد انجام می‌شود.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
