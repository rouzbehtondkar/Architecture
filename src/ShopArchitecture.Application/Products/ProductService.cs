using ShopArchitecture.Domain.Entities; // برای ساختن و تغییر دادن محصول با قوانین Domain.

namespace ShopArchitecture.Application.Products;

// این کلاس مراحل اصلی عملیات محصول را مدیریت می‌کند.
// قرارداد مخزن از بیرون به آن داده می‌شود؛ پس به پیاده‌سازی دیتابیس وابسته نیست.
public sealed class ProductService(IProductRepository repository) : IProductService
{
    // این متد سناریوی کامل ثبت محصول را اجرا می‌کند.
    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request, // اطلاعاتی که از درخواست کاربر آمده است.
        CancellationToken cancellationToken) // امکان لغو عملیات در صورت قطع درخواست.
    {
        // با کمک Domain محصول را می‌سازیم تا قوانین کسب‌وکار رعایت شوند.
        var product = Product.Create(
            request.Name, request.Description, request.Price, request.Stock);

        // محصول ساخته‌شده را به مخزن می‌سپاریم.
        await repository.AddAsync(product, cancellationToken);

        // تغییرات را در دیتابیس ثبت می‌کنیم.
        await repository.SaveChangesAsync(cancellationToken);

        // موجودیت داخلی را به مدل پاسخ مناسب برای API تبدیل می‌کنیم.
        return Map(product);
    }

    // این متد یک محصول را با شناسه دریافت می‌کند.
    public async Task<ProductResponse?> GetByIdAsync(
        Guid id, // شناسه محصول موردنظر.
        CancellationToken cancellationToken)
    {
        // برای پیدا کردن محصول از قرارداد مخزن استفاده می‌کنیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);

        // اگر محصول پیدا نشد null و اگر پیدا شد مدل پاسخ را برمی‌گردانیم.
        return product is null ? null : Map(product);
    }

    // این متد فهرست همه محصولات را دریافت می‌کند.
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        // محصولات را از مخزن می‌گیریم.
        var products = await repository.GetAllAsync(cancellationToken);

        // هر موجودیت را به مدل پاسخ تبدیل می‌کنیم و فهرست نهایی را می‌سازیم.
        return products.Select(Map).ToList();
    }

    // این متد اطلاعات توصیفی و قیمت یک محصول موجود را ویرایش می‌کند.
    public async Task<ProductResponse?> UpdateAsync(
        Guid id, // شناسه محصولی که باید ویرایش شود.
        UpdateProductRequest request, // اطلاعات جدید محصول.
        CancellationToken cancellationToken)
    {
        // ابتدا محصول فعلی را پیدا می‌کنیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);

        // اگر محصول وجود نداشت، چیزی برای ویرایش نداریم.
        if (product is null)
            return null;

        // قوانین Domain را برای تغییر نام و توضیحات و قیمت اجرا می‌کنیم.
        product.Update(request.Name, request.Description, request.Price);

        // تغییرات محصول را در دیتابیس ثبت می‌کنیم.
        await repository.SaveChangesAsync(cancellationToken);

        // نتیجه ویرایش را به مدل پاسخ تبدیل می‌کنیم.
        return Map(product);
    }

    // این متد یک محصول را حذف می‌کند.
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        // ابتدا محصول موردنظر را پیدا می‌کنیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);

        // اگر محصول وجود نداشت، حذف ناموفق است.
        if (product is null)
            return false;

        // محصول را برای حذف به مخزن معرفی می‌کنیم.
        repository.Remove(product);

        // حذف را در دیتابیس ثبت می‌کنیم.
        await repository.SaveChangesAsync(cancellationToken);

        // اعلام می‌کنیم حذف با موفقیت انجام شده است.
        return true;
    }

    // این متد سناریوی افزایش موجودی یک محصول را اجرا می‌کند.
    public async Task<ProductResponse?> IncreaseStockAsync(
        Guid id, // شناسه محصولی که باید موجودی آن افزایش یابد.
        int quantity, // تعداد واحدهایی که باید اضافه شوند.
        CancellationToken cancellationToken)
    {
        // ابتدا محصول را از مخزن دریافت می‌کنیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);

        // اگر محصول پیدا نشد، نتیجه خالی برمی‌گردانیم.
        if (product is null)
            return null;

        // قانون افزایش موجودی را در خود موجودیت محصول اجرا می‌کنیم.
        product.IncreaseStock(quantity);

        // موجودی جدید را در دیتابیس ذخیره می‌کنیم.
        await repository.SaveChangesAsync(cancellationToken);

        // اطلاعات به‌روز محصول را به شکل پاسخ برمی‌گردانیم.
        return Map(product);
    }

    // این متد سناریوی کاهش موجودی یک محصول را اجرا می‌کند.
    public async Task<ProductResponse?> DecreaseStockAsync(
        Guid id, // شناسه محصولی که باید موجودی آن کاهش یابد.
        int quantity, // تعداد واحدهایی که باید کم شوند.
        CancellationToken cancellationToken)
    {
        // ابتدا محصول را از مخزن دریافت می‌کنیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);

        // اگر محصول پیدا نشد، نتیجه خالی برمی‌گردانیم.
        if (product is null)
            return null;

        // قانون کاهش موجودی در Domain بررسی می‌شود؛ موجودی منفی مجاز نیست.
        product.DecreaseStock(quantity);

        // موجودی جدید را در دیتابیس ذخیره می‌کنیم.
        await repository.SaveChangesAsync(cancellationToken);

        // اطلاعات به‌روز محصول را به شکل پاسخ برمی‌گردانیم.
        return Map(product);
    }

    // این تابع کمکی، موجودیت Domain را به مدل خروجی API تبدیل می‌کند.
    private static ProductResponse Map(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price,
            product.Stock, product.CreatedAtUtc);
}
