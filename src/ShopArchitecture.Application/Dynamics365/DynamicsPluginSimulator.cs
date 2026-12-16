namespace ShopArchitecture.Application.Dynamics365;

// این سرویس یک رویداد مشابه Dynamics ایجاد می‌کند و آن را به پلاگین می‌فرستد.
public sealed class DynamicsPluginSimulator(IOrderValidationPlugin orderValidationPlugin)
    : IDynamicsPluginSimulator
{
    public Task<SimulatedPluginExecutionResult> ValidateOrderAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        // اطلاعات رویداد ایجاد سفارش را مشابه Execution Context آماده می‌کنیم.
        var context = new SimulatedPluginExecutionContext(
            MessageName: "Create",
            PrimaryEntityName: "salesorder",
            Stage: DynamicsPluginStage.PreValidation,
            InputParameters: new Dictionary<string, object?>
            {
                ["productId"] = productId,
                ["quantity"] = quantity
            });

        // اجرای پلاگین را به قرارداد آن واگذار می‌کنیم.
        return orderValidationPlugin.ExecuteAsync(context, cancellationToken);
    }
}
