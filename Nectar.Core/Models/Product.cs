using System.ComponentModel.DataAnnotations.Schema;

namespace Nectar.Core.Models;

public class Product : BaseIdEntity
{
    public string Name { get; set; } = null!;
    
    public decimal Price { get; set; }
    
    public string? PhotoId { get; set; }
    public Photo? Photo { get; set; }
    
    [NotMapped] 
    public int Count { get; set; } = 0;

    public ICollection<OrderProducts> OrderProducts { get; set; } = new List<OrderProducts>();
}