namespace ShopArchitecture.Application.Dynamics365;

// این کلاس اطلاعات رویدادی را نگهداری می‌کند که باعث اجرای پلاگین شده است.
public sealed record SimulatedPluginExecutionContext(
    string MessageName,
    string PrimaryEntityName,
    DynamicsPluginStage Stage,
    IReadOnlyDictionary<string, object?> InputParameters);

// نتیجه اجرای پلاگین شبیه‌سازی‌شده.
public sealed record SimulatedPluginExecutionResult(
    bool IsSuccess,
    string Message,
    string? ErrorCode,
    int? AvailableStock);
