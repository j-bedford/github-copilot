using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.UnitOfWork;

public class CreateOrderWithOrderLinesUnitOfWork(OrderManagerDbContext dbContext) : ICreateOrderWithOrderLinesUnitOfWork
{
	public async Task<Order> ExecuteAsync(
		Order order, List<OrderLine> orderLines, CancellationToken cancellationToken = default)
	{
		order.OrderLines = orderLines;
		dbContext.Orders.Add(order);
		await dbContext.SaveChangesAsync(cancellationToken);

		return order;
	}
}
