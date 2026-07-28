using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Services;

public class DiscountService(OrderManagerDbContext dbContext) : IDiscountService
{
    private readonly OrderManagerDbContext _dbContext = dbContext;

    public async Task<bool> ApplyDiscountAsync(int orderId, decimal discountPercentage)
    {
        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found.");

        var discountAmount = order.OrderTotal * (discountPercentage / 100);
        order.OrderTotal -= discountAmount;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    public Order ApplyDiscount(Order order, decimal discountPercentage)
    {
        var discountAmount = order.OrderTotal * (discountPercentage / 100);
        order.OrderTotal -= discountAmount;
        return order;
    }
}
