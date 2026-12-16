using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public class OrderLineRepository(OrderManagerDbContext dbContext)
	: GenericRepository<OrderLine>(dbContext), IOrderLineRepository
{
	public async Task<IEnumerable<OrderLine>> GetOrderLinesAsync(int orderId)
	{
		return await Entities
			.Include(orderLine => orderLine.Product)
			.Where(orderLine => orderLine.OrderId == orderId)
			.ToListAsync();
	}

	public async Task<OrderLine?> GetOrderLineAsync(int orderId, int orderLineId)
	{
		return await Entities
			.Include(orderLine => orderLine.Product)
			.FirstOrDefaultAsync(orderLine =>
				orderLine.OrderId == orderId && orderLine.Id == orderLineId);
	}
}
