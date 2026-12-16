using ShopArchitecture.Application.Dynamics365; // برای ثبت پلاگین شبیه‌سازی‌شده داینامیکس.
using ShopArchitecture.Application.Inventory; // برای معرفی قرارداد سرویس مدیریت موجودی.
using ShopArchitecture.Application.Products; // برای معرفی قرارداد سرویس محصولات و پیاده‌سازی آن.
using ShopArchitecture.Infrastructure; // برای ثبت سرویس‌های زیرساخت و اتصال دیتابیس.

// سازنده برنامه وب و محل جمع‌آوری تنظیمات و سرویس‌ها را ایجاد می‌کنیم.
var builder = WebApplication.CreateBuilder(args);

// قابلیت شناسایی و اجرای کنترلرهای API را فعال می‌کنیم.
builder.Services.AddControllers();

// به سیستم تزریق وابستگی می‌گوییم هرجا IProductService خواسته شد ProductService بسازد.
builder.Services.AddScoped<IProductService, ProductService>();

// سرویس مستقل مدیریت موجودی را ثبت می‌کنیم.
builder.Services.AddScoped<IInventoryService, InventoryService>();

// پلاگین اعتبارسنجی سفارش و شبیه‌ساز خط لوله اجرای آن را ثبت می‌کنیم.
builder.Services.AddScoped<IOrderValidationPlugin, ValidateOrderPlugin>();
builder.Services.AddScoped<IDynamicsPluginSimulator, DynamicsPluginSimulator>();

// تنظیمات SQL Server و پیاده‌سازی Repository را از لایه زیرساخت ثبت می‌کنیم.
builder.Services.AddInfrastructure(builder.Configuration);

// برنامه را با سرویس‌های ثبت‌شده آماده اجرا می‌کنیم.
var app = builder.Build();

// مسیرهای تعریف‌شده در کنترلرها را به برنامه متصل می‌کنیم.
app.MapControllers();

// سرور وب را اجرا می‌کنیم و منتظر درخواست‌ها می‌مانیم.
app.Run();
