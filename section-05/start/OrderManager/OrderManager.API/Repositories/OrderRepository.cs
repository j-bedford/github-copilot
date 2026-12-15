using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public class OrderRepository(OrderManagerDbContext dbContext) : IOrderRepository
{
	private readonly OrderManagerDbContext _dbContext = dbContext;

	public async Task<IEnumerable<Order>> GetOrdersAsync(bool includeOrderLines = false)
	{
		return includeOrderLines
			? await _dbContext.Orders.Include(order => order.OrderLines).ToListAsync()
			: await _dbContext.Orders.ToListAsync();
	}

	public async Task<Order?> GetOrderAsync(int orderId)
	{
		return await _dbContext.Orders
			.FirstOrDefaultAsync(order => order.Id == orderId);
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
