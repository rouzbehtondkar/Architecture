using Microsoft.AspNetCore.Mvc; // ابزارهای ساخت کنترلر و پاسخ‌های HTTP.
using ShopArchitecture.Application.Products; // برای استفاده از سرویس و مدل‌های درخواست و پاسخ.

namespace ShopArchitecture.Presentation.Controllers;

// این ویژگی‌ها کلاس را به عنوان کنترلر API معرفی می‌کنند و مسیر پایه را می‌سازند.
[ApiController]
[Route("api/[controller]")]
// این کنترلر درخواست‌های مربوط به محصولات را دریافت و پاسخ مناسب HTTP را برمی‌گرداند.
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    // این مسیر با درخواست POST برای ثبت محصول اجرا می‌شود.
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)] // پاسخ موفق، محصول ساخته‌شده را دارد.
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // اگر قوانین محصول نقض شوند، پاسخ خطای درخواست می‌دهیم.
    public async Task<ActionResult<ProductResponse>> Create(
        CreateProductRequest request, // اطلاعات محصول از بدنه درخواست دریافت می‌شود.
        CancellationToken cancellationToken) // برای لغو عملیات در صورت قطع درخواست.
    {
        try
        {
            // اجرای سناریوی ثبت را به Application می‌سپاریم.
            var product = await productService.CreateAsync(request, cancellationToken);

            // پاسخ ۲۰۱ می‌دهیم و آدرس دریافت محصول ساخته‌شده را هم اعلام می‌کنیم.
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (ArgumentException exception)
        {
            // خطای ناشی از نامعتبر بودن اطلاعات را به پاسخ ۴۰۰ تبدیل می‌کنیم.
            return BadRequest(new { message = exception.Message });
        }
    }

    // این مسیر با شناسه محصول، جزئیات همان محصول را دریافت می‌کند.
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)] // محصول پیدا شده با پاسخ ۲۰۰ برمی‌گردد.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // اگر محصول وجود نداشته باشد، پاسخ ۴۰۴ می‌دهیم.
    public async Task<ActionResult<ProductResponse>> GetById(
        Guid id, // شناسه‌ای که از مسیر آدرس دریافت می‌شود.
        CancellationToken cancellationToken)
    {
        // درخواست دریافت محصول را به سرویس می‌سپاریم.
        var product = await productService.GetByIdAsync(id, cancellationToken);

        // اگر نتیجه null بود ۴۰۴ و در غیر این صورت ۲۰۰ برمی‌گردانیم.
        return product is null ? NotFound() : Ok(product);
    }

    // این مسیر با درخواست GET فهرست محصولات را برمی‌گرداند.
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(
        CancellationToken cancellationToken) =>
        // دریافت فهرست را به سرویس می‌سپاریم و نتیجه را با پاسخ ۲۰۰ برمی‌گردانیم.
        Ok(await productService.GetAllAsync(cancellationToken));

    // این مسیر با درخواست PUT و شناسه محصول، اطلاعات آن را ویرایش می‌کند.
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)] // پاسخ موفق شامل اطلاعات جدید محصول است.
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // اطلاعات نامعتبر با پاسخ ۴۰۰ اعلام می‌شوند.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // شناسه ناموجود با پاسخ ۴۰۴ اعلام می‌شود.
    public async Task<ActionResult<ProductResponse>> Update(
        Guid id, // شناسه محصولی که باید ویرایش شود.
        UpdateProductRequest request, // اطلاعات جدید محصول.
        CancellationToken cancellationToken)
    {
        try
        {
            // اجرای سناریوی ویرایش را به Application می‌سپاریم.
            var product = await productService.UpdateAsync(id, request, cancellationToken);

            // اگر محصول پیدا نشد ۴۰۴ و اگر پیدا شد ۲۰۰ برمی‌گردانیم.
            return product is null ? NotFound() : Ok(product);
        }
        catch (ArgumentException exception)
        {
            // خطای قوانین محصول را به پاسخ ۴۰۰ تبدیل می‌کنیم.
            return BadRequest(new { message = exception.Message });
        }
    }

    // این مسیر با درخواست DELETE محصول را حذف می‌کند.
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)] // حذف موفق بدون بدنه پاسخ اعلام می‌شود.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // اگر محصول وجود نداشته باشد پاسخ ۴۰۴ می‌دهیم.
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        // عملیات حذف را به سرویس می‌سپاریم.
        var deleted = await productService.DeleteAsync(id, cancellationToken);

        // اگر حذف انجام شده باشد ۲۰۴ و در غیر این صورت ۴۰۴ برمی‌گردانیم.
        return deleted ? NoContent() : NotFound();
    }

    // این مسیر با درخواست POST تعداد مشخصی به موجودی محصول اضافه می‌کند.
    [HttpPost("{id:guid}/inventory/increase")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)] // پاسخ موفق شامل موجودی جدید است.
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // مقدار افزایش نامعتبر با پاسخ ۴۰۰ اعلام می‌شود.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // اگر محصول پیدا نشود پاسخ ۴۰۴ می‌دهیم.
    public async Task<ActionResult<ProductResponse>> IncreaseStock(
        Guid id, // شناسه محصولی که موجودی آن باید افزایش یابد.
        AdjustStockRequest request, // تعداد واحدهایی که باید اضافه شوند.
        CancellationToken cancellationToken)
    {
        try
        {
            // اجرای سناریوی افزایش موجودی را به Application می‌سپاریم.
            var product = await productService.IncreaseStockAsync(id, request.Quantity, cancellationToken);

            // اگر محصول پیدا نشد ۴۰۴ و در غیر این صورت اطلاعات جدید را با ۲۰۰ برمی‌گردانیم.
            return product is null ? NotFound() : Ok(product);
        }
        catch (ArgumentException exception)
        {
            // خطای مقدار نامعتبر را به پاسخ ۴۰۰ تبدیل می‌کنیم.
            return BadRequest(new { message = exception.Message });
        }
    }

    // این مسیر با درخواست POST تعداد مشخصی از موجودی محصول کم می‌کند.
    [HttpPost("{id:guid}/inventory/decrease")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)] // پاسخ موفق شامل موجودی جدید است.
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // مقدار نامعتبر یا موجودی ناکافی با پاسخ ۴۰۰ اعلام می‌شود.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // اگر محصول پیدا نشود پاسخ ۴۰۴ می‌دهیم.
    public async Task<ActionResult<ProductResponse>> DecreaseStock(
        Guid id, // شناسه محصولی که موجودی آن باید کاهش یابد.
        AdjustStockRequest request, // تعداد واحدهایی که باید کم شوند.
        CancellationToken cancellationToken)
    {
        try
        {
            // اجرای سناریوی کاهش موجودی را به Application می‌سپاریم.
            var product = await productService.DecreaseStockAsync(id, request.Quantity, cancellationToken);

            // اگر محصول پیدا نشد ۴۰۴ و در غیر این صورت اطلاعات جدید را با ۲۰۰ برمی‌گردانیم.
            return product is null ? NotFound() : Ok(product);
        }
        catch (ArgumentException exception)
        {
            // خطای مقدار نامعتبر را به پاسخ ۴۰۰ تبدیل می‌کنیم.
            return BadRequest(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            // اگر موجودی کافی نباشد، پیام قانون کسب‌وکار را با پاسخ ۴۰۰ برمی‌گردانیم.
            return BadRequest(new { message = exception.Message });
        }
    }
}
