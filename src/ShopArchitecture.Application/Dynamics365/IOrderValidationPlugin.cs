namespace ShopArchitecture.Application.Dynamics365;

// قرارداد پلاگین اعتبارسنجی سفارش را تعریف می‌کند.
public interface IOrderValidationPlugin
{
    // رویداد دریافتی را بررسی می‌کند و نتیجه اعتبارسنجی را برمی‌گرداند.
    Task<SimulatedPluginExecutionResult> ExecuteAsync(
        SimulatedPluginExecutionContext context,
        CancellationToken cancellationToken);
}
