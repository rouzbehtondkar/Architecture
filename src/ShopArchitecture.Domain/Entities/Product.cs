namespace ShopArchitecture.Domain.Entities;

// این کلاس قلب بخش محصولات است و قوانین اصلی کسب‌وکار را نگهداری می‌کند.
// لایه‌های دیگر برای ساخت یا تغییر محصول باید از متدهای همین کلاس استفاده کنند.
public sealed class Product
{
    // این سازنده فقط برای ابزارهایی مثل EF Core است تا بتوانند محصول را از دیتابیس بازسازی کنند.
    private Product() { }

    // شناسه یکتای هر محصول؛ مقدار آن هنگام ساخت محصول تولید می‌شود.
    public Guid Id { get; private set; }

    // نام محصول؛ فقط خود کلاس اجازه تغییر آن را دارد.
    public string Name { get; private set; } = string.Empty;

    // توضیحات محصول؛ چون اختیاری است می‌تواند مقدار خالی داشته باشد.
    public string? Description { get; private set; }

    // قیمت محصول؛ decimal برای نگهداری دقیق‌تر مقادیر مالی مناسب است.
    public decimal Price { get; private set; }

    // تعداد موجودی محصول در انبار.
    public int Stock { get; private set; }

    // زمان ایجاد محصول بر اساس ساعت هماهنگ جهانی ذخیره می‌شود.
    public DateTime CreatedAtUtc { get; private set; }

    // این روش تنها مسیر عمومی ساخت محصول است تا قوانین قبل از ایجاد بررسی شوند.
    public static Product Create(string name, string? description, decimal price, int stock)
    {
        // قبل از ساخت محصول، نام و قیمت و موجودی را بررسی می‌کنیم.
        Validate(name, price, stock);

        // اگر اطلاعات معتبر بود، نمونه جدید محصول را می‌سازیم.
        return new Product
        {
            // برای محصول یک شناسه یکتا تولید می‌کنیم.
            Id = Guid.NewGuid(),

            // فاصله‌های ابتدا و انتهای نام را حذف می‌کنیم.
            Name = name.Trim(),

            // توضیحات را مرتب می‌کنیم و اگر خالی بود null قرار می‌دهیم.
            Description = NormalizeDescription(description),

            // قیمت معتبر را در محصول قرار می‌دهیم.
            Price = price,

            // موجودی اولیه محصول را هنگام ساخت ثبت می‌کنیم.
            Stock = stock,

            // زمان فعلی را با مبنای UTC ثبت می‌کنیم.
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    // این روش فقط اطلاعات توصیفی و قیمت محصول را تغییر می‌دهد؛ موجودی مسیر جداگانه دارد.
    // جدا بودن تغییر موجودی کمک می‌کند عملیات انبار قوانین و مسیر مشخص خودش را داشته باشد.
    public void Update(string name, string? description, decimal price)
    {
        // قبل از تغییر اطلاعات، قوانین نام و قیمت را بررسی می‌کنیم.
        ValidateDetails(name, price);

        // نام جدید را پس از حذف فاصله‌های اضافی ثبت می‌کنیم.
        Name = name.Trim();

        // توضیحات جدید را یکدست می‌کنیم.
        Description = NormalizeDescription(description);

        // قیمت جدید را جایگزین می‌کنیم.
        Price = price;
    }

    // این متد مقدار مشخصی به موجودی فعلی محصول اضافه می‌کند.
    public void IncreaseStock(int quantity)
    {
        // افزایش موجودی با عدد صفر یا منفی مجاز نیست.
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "مقدار افزایش موجودی باید بیشتر از صفر باشد.");

        // از سرریز عدد صحیح هنگام افزایش موجودی جلوگیری می‌کنیم.
        if (quantity > int.MaxValue - Stock)
            throw new ArgumentOutOfRangeException(nameof(quantity), "مقدار موجودی بیش از محدوده مجاز است.");

        // فقط پس از عبور از بررسی‌ها، موجودی را افزایش می‌دهیم.
        Stock += quantity;
    }

    // این متد مقدار مشخصی از موجودی فعلی محصول کم می‌کند.
    public void DecreaseStock(int quantity)
    {
        // کاهش موجودی با عدد صفر یا منفی مجاز نیست.
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "مقدار کاهش موجودی باید بیشتر از صفر باشد.");

        // اجازه نمی‌دهیم مقدار درخواستی از موجودی فعلی بیشتر باشد.
        if (quantity > Stock)
            throw new InvalidOperationException("موجودی محصول برای این کاهش کافی نیست.");

        // پس از بررسی کافی بودن موجودی، مقدار را کم می‌کنیم.
        Stock -= quantity;
    }

    // این بخش قوانین مشترک معتبر بودن نام، قیمت و موجودی اولیه محصول را نگهداری می‌کند.
    private static void Validate(string name, decimal price, int stock)
    {
        // قوانین نام و قیمت را بررسی می‌کنیم.
        ValidateDetails(name, price);

        // موجودی منفی معنی ندارد.
        if (stock < 0)
            throw new ArgumentException("موجودی نمی‌تواند منفی باشد.");
    }

    // این متد قوانین مربوط به نام و قیمت را بررسی می‌کند.
    private static void ValidateDetails(string name, decimal price)
    {
        // نام خالی یا فقط شامل فاصله قابل قبول نیست.
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("نام محصول الزامی است.");

        // طول نام نباید از ۱۵۰ کاراکتر بیشتر شود.
        if (name.Trim().Length > 150)
            throw new ArgumentException("نام محصول نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        // قیمت صفر یا منفی برای محصول مجاز نیست.
        if (price <= 0)
            throw new ArgumentException("قیمت محصول باید بیشتر از صفر باشد.");
    }

    // توضیحات خالی را به null تبدیل می‌کنیم و متن معتبر را مرتب می‌کنیم.
    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
