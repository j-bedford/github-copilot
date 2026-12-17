using OrderManager.API.Entities;
using OrderManager.API.Models;

namespace OrderManager.API.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<OrderDto>> GetOrdersAsync(bool includeOrderLines, int offset = 0, int? limit = null);
    Task<Order?> GetOrderAsync(int orderId);
    void AddOrder(Order order);
    Task<bool> SaveChangesAsync();
}
