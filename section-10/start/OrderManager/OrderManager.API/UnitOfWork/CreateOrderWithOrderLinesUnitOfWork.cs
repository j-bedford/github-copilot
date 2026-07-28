using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.UnitOfWork;

public class CreateOrderWithOrderLinesUnitOfWork(OrderManagerDbContext dbContext) : ICreateOrderWithOrderLinesUnitOfWork
{
    public async Task<Order> ExecuteAsync(Order order, List<OrderLine> orderLines)
    {
        foreach (var orderLine in orderLines)
        {
            order.OrderLines.Add(orderLine);
        }

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        return order;
    }
}
