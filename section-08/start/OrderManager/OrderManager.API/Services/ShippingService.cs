using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;

namespace OrderManager.API.Services;

/// <summary>
/// Provides operations for calculating and applying shipping costs to orders.
/// </summary>
/// <param name="dbContext">The database context used to retrieve and persist orders.</param>
public class ShippingService(OrderManagerDbContext dbContext) : IShippingService
{
    private readonly OrderManagerDbContext _dbContext = dbContext;

    /// <summary>
    /// Calculates and applies shipping costs to an order persisted in the database.
    /// </summary>
    /// <param name="orderId">The identifier of the order to update.</param>
    /// <param name="orderWeightKg">The total order weight in kilograms.</param>
    /// <param name="destination">The shipping destination category (Local, Domestic, or International).</param>
    /// <returns><see langword="true" /> when shipping cost is applied successfully.</returns>
    /// <exception cref="Exception">Thrown when the order cannot be found.</exception>
    public async Task<bool> ApplyShippingCostAsync(int orderId, decimal orderWeightKg, string destination)
    {
        if (orderId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderId), "Order id must be greater than zero.");
        }

        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found.");

        var shippingCost = CalculateShippingCost(orderWeightKg, destination);
        order.OrderTotal += shippingCost;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Calculates and applies shipping costs to the provided order instance.
    /// </summary>
    /// <param name="order">The order to update.</param>
    /// <param name="orderWeightKg">The total order weight in kilograms.</param>
    /// <param name="destination">The shipping destination category (Local, Domestic, or International).</param>
    /// <returns>The updated order with shipping cost applied.</returns>
    public Order ApplyShippingCost(Order order, decimal orderWeightKg, string destination)
    {
        ArgumentNullException.ThrowIfNull(order);

        var shippingCost = CalculateShippingCost(orderWeightKg, destination);
        order.OrderTotal += shippingCost;

        return order;
    }

    /// <summary>
    /// Calculates shipping cost based on order weight and destination.
    /// </summary>
    /// <param name="orderWeightKg">The total order weight in kilograms.</param>
    /// <param name="destination">The shipping destination category (Local, Domestic, or International).</param>
    /// <returns>The calculated shipping cost.</returns>
    public decimal CalculateShippingCost(decimal orderWeightKg, string destination)
    {
        ValidateOrderWeight(orderWeightKg);

        var baseRate = GetBaseRate(destination);
        var weightRate = GetWeightRate(destination);

        return baseRate + (orderWeightKg * weightRate);
    }

    private static void ValidateOrderWeight(decimal orderWeightKg)
    {
        if (orderWeightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderWeightKg), "Order weight must be greater than zero.");
        }
    }

    private static decimal GetBaseRate(string destination)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new ArgumentException("Destination is required.", nameof(destination));
        }

        return destination.Trim().ToLowerInvariant() switch
        {
            "local" => 5m,
            "domestic" => 10m,
            "international" => 25m,
            _ => throw new ArgumentException("Destination must be Local, Domestic, or International.", nameof(destination))
        };
    }

    private static decimal GetWeightRate(string destination)
    {
        return destination.Trim().ToLowerInvariant() switch
        {
            "local" => 1.0m,
            "domestic" => 1.5m,
            "international" => 3.0m,
            _ => throw new ArgumentException("Destination must be Local, Domestic, or International.", nameof(destination))
        };
    }
}
