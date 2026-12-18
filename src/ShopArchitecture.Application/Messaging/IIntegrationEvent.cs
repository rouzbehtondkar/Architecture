namespace ShopArchitecture.Application.Messaging;

// هر پیامی که قرار است بین بخش‌های مستقل برنامه جابه‌جا شود، این قرارداد را پیاده‌سازی می‌کند.
public interface IIntegrationEvent
{
    // مسیر پیام را برای هدایت آن به صف مناسب مشخص می‌کند.
    string RoutingKey { get; }
}
