using ShopArchitecture.Domain.Entities; // برای ساختن و تغییر دادن محصول با رعایت قوانین لایه دامنه.

namespace ShopArchitecture.Application.Products;

// این کلاس سناریوهای اصلی کار با محصول را اجرا می‌کند.
// برای دیتابیس از مخزن و برای حافظه موقت از قرارداد کش استفاده می‌کند.
public sealed class ProductService(
    IProductRepository repository,
    IProductCache cache) : IProductService
{
    // محصول جدید را ایجاد و در دیتابیس ذخیره می‌کند.
    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        // ساخت محصول از مسیر دامنه انجام می‌شود تا قوانین کسب‌وکار همان‌جا بررسی شوند.
        var product = Product.Create(
            request.Name, request.Description, request.Price, request.Stock);

        // محصول برای ذخیره به مخزن داده سپرده می‌شود.
        await repository.AddAsync(product, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        // چون فهرست قبلی دیگر کامل و به‌روز نیست، نسخه ذخیره‌شده آن را حذف می‌کنیم.
        await cache.RemoveProductsAsync(cancellationToken);

        // موجودیت دامنه را به مدلی تبدیل می‌کنیم که برای پاسخ به درخواست مناسب است.
        return Map(product);
    }

    // اطلاعات یک محصول را ابتدا از حافظه موقت و در صورت نیاز از دیتابیس می‌خواند.
    public async Task<ProductResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        // ابتدا سراغ کش می‌رویم تا در صورت وجود داده، نیازی به مراجعه به دیتابیس نباشد.
        var cachedProduct = await cache.GetProductAsync(id, cancellationToken);
        if (cachedProduct is not null)
            return cachedProduct; // داده پیدا شده است؛ همان را برمی‌گردانیم.

        // اگر داده در کش نبود، آن را از دیتابیس می‌خوانیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null; // محصولی با این شناسه در دیتابیس وجود ندارد.

        // پاسخ را می‌سازیم و برای درخواست‌های بعدی در کش قرار می‌دهیم.
        var response = Map(product);
        await cache.SetProductAsync(response, cancellationToken);
        return response;
    }

    // فهرست محصولات را با روش کش‌محور دریافت می‌کند.
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        // ابتدا بررسی می‌کنیم آیا فهرست قبلاً در حافظه موقت ذخیره شده است.
        var cachedProducts = await cache.GetProductsAsync(cancellationToken);
        if (cachedProducts is not null)
            return cachedProducts; // در صورت وجود، همان فهرست را برمی‌گردانیم.

        // در نبود فهرست در کش، اطلاعات را از دیتابیس دریافت می‌کنیم.
        var products = await repository.GetAllAsync(cancellationToken);

        // موجودیت‌های دامنه را به مدل پاسخ تبدیل می‌کنیم.
        var responses = products.Select(Map).ToList();

        // نتیجه را برای درخواست‌های بعدی در کش ذخیره می‌کنیم.
        await cache.SetProductsAsync(responses, cancellationToken);
        return responses;
    }

    // اطلاعات محصول موجود را ویرایش می‌کند.
    public async Task<ProductResponse?> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        // ابتدا محصول را از دیتابیس پیدا می‌کنیم تا نسخه اصلی آن را تغییر دهیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null; // محصولی برای ویرایش پیدا نشد.

        // تغییر اطلاعات از طریق متد دامنه انجام می‌شود تا قوانین محصول رعایت شوند.
        product.Update(request.Name, request.Description, request.Price);
        await repository.SaveChangesAsync(cancellationToken);

        // هم جزئیات این محصول و هم فهرست محصولات ممکن است قدیمی شده باشند.
        await cache.RemoveProductAsync(id, cancellationToken);
        await cache.RemoveProductsAsync(cancellationToken);

        return Map(product);
    }

    // محصول را از دیتابیس حذف می‌کند.
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        // ابتدا وجود محصول را بررسی می‌کنیم.
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false; // محصولی برای حذف وجود ندارد.

        // حذف از طریق مخزن انجام و سپس تغییرات در دیتابیس ثبت می‌شود.
        repository.Remove(product);
        await repository.SaveChangesAsync(cancellationToken);

        // داده جزئیات محصول و فهرست محصولات را پاک می‌کنیم تا نسخه قدیمی برنگردد.
        await cache.RemoveProductAsync(id, cancellationToken);
        await cache.RemoveProductsAsync(cancellationToken);

        return true;
    }

    // موجودیت دامنه را به مدل پاسخ تبدیل می‌کند.
    // این جداسازی باعث می‌شود مدل داخلی دامنه مستقیماً به لایه نمایش داده نشود.
    private static ProductResponse Map(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price,
            product.Stock, product.CreatedAtUtc);
}
