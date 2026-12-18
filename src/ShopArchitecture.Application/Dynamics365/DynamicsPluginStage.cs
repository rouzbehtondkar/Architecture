namespace ShopArchitecture.Application.Dynamics365;

// این مراحل، بخش‌های مختلف اجرای رویداد در خط لوله پلاگین داینامیکس را شبیه‌سازی می‌کنند.
public enum DynamicsPluginStage
{
    // پیش از اجرای عملیات اصلی؛ محل مناسب برای اعتبارسنجی اولیه.
    PreValidation,

    // پیش از ذخیره عملیات اصلی و درون تراکنش.
    PreOperation,

    // پس از اجرای عملیات اصلی.
    PostOperation
}
