using OrderManager.API.Entities;

namespace OrderManager.API.Repositories;

public interface IOrderLineRepository : IGenericRepository<OrderLine>
{
    Task<IEnumerable<OrderLine>> GetOrderLinesAsync(int orderId);
    Task<OrderLine?> GetOrderLineAsync(int orderId, int orderLineId);
}
