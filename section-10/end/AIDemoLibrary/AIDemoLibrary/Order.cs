namespace AIDemoLibrary;

public class Order
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public ICollection<OrderLine> OrderLines { get; set; } = [];
}
