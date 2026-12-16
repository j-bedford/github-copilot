using System.Globalization;
using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Services;
using Xunit;

namespace OrderManager.API.UnitTests;

public class DiscountServiceTests
{
	[Fact]
	public void ApplyDiscount_ValidPercentage_UpdatesAndReturnsSameOrder()
	{
		// Arrange
		var order = CreateOrder(orderTotal: 200m);
		using var dbContext = CreateDbContext();
		var service = new DiscountService(dbContext);

		// Act
		var result = service.ApplyDiscount(order, 25m);

		// Assert
		Assert.Same(order, result);
		Assert.Equal(150m, result.OrderTotal);
	}

	[Fact]
	public void ApplyDiscount_ZeroDiscount_LeavesOrderTotalUnchanged()
	{
		// Arrange
		var order = CreateOrder(orderTotal: 123.45m);
		using var dbContext = CreateDbContext();
		var service = new DiscountService(dbContext);

		// Act
		var result = service.ApplyDiscount(order, 0m);

		// Assert
		Assert.Equal(123.45m, result.OrderTotal);
	}

	[Fact]
	public void ApplyDiscount_FullDiscount_ReducesOrderTotalToZero()
	{
		// Arrange
		var order = CreateOrder(orderTotal: 250m);
		using var dbContext = CreateDbContext();
		var service = new DiscountService(dbContext);

		// Act
		var result = service.ApplyDiscount(order, 100m);

		// Assert
		Assert.Equal(0m, result.OrderTotal);
	}

	[Fact]
	public void ApplyDiscount_FractionalPercentage_AppliesPreciseDiscount()
	{
		// Arrange
		var order = CreateOrder(orderTotal: 80m);
		using var dbContext = CreateDbContext();
		var service = new DiscountService(dbContext);

		// Act
		var result = service.ApplyDiscount(order, 12.5m);

		// Assert
		Assert.Equal(70m, result.OrderTotal);
	}

	[Theory]
	[InlineData("-0.01")]
	[InlineData("-25")]
	[InlineData("100.01")]
	[InlineData("150")]
	public void ApplyDiscount_InvalidPercentage_ThrowsWithoutChangingOrder(string percentage)
	{
		// Arrange
		var order = CreateOrder(orderTotal: 100m);
		using var dbContext = CreateDbContext();
		var service = new DiscountService(dbContext);
		var discountPercentage = decimal.Parse(percentage, CultureInfo.InvariantCulture);

		// Act
		var exception = Assert.Throws<ArgumentOutOfRangeException>(
			() => service.ApplyDiscount(order, discountPercentage));

		// Assert
		Assert.Equal("discountPercentage", exception.ParamName);
		Assert.Equal(100m, order.OrderTotal);
	}

	[Fact]
	public void ApplyDiscount_NullOrder_ThrowsArgumentNullException()
	{
		// Arrange
		using var dbContext = CreateDbContext();
		var service = new DiscountService(dbContext);

		// Act
		var exception = Assert.Throws<ArgumentNullException>(
			() => service.ApplyDiscount(null!, 25m));

		// Assert
		Assert.Equal("order", exception.ParamName);
	}

	[Fact]
	public async Task ApplyDiscountAsync_ExistingOrder_UpdatesAndPersistsDiscount()
	{
		// Arrange
		await using var dbContext = CreateDbContext();
		var order = CreateOrder(id: 42, orderTotal: 200m);
		dbContext.Orders.Add(order);
		await dbContext.SaveChangesAsync();
		var service = new DiscountService(dbContext);

		// Act
		var result = await service.ApplyDiscountAsync(order.Id, 25m);

		// Assert
		Assert.True(result);
		await dbContext.Entry(order).ReloadAsync();
		Assert.Equal(150m, order.OrderTotal);
	}

	[Fact]
	public async Task ApplyDiscountAsync_ZeroDiscount_PersistsUnchangedOrderTotal()
	{
		// Arrange
		await using var dbContext = CreateDbContext();
		var order = CreateOrder(id: 43, orderTotal: 99.99m);
		dbContext.Orders.Add(order);
		await dbContext.SaveChangesAsync();
		var service = new DiscountService(dbContext);

		// Act
		var result = await service.ApplyDiscountAsync(order.Id, 0m);

		// Assert
		Assert.True(result);
		await dbContext.Entry(order).ReloadAsync();
		Assert.Equal(99.99m, order.OrderTotal);
	}

	[Theory]
	[InlineData("-1")]
	[InlineData("101")]
	public async Task ApplyDiscountAsync_InvalidPercentage_ThrowsWithoutChangingPersistedOrder(
		string percentage)
	{
		// Arrange
		await using var dbContext = CreateDbContext();
		var order = CreateOrder(id: 44, orderTotal: 120m);
		dbContext.Orders.Add(order);
		await dbContext.SaveChangesAsync();
		var service = new DiscountService(dbContext);
		var discountPercentage = decimal.Parse(percentage, CultureInfo.InvariantCulture);

		// Act
		var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
			() => service.ApplyDiscountAsync(order.Id, discountPercentage));

		// Assert
		Assert.Equal("discountPercentage", exception.ParamName);
		await dbContext.Entry(order).ReloadAsync();
		Assert.Equal(120m, order.OrderTotal);
	}

	[Fact]
	public async Task ApplyDiscountAsync_OrderDoesNotExist_ThrowsException()
	{
		// Arrange
		await using var dbContext = CreateDbContext();
		var service = new DiscountService(dbContext);

		// Act
		var exception = await Assert.ThrowsAsync<Exception>(
			() => service.ApplyDiscountAsync(999999, 10m));

		// Assert
		Assert.Equal("Order not found.", exception.Message);
	}

	private static OrderManagerDbContext CreateDbContext()
	{
		var options = new DbContextOptionsBuilder<OrderManagerDbContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;

		return new OrderManagerDbContext(options);
	}

	private static Order CreateOrder(int id = 1, decimal orderTotal = 100m)
	{
		return new Order
		{
			Id = id,
			Title = "Test order",
			OrderTotal = orderTotal,
			CustomerId = 1
		};
	}
}
