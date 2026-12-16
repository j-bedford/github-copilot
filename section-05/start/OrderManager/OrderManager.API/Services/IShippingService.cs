using OrderManager.API.Entities;

namespace OrderManager.API.Services;

/// <summary>
/// Defines the supported shipping destination zones.
/// </summary>
public enum ShippingDestination
{
	/// <summary>
	/// A domestic destination.
	/// </summary>
	Domestic,

	/// <summary>
	/// An international destination.
	/// </summary>
	International
}

/// <summary>
/// Calculates shipping costs for orders.
/// </summary>
public interface IShippingService
{
	/// <summary>
	/// Calculates the shipping cost for an order using its weight and destination.
	/// </summary>
	/// <param name="order">The order being shipped.</param>
	/// <param name="weightInKilograms">The order weight in kilograms.</param>
	/// <param name="destination">The shipping destination zone.</param>
	/// <returns>The calculated shipping cost.</returns>
	decimal CalculateShippingCost(Order order, decimal weightInKilograms, ShippingDestination destination);
}
