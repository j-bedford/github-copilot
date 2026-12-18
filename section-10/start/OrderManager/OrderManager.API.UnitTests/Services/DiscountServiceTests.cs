using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Services;

namespace OrderManager.API.UnitTests.Services;

public class DiscountServiceTests
{
    [Theory]
    [InlineData(0, 80)]
    [InlineData(25, 60)]
    [InlineData(100, 0)]
    public void ApplyDiscount_ReducesOrderTotalByPercentage(int percentage, int expectedTotal)
    {
        using var context = new OrderManagerDbContext(new DbContextOptions<OrderManagerDbContext>());
        var service = new DiscountService(context);
        var order = new Order { Title = "Test order", OrderTotal = 80m };

        var result = service.ApplyDiscount(order, percentage);

        Assert.Same(order, result);
        Assert.Equal((decimal)expectedTotal, result.OrderTotal);
    }
}
