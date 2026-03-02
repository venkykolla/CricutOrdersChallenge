using AutoBogus;
using Cricut.Orders.Api.Mappings;
using Cricut.Orders.Domain.Models;
using FluentAssertions;

namespace Cricut.Orders.Tests.Cricut.Orders.Api.Mappings
{
    [TestClass]
    public class ToViewModelMappingsTests
    {
        [TestMethod]
        public void Order_ToViewModel_MapsCorrectly()
        {
            var domainModel = new AutoFaker<Order>()
                .Generate();

            var viewModel = domainModel.ToViewModel();
            viewModel.Should().BeEquivalentTo(domainModel, opts =>
                opts.Excluding(x => x.OrderItems));

            viewModel.OrderItems.Length.Should().Be(domainModel.OrderItems.Length);
            for (var i = 0; i < viewModel.OrderItems.Length; i++)
            {
                viewModel.OrderItems[i].Should().BeEquivalentTo(domainModel.OrderItems[i], opts =>
                    opts.Excluding(x => x.Total));
            }
        }

        [TestMethod]
        public void Orders_ToCustomerOrdersViewModel_MapsCorrectly()
        {
            var customer = new AutoFaker<Customer>().Generate();
            var orders = new AutoFaker<Order>()
                .RuleFor(o => o.Customer, customer)
                .Generate(3);

            var viewModel = orders.ToCustomerOrdersViewModel();

            viewModel.Customer.Should().BeEquivalentTo(customer);
            viewModel.Orders.Should().HaveCount(3);
            
            var ordersList = viewModel.Orders.ToList();
            for (var i = 0; i < orders.Count; i++)
            {
                ordersList[i].Id.Should().Be(orders[i].Id ?? 0);
                ordersList[i].Total.Should().Be(orders[i].Total);
                ordersList[i].OrderItems.Length.Should().Be(orders[i].OrderItems.Length);
            }
        }

        [TestMethod]
        public void Orders_ToOrderSummaryViewModel_MapsCorrectly()
        {
            var order = new AutoFaker<Order>()
                .Generate();
            var viewModel = order.ToViewModel();
            viewModel.Id.Should().Be(order.Id ?? 0);
            viewModel.Total.Should().Be(order.Total);
            viewModel.OrderItems.Length.Should().Be(order.OrderItems.Length);
        }
    }
}
