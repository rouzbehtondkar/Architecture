namespace ShopArchitecture.Application.Products;

// این مدل‌ها داده‌هایی هستند که بین لایه نمایش و لایه برنامه جابه‌جا می‌شوند.
// این مدل‌ها موجودیت اصلی دامنه نیستند و برای دریافت و ارسال اطلاعات به کار می‌روند.

// این مدل اطلاعاتی است که کاربر برای ساخت محصول به API می‌فرستد.
public sealed record CreateProductRequest(
    string Name,          // نام محصولی که باید ثبت شود.
    string? Description,  // توضیحات اختیاری محصول.
    decimal Price,        // قیمت محصول.
    int Stock);           // تعداد موجودی اولیه محصول.

// این مدل اطلاعاتی است که کاربر برای ویرایش مشخصات محصول ارسال می‌کند.
// موجودی از این درخواست جدا شده تا فقط بخش انبار آن را تغییر دهد.
public sealed record UpdateProductRequest(
    string Name,          // نام جدید محصول.
    string? Description,  // توضیحات جدید محصول.
    decimal Price);       // قیمت جدید محصول.

// این مدل اطلاعاتی است که پس از دریافت یا تغییر محصول به کاربر برمی‌گردانیم.
// استفاده از این مدل باعث می‌شود جزئیات داخلی موجودیت دامنه مستقیماً به بیرون نرود.
public sealed record ProductResponse(
    Guid Id,              // شناسه یکتای محصول.
    string Name,          // نام محصول.
    string? Description,  // توضیحات محصول.
    decimal Price,        // قیمت محصول.
    int Stock,            // موجودی فعلی محصول.
    DateTime CreatedAtUtc); // زمان ایجاد محصول.
