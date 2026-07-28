using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public class OrderLineRepository(OrderManagerDbContext dbContext) : GenericRepository<OrderLine>(dbContext), IOrderLineRepository
{
    public async Task<IEnumerable<OrderLine>> GetOrderLinesAsync(int orderId)
    {
        return await DbContext.OrderLines
            .Include(ol => ol.Product)
            .Where(ol => ol.OrderId == orderId)
            .ToListAsync();
    }

    public async Task<OrderLine?> GetOrderLineAsync(int orderId, int orderLineId)
    {
        return await DbContext.OrderLines
            .Include(ol => ol.Product)
            .FirstOrDefaultAsync(ol => ol.OrderId == orderId && ol.Id == orderLineId);
    }
}
