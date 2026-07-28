namespace AIDemoLibrary;

public class AccountingService
{
    /// <summary>
    /// Calculates the total price of all order lines across a collection of orders.
    /// </summary>
    /// <param name="orders">The collection of orders to calculate the total price for.</param>
    /// <returns>The sum of all order line amounts multiplied by their respective prices.</returns>
    public decimal CalculateTotalPrice(IEnumerable<Order> orders)
    {
        return orders
            .SelectMany(order => order.OrderLines)
            .Sum(line => line.Amount * line.Price);
    }
}
