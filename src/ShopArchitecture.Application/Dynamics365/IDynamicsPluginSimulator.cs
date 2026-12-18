namespace ShopArchitecture.Application.Dynamics365;

// این قرارداد اجرای سناریوی شبیه‌سازی‌شده پلاگین را در اختیار لایه وب قرار می‌دهد.
// کنترلر به این قرارداد وابسته است و از کلاس اجرایی شبیه‌ساز خبر ندارد.
public interface IDynamicsPluginSimulator
{
    // رویداد اعتبارسنجی سفارش را اجرا و نتیجه آن را برمی‌گرداند.
    Task<SimulatedPluginExecutionResult> ValidateOrderAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken);
}
