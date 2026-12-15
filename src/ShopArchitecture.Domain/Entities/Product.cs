namespace ShopArchitecture.Domain.Entities;

public sealed class Product
{
    private Product() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Product Create(string name, string? description, decimal price, int stock)
    {
        Validate(name, price, stock);

        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = NormalizeDescription(description),
            Price = price,
            Stock = stock,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(string name, string? description, decimal price, int stock)
    {
        Validate(name, price, stock);

        Name = name.Trim();
        Description = NormalizeDescription(description);
        Price = price;
        Stock = stock;
    }

    private static void Validate(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("نام محصول الزامی است.");

        if (name.Trim().Length > 150)
            throw new ArgumentException("نام محصول نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        if (price <= 0)
            throw new ArgumentException("قیمت محصول باید بیشتر از صفر باشد.");

        if (stock < 0)
            throw new ArgumentException("موجودی نمی‌تواند منفی باشد.");
    }

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
