using Microsoft.AspNetCore.Mvc; // برای تعریف مسیرهای وب و تولید پاسخ‌های HTTP.
using ShopArchitecture.Application.Dynamics365; // برای استفاده از شبیه‌ساز و مدل‌های نتیجه آن.

namespace ShopArchitecture.Presentation.Controllers;

// این کنترلر فقط برای آزمایش پلاگین شبیه‌سازی‌شده ساخته شده است.
// این مسیرها یک نمونه آموزشی هستند و به سامانه واقعی Dynamics متصل نیستند.
[ApiController]
[Route("api/dynamics-simulation")]
public sealed class DynamicsPluginSimulationController(
    IDynamicsPluginSimulator pluginSimulator) : ControllerBase
{
    // این مسیر، رویداد ایجاد سفارش را به پلاگین شبیه‌سازی‌شده می‌فرستد.
    [HttpPost("orders/validate")]
    [ProducesResponseType(typeof(SimulatedPluginExecutionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(SimulatedPluginExecutionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(SimulatedPluginExecutionResult), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SimulatedPluginExecutionResult>> ValidateOrder(
        ValidateOrderRequest request,
        CancellationToken cancellationToken)
    {
        // شناسه محصول و تعداد سفارش را به شبیه‌ساز می‌دهیم تا رویداد را اجرا کند.
        var result = await pluginSimulator.ValidateOrderAsync(
            request.ProductId,
            request.Quantity,
            cancellationToken);

        // نبودن محصول را با پاسخ ۴۰۴ اعلام می‌کنیم.
        if (result.ErrorCode == "ProductNotFound")
            return NotFound(result);

        // سایر خطاهای اعتبارسنجی با پاسخ ۴۰۰ برمی‌گردند.
        if (!result.IsSuccess)
            return BadRequest(result);

        // اگر اعتبارسنجی موفق باشد، نتیجه با پاسخ ۲۰۰ برمی‌گردد.
        return Ok(result);
    }
}

// اطلاعات لازم برای شبیه‌سازی رویداد ثبت سفارش که از بدنه درخواست دریافت می‌شود.
public sealed record ValidateOrderRequest(Guid ProductId, int Quantity);
