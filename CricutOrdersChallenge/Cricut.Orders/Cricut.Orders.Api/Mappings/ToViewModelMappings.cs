using Cricut.Orders.Api.ViewModels;
using Cricut.Orders.Domain.Models;

namespace Cricut.Orders.Api.Mappings
{
    public static class ToViewModelMappings
    {
        public static OrderViewModel ToViewModel(this Order domainModel)
        {
            return new OrderViewModel
            {
                Id = domainModel.Id ?? 0,
                Customer = domainModel.Customer.ToViewModel(),
                OrderItems = domainModel.OrderItems.ToViewModel(),
                Total = domainModel.Total
            };
        }

        //Added to make get orders by customer id response payload better.
        public static CustomerOrdersViewModel ToCustomerOrdersViewModel(this IEnumerable<Order> orders)
        {
            var ordersList = orders.ToList();
            var customer = ordersList.FirstOrDefault()?.Customer;
            
            return new CustomerOrdersViewModel
            {
                Customer = customer?.ToViewModel() ?? new CustomerViewModel(),
                Orders = ordersList.Select(order => order.ToOrderSummaryViewModel()).ToArray()
            };
        }

        private static OrderSummaryViewModel ToOrderSummaryViewModel(this Order order)
        {
            return new OrderSummaryViewModel
            {
                Id = order.Id ?? 0,
                Total = order.Total,
                OrderItems = order.OrderItems.ToViewModel()
            };
        }

        private static CustomerViewModel ToViewModel(this Customer domainModel)
        {
            return new CustomerViewModel
            {
                Id = domainModel.Id,
                Address = domainModel.Address,
                Email = domainModel.Email,
                Name = domainModel.Name,
            };
        }

        private static OrderItemViewModel[] ToViewModel(this IEnumerable<OrderItem> domainModels) =>
            domainModels.Select(vm => vm.ToViewModel()).ToArray();

        private static OrderItemViewModel ToViewModel(this OrderItem domainModel)
        {
            return new OrderItemViewModel
            {
                Product = domainModel.Product.ToViewModel(),
                Quantity = domainModel.Quantity
            };
        }

        private static ProductViewModel ToViewModel(this Product domainModel)
        {
            return new ProductViewModel
            {
                Id = domainModel.Id,
                Name = domainModel.Name,
                Price = domainModel.Price,
            };
        }
    }
}
