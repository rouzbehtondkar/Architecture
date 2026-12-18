namespace ShopArchitecture.Application.Dynamics365;

// این مدل اطلاعات رویدادی را نگهداری می‌کند که باعث اجرای پلاگین شده است.
// در سامانه واقعی، چارچوب داینامیکس چنین اطلاعاتی را در اختیار پلاگین قرار می‌دهد.
public sealed record SimulatedPluginExecutionContext(
    string MessageName, // نام عملیاتی که رخ داده است؛ مانند ایجاد رکورد.
    string PrimaryEntityName, // نام موجودیت اصلی که رویداد روی آن اتفاق افتاده است.
    DynamicsPluginStage Stage, // مرحله‌ای از خط لوله که پلاگین در آن اجرا می‌شود.
    IReadOnlyDictionary<string, object?> InputParameters); // مقادیر ورودی همراه رویداد.

// نتیجه اجرای پلاگین شبیه‌سازی‌شده که به کنترلر و سپس به فراخواننده برگردانده می‌شود.
public sealed record SimulatedPluginExecutionResult(
    bool IsSuccess, // مشخص می‌کند اعتبارسنجی موفق بوده است یا خیر.
    string Message, // توضیح قابل فهم نتیجه یا علت رد شدن سفارش.
    string? ErrorCode, // کد ماشینی خطا برای تشخیص نوع مشکل.
    int? AvailableStock); // موجودی فعلی محصول، در صورت مشخص بودن.
