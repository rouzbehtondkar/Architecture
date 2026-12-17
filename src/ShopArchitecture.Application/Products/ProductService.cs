using ShopArchitecture.Domain.Entities; // برای ساختن و تغییر دادن محصول با قوانین Domain.

namespace ShopArchitecture.Application.Products;

// این کلاس سناریوهای محصولات را اجرا می‌کند و کش را از طریق یک قرارداد دریافت می‌کند.
public sealed class ProductService(
    IProductRepository repository,
    IProductCache cache) : IProductService
{
    // محصول جدید را در دیتابیس ذخیره می‌کند و فهرست کش‌شده را نامعتبر می‌کند.
    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = Product.Create(
            request.Name, request.Description, request.Price, request.Stock);

        await repository.AddAsync(product, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        await cache.RemoveProductsAsync(cancellationToken);

        return Map(product);
    }

    // ابتدا کش را بررسی می‌کند؛ در صورت نبودن داده، از دیتابیس می‌خواند.
    public async Task<ProductResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var cachedProduct = await cache.GetProductAsync(id, cancellationToken);
        if (cachedProduct is not null)
            return cachedProduct;

        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null;

        var response = Map(product);
        await cache.SetProductAsync(response, cancellationToken);
        return response;
    }

    // فهرست محصولات را از کش می‌خواند و در صورت Cache Miss از دیتابیس دریافت می‌کند.
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var cachedProducts = await cache.GetProductsAsync(cancellationToken);
        if (cachedProducts is not null)
            return cachedProducts;

        var products = await repository.GetAllAsync(cancellationToken);
        var responses = products.Select(Map).ToList();

        await cache.SetProductsAsync(responses, cancellationToken);
        return responses;
    }

    // پس از ویرایش محصول، کش همان محصول و فهرست محصولات را پاک می‌کند.
    public async Task<ProductResponse?> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null;

        product.Update(request.Name, request.Description, request.Price);
        await repository.SaveChangesAsync(cancellationToken);

        await cache.RemoveProductAsync(id, cancellationToken);
        await cache.RemoveProductsAsync(cancellationToken);

        return Map(product);
    }

    // پس از حذف محصول، ورودی‌های مرتبط با آن را از کش پاک می‌کند.
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false;

        repository.Remove(product);
        await repository.SaveChangesAsync(cancellationToken);

        await cache.RemoveProductAsync(id, cancellationToken);
        await cache.RemoveProductsAsync(cancellationToken);

        return true;
    }

    // موجودیت Domain را به مدل پاسخ API تبدیل می‌کند.
    private static ProductResponse Map(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price,
            product.Stock, product.CreatedAtUtc);
}
