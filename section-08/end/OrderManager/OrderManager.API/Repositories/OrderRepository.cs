using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public class OrderRepository(OrderManagerDbContext dbContext) : IOrderRepository
{
    private readonly OrderManagerDbContext _dbContext = dbContext; 

    public async Task<IEnumerable<Order>> GetOrdersAsync(bool includeOrderLines)
    {
        var query = _dbContext.Orders.AsNoTracking();

        return includeOrderLines
            ? await query.Include(o => o.OrderLines).AsSplitQuery().ToListAsync()
            : await query.ToListAsync();
    }

    public async Task<Order?> GetOrderAsync(int orderId)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public void AddOrder(Order order)
    {
        _dbContext.Orders.Add(order);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync() >= 0;
    }
}
