namespace Cricut.Orders.Api.ViewModels
{
    public record CustomerOrdersViewModel
    {
        public CustomerViewModel Customer { get; init; } = new CustomerViewModel();
        public IEnumerable<OrderSummaryViewModel> Orders { get; init; } = Enumerable.Empty<OrderSummaryViewModel>();
    }
}
