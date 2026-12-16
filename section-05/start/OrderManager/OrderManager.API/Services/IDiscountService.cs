using OrderManager.API.Entities;

namespace OrderManager.API.Services;

public interface IDiscountService
{
    /// <summary>
    /// Applies and persists a discount percentage between 0 and 100 to an order.
    /// </summary>
    Task<bool> ApplyDiscountAsync(int orderId, decimal discountPercentage);

    /// <summary>
    /// Applies a discount percentage between 0 and 100 to an order without persisting it.
    /// </summary>
    Order ApplyDiscount(Order order, decimal discountPercentage);
}
