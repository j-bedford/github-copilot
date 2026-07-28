using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetOrdersAsync(bool includeOrderLines);
    Task<Order?> GetOrderAsync(int orderId);
    void AddOrder(Order order);
    Task<bool> SaveChangesAsync();
}
