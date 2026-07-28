using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.UnitOfWork;

public class CreateOrderWithOrderLinesUnitOfWork(OrderManagerDbContext dbContext) : ICreateOrderWithOrderLinesUnitOfWork
{
    public async Task<Order> ExecuteAsync(Order order, List<OrderLine> orderLines)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        foreach (var orderLine in orderLines)
        {
            orderLine.OrderId = order.Id;
        }

        dbContext.OrderLines.AddRange(orderLines);
        await dbContext.SaveChangesAsync();

        await transaction.CommitAsync();

        return order;
    }
}
