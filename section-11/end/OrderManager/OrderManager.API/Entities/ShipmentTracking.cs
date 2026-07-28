using System.ComponentModel.DataAnnotations;

namespace OrderManager.API.Entities;

public class ShipmentTracking
{
    [Key]
    public int Id { get; set; }
    public int OrderId { get; set; }
    public required string Carrier { get; set; }
    public required string TrackingNumber { get; set; }
    public required string Status { get; set; }
    public string? ShippedDate { get; set; }
    public string? EstimatedDelivery { get; set; }
}
