namespace ShopArchitecture.Application.Inventory;

// این مدل‌ها برای دریافت درخواست تغییر موجودی و برگرداندن نتیجه آن استفاده می‌شوند.

// این مدل تعداد واحدهایی را مشخص می‌کند که باید به موجودی اضافه یا از آن کم شوند.
public sealed record AdjustStockRequest(
    int Quantity); // تعداد واحد موردنظر برای تغییر موجودی.

// این مدل نتیجه عملیات انبار را به شکل ساده به لایه نمایش برمی‌گرداند.
public sealed record InventoryResponse(
    Guid ProductId,       // شناسه محصولی که موجودی آن تغییر کرده است.
    string ProductName,   // نام محصول.
    int AvailableStock);  // تعداد موجودی باقی‌مانده.
