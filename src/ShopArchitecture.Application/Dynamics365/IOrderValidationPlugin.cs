namespace ShopArchitecture.Application.Dynamics365;

// قرارداد پلاگین اعتبارسنجی سفارش را تعریف می‌کند.
// شبیه‌ساز از این قرارداد استفاده می‌کند و به جزئیات پلاگین وابسته نیست.
public interface IOrderValidationPlugin
{
    // اطلاعات رویداد را بررسی می‌کند و نتیجه اعتبارسنجی را برمی‌گرداند.
    Task<SimulatedPluginExecutionResult> ExecuteAsync(
        SimulatedPluginExecutionContext context,
        CancellationToken cancellationToken);
}
