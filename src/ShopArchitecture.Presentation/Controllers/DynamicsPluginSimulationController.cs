using Microsoft.AspNetCore.Mvc;
using ShopArchitecture.Application.Dynamics365;

namespace ShopArchitecture.Presentation.Controllers;

// این کنترلر فقط برای آزمایش پلاگین شبیه‌سازی‌شده ساخته شده است.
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

        return Ok(result);
    }
}

// اطلاعات لازم برای شبیه‌سازی رویداد ثبت سفارش.
public sealed record ValidateOrderRequest(Guid ProductId, int Quantity);
