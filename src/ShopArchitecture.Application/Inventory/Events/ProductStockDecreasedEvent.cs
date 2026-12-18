using ShopArchitecture.Application.Messaging;

namespace ShopArchitecture.Application.Inventory.Events;

// این پیام اعلام می‌کند که موجودی یک محصول کاهش پیدا کرده است.
// پیام فقط اطلاعات لازم را حمل می‌کند و خودش عملیاتی روی محصول انجام نمی‌دهد.
public sealed record ProductStockDecreasedEvent(
    Guid ProductId,
    string ProductName,
    int Quantity,
    int PreviousStock,
    int CurrentStock,
    DateTime OccurredAtUtc) : IIntegrationEvent
{
    // این مسیر مشخص می‌کند پیام کاهش موجودی به کدام صف هدایت شود.
    public string RoutingKey => "product.stock-decreased";
}
