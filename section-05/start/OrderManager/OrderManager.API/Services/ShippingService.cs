using OrderManager.API.Entities;

namespace OrderManager.API.Services;

/// <summary>
/// Calculates shipping costs from order weight and destination.
/// </summary>
public class ShippingService : IShippingService
{
	private const decimal DomesticBaseCost = 5m;
	private const decimal DomesticCostPerKilogram = 2.5m;
	private const decimal InternationalBaseCost = 15m;
	private const decimal InternationalCostPerKilogram = 5m;

	/// <summary>
	/// Calculates the shipping cost for an order using a base destination fee and a weight surcharge.
	/// </summary>
	/// <param name="order">The order being shipped.</param>
	/// <param name="weightInKilograms">The order weight in kilograms.</param>
	/// <param name="destination">The shipping destination zone.</param>
	/// <returns>The calculated shipping cost.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="order"/> is null.</exception>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="weightInKilograms"/> is not greater than zero, or <paramref name="destination"/> is invalid.</exception>
	public decimal CalculateShippingCost(Order order, decimal weightInKilograms, ShippingDestination destination)
	{
		ArgumentNullException.ThrowIfNull(order);

		if (weightInKilograms <= 0)
		{
			throw new ArgumentOutOfRangeException(
				nameof(weightInKilograms),
				weightInKilograms,
				"Order weight must be greater than zero kilograms.");
		}

		return destination switch
		{
			ShippingDestination.Domestic => DomesticBaseCost + weightInKilograms * DomesticCostPerKilogram,
			ShippingDestination.International => InternationalBaseCost + weightInKilograms * InternationalCostPerKilogram,
			_ => throw new ArgumentOutOfRangeException(
				nameof(destination),
				destination,
				"Destination must be Domestic or International.")
		};
	}
}
