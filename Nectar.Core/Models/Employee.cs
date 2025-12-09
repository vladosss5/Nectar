using System.ComponentModel.DataAnnotations.Schema;
using Nectar.Core.Enums;

namespace Nectar.Core.Models;

public class Employee : BaseIdEntity
{
    public string Login { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? Salt { get; set; }
    
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? MiddleName { get; set; }
    
    public EmployeeRoles? Role { get; set; }
    
    public string? PhotoId { get; set; }
    public Photo? Photo { get; set; }
    
    public string? ContractId { get; set; }
    public Photo? Contract { get; set; }
    
    public bool Fired { get; set; }
    
    [NotMapped]
    public bool HasPhoto => Photo != null;
    
    [NotMapped]
    public string FullName => $"{LastName} {FirstName} {MiddleName}";
}