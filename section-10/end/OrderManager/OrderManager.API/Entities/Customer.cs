using System.ComponentModel.DataAnnotations;

namespace OrderManager.API.Entities;

public class Customer
{
    [Key]
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? ShippingAddress { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
}
