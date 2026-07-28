using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Services;

/// <summary>
/// Provides operations for applying discounts to orders.
/// </summary>
/// <param name="dbContext">The database context used to retrieve and persist orders.</param>
public class DiscountService(OrderManagerDbContext dbContext) : IDiscountService
{
    private readonly OrderManagerDbContext _dbContext = dbContext;

    /// <summary>
    /// Applies a percentage discount to an order persisted in the database.
    /// </summary>
    /// <param name="orderId">The identifier of the order to discount.</param>
    /// <param name="discountPercentage">The discount percentage to apply.</param>
    /// <returns><see langword="true" /> when the discount is applied successfully.</returns>
    /// <exception cref="Exception">Thrown when the order cannot be found.</exception>
    public async Task<bool> ApplyDiscountAsync(int orderId, decimal discountPercentage)
    {
        if (orderId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderId), "Order id must be greater than zero.");
        }

        ValidateDiscountPercentage(discountPercentage);

        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found.");

        var discountAmount = order.OrderTotal * (discountPercentage / 100);
        order.OrderTotal -= discountAmount;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Applies a percentage discount to the provided order instance.
    /// </summary>
    /// <param name="order">The order to discount.</param>
    /// <param name="discountPercentage">The discount percentage to apply.</param>
    /// <returns>The updated order with the discount applied.</returns>
    public Order ApplyDiscount(Order order, decimal discountPercentage)
    {
        ArgumentNullException.ThrowIfNull(order);
        ValidateDiscountPercentage(discountPercentage);

        var discountAmount = order.OrderTotal * (discountPercentage / 100);
        order.OrderTotal -= discountAmount;
        return order;
    }

    private static void ValidateDiscountPercentage(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(discountPercentage), "Discount percentage must be between 0 and 100.");
        }
    }
}
