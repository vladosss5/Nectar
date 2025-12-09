namespace Nectar.Core.Models;

public class OrderProducts
{
    public string IdProduct { get; set; } = null!;
    public Product? Product { get; set; }
    
    public string IdOrder { get; set; } = null!;
    public Order? Order { get; set; }
    
    public int Count { get; set; }
}