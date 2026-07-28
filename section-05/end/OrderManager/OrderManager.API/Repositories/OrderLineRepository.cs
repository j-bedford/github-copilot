using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public class OrderLineRepository(OrderManagerDbContext dbContext) : IOrderLineRepository
{
    private readonly OrderManagerDbContext _dbContext = dbContext;

    public async Task<IEnumerable<OrderLine>> GetOrderLinesAsync(int orderId)
    {
        return await _dbContext.OrderLines
            .Include(ol => ol.Product)
            .Where(ol => ol.OrderId == orderId)
            .ToListAsync();
    }

    public async Task<OrderLine?> GetOrderLineAsync(int orderId, int orderLineId)
    {
        return await _dbContext.OrderLines
            .Include(ol => ol.Product)
            .FirstOrDefaultAsync(ol => ol.OrderId == orderId && ol.Id == orderLineId);
    }

    public void AddOrderLine(OrderLine orderLine)
    {
        _dbContext.OrderLines.Add(orderLine);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync() >= 0;
    }
}
