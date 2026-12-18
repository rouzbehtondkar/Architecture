using Microsoft.AspNetCore.Mvc; // ابزارهای ساخت کنترلر و پاسخ‌های درخواست‌های وب.
using ShopArchitecture.Application.Inventory; // برای استفاده از سرویس و مدل‌های مدیریت موجودی.

namespace ShopArchitecture.Presentation.Controllers;

// این کنترلر فقط درخواست‌های مربوط به موجودی محصولات را دریافت می‌کند.
// مسیرها زیر آدرس هر محصول قرار گرفته‌اند تا مشخص باشد موجودی کدام محصول تغییر می‌کند.
[ApiController]
[Route("api/products/{productId:guid}/inventory")]
public sealed class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    // این مسیر با درخواست POST تعداد مشخصی به موجودی محصول اضافه می‌کند.
    [HttpPost("increase")]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status200OK)] // پاسخ موفق شامل موجودی جدید است.
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // مقدار افزایش نامعتبر با پاسخ ۴۰۰ اعلام می‌شود.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // اگر محصول پیدا نشود پاسخ ۴۰۴ می‌دهیم.
    public async Task<ActionResult<InventoryResponse>> IncreaseStock(
        Guid productId, // شناسه محصول از مسیر آدرس دریافت می‌شود.
        AdjustStockRequest request, // تعداد واحدهایی که باید اضافه شوند.
        CancellationToken cancellationToken)
    {
        try
        {
            // اجرای سناریوی افزایش موجودی را به سرویس موجودی می‌سپاریم.
            var result = await inventoryService.IncreaseStockAsync(
                productId, request.Quantity, cancellationToken);

            // اگر محصول پیدا نشد ۴۰۴ و در غیر این صورت اطلاعات موجودی را برمی‌گردانیم.
            return result is null ? NotFound() : Ok(result);
        }
        catch (ArgumentException exception)
        {
            // خطای مقدار نامعتبر را به پاسخ ۴۰۰ تبدیل می‌کنیم.
            return BadRequest(new { message = exception.Message });
        }
    }

    // این مسیر با درخواست POST تعداد مشخصی از موجودی محصول کم می‌کند.
    [HttpPost("decrease")]
    [ProducesResponseType(typeof(InventoryResponse), StatusCodes.Status200OK)] // پاسخ موفق شامل موجودی جدید است.
    [ProducesResponseType(StatusCodes.Status400BadRequest)] // مقدار نامعتبر یا موجودی ناکافی با پاسخ ۴۰۰ اعلام می‌شود.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // اگر محصول پیدا نشود پاسخ ۴۰۴ می‌دهیم.
    public async Task<ActionResult<InventoryResponse>> DecreaseStock(
        Guid productId, // شناسه محصول از مسیر آدرس دریافت می‌شود.
        AdjustStockRequest request, // تعداد واحدهایی که باید کم شوند.
        CancellationToken cancellationToken)
    {
        try
        {
            // اجرای سناریوی کاهش موجودی را به سرویس موجودی می‌سپاریم.
            var result = await inventoryService.DecreaseStockAsync(
                productId, request.Quantity, cancellationToken);

            // اگر محصول پیدا نشد ۴۰۴ و در غیر این صورت اطلاعات موجودی را برمی‌گردانیم.
            return result is null ? NotFound() : Ok(result);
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
