namespace ShopArchitecture.Application.Products;

// این مدل اطلاعاتی است که کاربر برای ساخت محصول به API می‌فرستد.
public sealed record CreateProductRequest(
    string Name,          // نام محصولی که باید ثبت شود.
    string? Description,  // توضیحات اختیاری محصول.
    decimal Price,        // قیمت محصول.
    int Stock);           // تعداد موجودی اولیه محصول.

// این مدل اطلاعاتی است که کاربر برای ویرایش مشخصات محصول ارسال می‌کند.
// موجودی از این درخواست جدا شده تا فقط عملیات اختصاصی انبار آن را تغییر دهند.
public sealed record UpdateProductRequest(
    string Name,          // نام جدید محصول.
    string? Description,  // توضیحات جدید محصول.
    decimal Price);       // قیمت جدید محصول.

// این مدل تعداد واحدهایی را مشخص می‌کند که باید به موجودی اضافه یا از آن کم شوند.
public sealed record AdjustStockRequest(
    int Quantity);        // تعداد واحد موردنظر برای تغییر موجودی.

// این مدل شکل اطلاعاتی را مشخص می‌کند که پس از عملیات به کاربر برمی‌گردانیم.
public sealed record ProductResponse(
    Guid Id,              // شناسه یکتای محصول.
    string Name,          // نام محصول.
    string? Description,  // توضیحات محصول.
    decimal Price,        // قیمت محصول.
    int Stock,            // موجودی محصول.
    DateTime CreatedAtUtc); // زمان ایجاد محصول.
