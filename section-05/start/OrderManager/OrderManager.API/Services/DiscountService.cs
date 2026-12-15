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
    /// <param name="discountPercentage">The discount percentage to apply.</param>
    /// <returns><see langword="true"/> when the discount is applied and saved.</returns>
    /// <exception cref="Exception">The order does not exist.</exception>
    public async Task<bool> ApplyDiscountAsync(int orderId, decimal discountPercentage)
    {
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
    /// <param name="discountPercentage">The discount percentage to apply.</param>
    /// <returns>The discounted order.</returns>
    public Order ApplyDiscount(Order order, decimal discountPercentage)
    {
        var discountAmount = order.OrderTotal * (discountPercentage / 100);
        order.OrderTotal -= discountAmount;
        return order;
    }
}
