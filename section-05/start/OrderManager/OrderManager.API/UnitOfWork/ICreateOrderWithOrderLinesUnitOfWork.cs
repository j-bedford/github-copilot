using OrderManager.API.Entities;

namespace OrderManager.API.UnitOfWork;

public interface ICreateOrderWithOrderLinesUnitOfWork
{
	Task<Order> ExecuteAsync(Order order, List<OrderLine> orderLines, CancellationToken cancellationToken = default);
}
