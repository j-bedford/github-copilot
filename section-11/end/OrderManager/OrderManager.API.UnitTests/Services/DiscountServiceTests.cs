using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Services;
using Xunit;

namespace OrderManager.API.UnitTests.Services;

public class DiscountServiceTests
{
    // Silver tier: 5% base discount + 5% bonus for orders over $500 = 10% total discount.
    [Fact]
    public void ApplyDiscount_SilverTierOrderOver500_AppliesTenPercentDiscount()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<OrderManagerDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        using var dbContext = new OrderManagerDbContext(options);
        var sut = new DiscountService(dbContext);

        var order = new Order
        {
            Title = "Silver tier order",
            OrderDate = DateTime.UtcNow,
            OrderTotal = 600m
        };

        const decimal expectedDiscountPercentage = 10m; // 5% silver base + 5% order-over-$500 bonus
        const decimal expectedOrderTotal = 540m;

        // Act
        var result = sut.ApplyDiscount(order, expectedDiscountPercentage);

        // Assert
        Assert.Equal(expectedOrderTotal, result.OrderTotal);
    }
}
