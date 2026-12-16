using ShopArchitecture.Application.Products;

namespace ShopArchitecture.Application.Dynamics365;

// این کلاس رفتار یک پلاگین اعتبارسنجی را پیش از ثبت سفارش شبیه‌سازی می‌کند.
// این کلاس از SDK واقعی Dynamics استفاده نمی‌کند و برای تمرین منطق و ساختار است.
public sealed class ValidateOrderPlugin(IProductRepository productRepository) : IOrderValidationPlugin
{
    public async Task<SimulatedPluginExecutionResult> ExecuteAsync(
        SimulatedPluginExecutionContext context,
        CancellationToken cancellationToken)
    {
        // فقط رویداد ایجاد سفارش در مرحله پیش‌اعتبارسنجی باید توسط این پلاگین بررسی شود.
        if (context.MessageName != "Create" ||
            context.PrimaryEntityName != "salesorder" ||
            context.Stage != DynamicsPluginStage.PreValidation)
        {
            return new SimulatedPluginExecutionResult(
                false,
                "این پلاگین فقط رویداد ایجاد سفارش را در مرحله پیش‌اعتبارسنجی می‌پذیرد.",
                "UnsupportedEvent",
                null);
        }

        // شناسه محصول و تعداد سفارش را از پارامترهای رویداد دریافت می‌کنیم.
        if (!context.InputParameters.TryGetValue("productId", out var productValue) ||
            productValue is not Guid productId)
        {
            return new SimulatedPluginExecutionResult(
                false, "شناسه محصول معتبر نیست.", "InvalidProductId", null);
        }

        if (!context.InputParameters.TryGetValue("quantity", out var quantityValue) ||
            quantityValue is not int quantity ||
            quantity <= 0)
        {
            return new SimulatedPluginExecutionResult(
                false, "تعداد سفارش باید عددی بزرگ‌تر از صفر باشد.", "InvalidQuantity", null);
        }

        // محصول را از مخزن اطلاعات دریافت می‌کنیم.
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);

        // اگر محصول وجود نداشته باشد، اجازه ادامه فرایند سفارش را نمی‌دهیم.
        if (product is null)
        {
            return new SimulatedPluginExecutionResult(
                false, "محصول موردنظر پیدا نشد.", "ProductNotFound", null);
        }

        // موجودی را پیش از ثبت سفارش بررسی می‌کنیم.
        if (product.Stock < quantity)
        {
            return new SimulatedPluginExecutionResult(
                false,
                $"موجودی کافی نیست. موجودی فعلی: {product.Stock}",
                "InsufficientStock",
                product.Stock);
        }

        // در این مرحله فقط اعتبارسنجی انجام شده و موجودی تغییر نمی‌کند.
        return new SimulatedPluginExecutionResult(
            true,
            "اعتبارسنجی موفق بود؛ سفارش می‌تواند وارد مرحله ثبت شود.",
            null,
            product.Stock);
    }
}
