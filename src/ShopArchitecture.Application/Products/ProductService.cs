using ShopArchitecture.Domain.Entities;

namespace ShopArchitecture.Application.Products;

public sealed class ProductService(IProductRepository repository) : IProductService
{
    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = Product.Create(
            request.Name, request.Description, request.Price, request.Stock);

        await repository.AddAsync(product, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return Map(product);
    }

    public async Task<ProductResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : Map(product);
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var products = await repository.GetAllAsync(cancellationToken);
        return products.Select(Map).ToList();
    }

    public async Task<ProductResponse?> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null;

        product.Update(request.Name, request.Description, request.Price, request.Stock);
        await repository.SaveChangesAsync(cancellationToken);

        return Map(product);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false;

        repository.Remove(product);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ProductResponse Map(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price,
            product.Stock, product.CreatedAtUtc);
}
