using System.ComponentModel.DataAnnotations.Schema;
using Nectar.Core.Enums;

namespace Nectar.Core.Models;

public class Order : BaseIdEntity
{
    public string Place { get; set; } = null!;

    public decimal Price { get; set; }
    
    public int CountClient { get; set; }
    
    public DateTime CreationDate { get; set; }
    
    public PaymentTypes? PaymentType { get; set; }
    
    public OrderStatuses Status { get; set; }
    
    public string? IdGarcon { get; set; }
    public Employee? Garcon { get; set; }
    
    public string? IdCook { get; set; }
    public Employee? Cook { get; set; }

    [NotMapped] public string Number => $"{Id?.Substring(Math.Max(Id.Length - 4, 0))}-{Place}";
    
    [NotMapped] public DateTime CreationDateWhitTimeZone => CreationDate.ToLocalTime();
    
    public ICollection<OrderProducts> OrderProducts { get; set; } = new List<OrderProducts>();
}