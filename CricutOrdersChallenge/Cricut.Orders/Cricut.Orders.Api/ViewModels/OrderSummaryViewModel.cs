namespace Cricut.Orders.Api.ViewModels
{
    public record OrderSummaryViewModel
    {
        public int Id { get; init; }
        public double Total { get; init; }
        public OrderItemViewModel[] OrderItems { get; init; } = Array.Empty<OrderItemViewModel>();
    }
}
