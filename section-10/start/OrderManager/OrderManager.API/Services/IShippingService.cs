using OrderManager.API.Entities;

namespace OrderManager.API.Services;

public interface IShippingService
{
    Task<bool> ApplyShippingCostAsync(int orderId, decimal orderWeightKg, string destination);
    Order ApplyShippingCost(Order order, decimal orderWeightKg, string destination);
    decimal CalculateShippingCost(decimal orderWeightKg, string destination);
}
