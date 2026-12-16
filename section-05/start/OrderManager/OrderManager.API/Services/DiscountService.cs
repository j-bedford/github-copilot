using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Services;

/// <summary>
/// Applies percentage-based discounts to orders.
/// </summary>
public class DiscountService(OrderManagerDbContext dbContext) : IDiscountService
{
    private readonly OrderManagerDbContext _dbContext = dbContext;

    /// <summary>
    /// Applies a percentage discount to a persisted order and saves the updated total.
    /// </summary>
    /// <param name="orderId">The identifier of the order to discount.</param>
    /// <param name="discountPercentage">The discount percentage to apply, from 0 through 100.</param>
    /// <returns><see langword="true"/> when the discount is applied and saved.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="discountPercentage"/> is outside the range 0 through 100.</exception>
    /// <exception cref="Exception">The order does not exist.</exception>
    public async Task<bool> ApplyDiscountAsync(int orderId, decimal discountPercentage)
    {
        ValidateDiscountPercentage(discountPercentage);

        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found.");

        var discountAmount = order.OrderTotal * (discountPercentage / 100);
        order.OrderTotal -= discountAmount;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Applies a percentage discount to an order without persisting the change.
    /// </summary>
    /// <param name="order">The order to discount.</param>
    /// <param name="discountPercentage">The discount percentage to apply, from 0 through 100.</param>
    /// <returns>The discounted order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="order"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="discountPercentage"/> is outside the range 0 through 100.</exception>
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
        if (discountPercentage is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountPercentage),
                discountPercentage,
                "Discount percentage must be between 0 and 100.");
        }
    }
}
