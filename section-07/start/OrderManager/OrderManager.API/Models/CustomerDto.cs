namespace OrderManager.API.Models;

public class CustomerDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? ShippingAddress { get; set; }
}
