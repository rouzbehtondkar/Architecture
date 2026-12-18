namespace ShopArchitecture.Application.Dynamics365;

// این سرویس یک رویداد مشابه سامانه داینامیکس ایجاد می‌کند و آن را به پلاگین می‌فرستد.
// وظیفه آن ساختن اطلاعات رویداد و تحویل اجرای آن به پلاگین است، نه انجام اعتبارسنجی مستقیم.
public sealed class DynamicsPluginSimulator(IOrderValidationPlugin orderValidationPlugin)
    : IDynamicsPluginSimulator
{
    public Task<SimulatedPluginExecutionResult> ValidateOrderAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        // اطلاعات رویداد ایجاد سفارش را مشابه زمینه اجرای پلاگین آماده می‌کنیم.
        var context = new SimulatedPluginExecutionContext(
            MessageName: "Create",
            PrimaryEntityName: "salesorder",
            Stage: DynamicsPluginStage.PreValidation,
            InputParameters: new Dictionary<string, object?>
            {
                // شناسه محصول و تعداد سفارش، ورودی‌هایی هستند که پلاگین باید بررسی کند.
                ["productId"] = productId,
                ["quantity"] = quantity
            });

        // اجرای پلاگین را به قرارداد آن واگذار می‌کنیم.
        return orderValidationPlugin.ExecuteAsync(context, cancellationToken);
    }
}
