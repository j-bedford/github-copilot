using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Services;

namespace OrderManager.API.UnitTests.Services;

public class DiscountServiceTests
{
    [Fact]
    public async Task ApplyDiscountAsync_WhenOrderExists_AppliesDiscountAndPersists()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Orders.Add(new Order
        {
            Id = 1,
            Title = "Test order",
            OrderTotal = 200m
        });
        await dbContext.SaveChangesAsync();

        var sut = new DiscountService(dbContext);

        var result = await sut.ApplyDiscountAsync(1, 25m);

        Assert.True(result);

        var updatedOrder = await dbContext.Orders.SingleAsync(o => o.Id == 1);
        Assert.Equal(150m, updatedOrder.OrderTotal);
    }

    [Fact]
    public async Task ApplyDiscountAsync_WhenDiscountIsZero_LeavesTotalUnchanged()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Orders.Add(new Order
        {
            Id = 2,
            Title = "No discount order",
            OrderTotal = 80m
        });
        await dbContext.SaveChangesAsync();

        var sut = new DiscountService(dbContext);

        var result = await sut.ApplyDiscountAsync(2, 0m);

        Assert.True(result);

        var updatedOrder = await dbContext.Orders.SingleAsync(o => o.Id == 2);
        Assert.Equal(80m, updatedOrder.OrderTotal);
    }

    [Fact]
    public async Task ApplyDiscountAsync_WhenOrderDoesNotExist_ThrowsException()
    {
        await using var dbContext = CreateDbContext();
        var sut = new DiscountService(dbContext);

        var ex = await Assert.ThrowsAsync<Exception>(() => sut.ApplyDiscountAsync(999, 10m));

        Assert.Equal("Order not found.", ex.Message);
    }

    [Fact]
    public async Task ApplyDiscountAsync_WhenOrderIdIsInvalid_ThrowsArgumentOutOfRangeException()
    {
        await using var dbContext = CreateDbContext();
        var sut = new DiscountService(dbContext);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => sut.ApplyDiscountAsync(0, 10m));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task ApplyDiscountAsync_WhenDiscountIsOutOfRange_ThrowsArgumentOutOfRangeException(decimal discountPercentage)
    {
        await using var dbContext = CreateDbContext();
        dbContext.Orders.Add(new Order
        {
            Id = 3,
            Title = "Invalid discount order",
            OrderTotal = 100m
        });
        await dbContext.SaveChangesAsync();

        var sut = new DiscountService(dbContext);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => sut.ApplyDiscountAsync(3, discountPercentage));
    }

    [Fact]
    public void ApplyDiscount_WhenOrderIsValid_AppliesDiscount()
    {
        using var dbContext = CreateDbContext();
        var sut = new DiscountService(dbContext);

        var order = new Order
        {
            Id = 4,
            Title = "Synchronous discount order",
            OrderTotal = 50m
        };

        var result = sut.ApplyDiscount(order, 10m);

        Assert.Same(order, result);
        Assert.Equal(45m, result.OrderTotal);
    }

    [Fact]
    public void ApplyDiscount_WhenDiscountIsZero_LeavesTotalUnchanged()
    {
        using var dbContext = CreateDbContext();
        var sut = new DiscountService(dbContext);

        var order = new Order
        {
            Id = 5,
            Title = "Zero discount sync order",
            OrderTotal = 75m
        };

        var result = sut.ApplyDiscount(order, 0m);

        Assert.Equal(75m, result.OrderTotal);
    }

    [Fact]
    public void ApplyDiscount_WhenOrderIsNull_ThrowsArgumentNullException()
    {
        using var dbContext = CreateDbContext();
        var sut = new DiscountService(dbContext);

        Assert.Throws<ArgumentNullException>(() => sut.ApplyDiscount(null!, 5m));
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(120)]
    public void ApplyDiscount_WhenDiscountIsOutOfRange_ThrowsArgumentOutOfRangeException(decimal discountPercentage)
    {
        using var dbContext = CreateDbContext();
        var sut = new DiscountService(dbContext);

        var order = new Order
        {
            Id = 6,
            Title = "Invalid discount sync order",
            OrderTotal = 60m
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => sut.ApplyDiscount(order, discountPercentage));
    }

    private static OrderManagerDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<OrderManagerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new OrderManagerDbContext(options);
    }
}
