# ShopArchitecture

مینی‌پروژه فروشگاهی برای یادگیری Clean Architecture با ASP.NET Core و .NET 10.

## محدوده قابلیت‌ها
- ایجاد محصول
- دریافت محصول با شناسه
- دریافت فهرست محصولات
- ویرایش نام، توضیحات و قیمت محصول
- حذف محصول
- افزایش و کاهش موجودی با رعایت قوانین کسب‌وکار
- ذخیره‌سازی در SQL Server با EF Core

## مسیرهای مدیریت موجودی
- `POST /api/products/{productId}/inventory/increase`: افزایش موجودی محصول.
- `POST /api/products/{productId}/inventory/decrease`: کاهش موجودی محصول.

بدنه هر دو درخواست باید شامل تعداد واحدها باشد:

```json
{
  "quantity": 5
}
```

مقدار باید بزرگ‌تر از صفر باشد. کاهش موجودی بیشتر از موجودی فعلی مجاز نیست. در صورت نامعتبر بودن مقدار یا کافی نبودن موجودی، API پاسخ `400 Bad Request` می‌دهد و اگر محصول پیدا نشود پاسخ `404 Not Found` برمی‌گرداند.

برای تغییر موجودی از مسیرهای اختصاصی بالا استفاده می‌شود؛ درخواست ویرایش محصول فقط نام، توضیحات و قیمت را تغییر می‌دهد.

## ساختار
- `src/ShopArchitecture.Domain`: موجودیت‌ها و قوانین اصلی کسب‌وکار؛ از جمله قوانین موجودی در موجودیت `Product`.
- `src/ShopArchitecture.Application/Products`: سناریوها و قراردادهای مربوط به مدیریت محصول.
- `src/ShopArchitecture.Application/Inventory`: سناریوها، قراردادها و مدل‌های مربوط به مدیریت موجودی.
- `src/ShopArchitecture.Infrastructure`: پیاده‌سازی دسترسی به داده با EF Core.
- `src/ShopArchitecture.Presentation/Controllers/ProductsController.cs`: مسیرهای HTTP مربوط به محصول.
- `src/ShopArchitecture.Presentation/Controllers/InventoryController.cs`: مسیرهای HTTP مربوط به موجودی.

## سازمان‌دهی بر اساس قابلیت
قابلیت‌های محصولات و موجودی در Application و Presentation از هم جدا شده‌اند تا با اضافه شدن قابلیت‌های جدید، فایل‌های محصولات بیش از حد بزرگ و شلوغ نشوند. با این حال، موجودی همچنان ویژگی خود محصول است؛ بنابراین قوانین جلوگیری از موجودی منفی و افزایش نامعتبر داخل موجودیت Domain یعنی `Product` باقی مانده‌اند.

## قانون وابستگی
Domain مستقل است. Application به Domain وابسته است. Infrastructure قراردادهای Application را پیاده‌سازی می‌کند. Presentation درخواست HTTP را دریافت می‌کند و وابستگی‌ها را در نقطه ورود برنامه به هم متصل می‌کند.

## توضیح فایل تنظیمات
فایل `appsettings.json` از قالب استاندارد JSON استفاده می‌کند و به همین دلیل داخل آن کامنت فارسی قرار نداده‌ایم تا فایل معتبر باقی بماند.
- `ConnectionStrings:ShopDatabase`: آدرس و مشخصات اتصال به SQL Server.
- `Logging:LogLevel:Default`: سطح پیش‌فرض ثبت گزارش‌ها.
- `Logging:LogLevel:Microsoft.AspNetCore`: سطح گزارش‌های مربوط به ASP.NET Core.
- `AllowedHosts`: میزبان‌هایی که برنامه اجازه دریافت درخواست از آن‌ها را دارد.

## اجرا
1. SQL Server را اجرا کنید.
2. مقدار اتصال را در `src/ShopArchitecture.Presentation/appsettings.json` یا User Secrets تنظیم کنید.
3. از پوشه ریشه اجرا کنید:

```bash
dotnet restore
dotnet build
dotnet run --project src/ShopArchitecture.Presentation
```

برای ساخت migration، پس از نصب ابزار EF:

```bash
dotnet ef migrations add InitialCreate --project src/ShopArchitecture.Infrastructure --startup-project src/ShopArchitecture.Presentation
dotnet ef database update --project src/ShopArchitecture.Infrastructure --startup-project src/ShopArchitecture.Presentation
```

رشته اتصال پیش‌فرض نمونه است و باید متناسب با SQL Server محیط شما تغییر کند.
