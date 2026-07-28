using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IOrderLineRepository
{
    Task<IEnumerable<OrderLine>> GetOrderLinesAsync(int orderId);
    Task<OrderLine?> GetOrderLineAsync(int orderId, int orderLineId);
    void AddOrderLine(OrderLine orderLine);
    Task<bool> SaveChangesAsync();
}
