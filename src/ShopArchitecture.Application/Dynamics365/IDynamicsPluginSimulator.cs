namespace ShopArchitecture.Application.Dynamics365;

// این قرارداد اجرای سناریوی شبیه‌سازی‌شده پلاگین را در اختیار لایه وب قرار می‌دهد.
public interface IDynamicsPluginSimulator
{
    Task<SimulatedPluginExecutionResult> ValidateOrderAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken);
}
