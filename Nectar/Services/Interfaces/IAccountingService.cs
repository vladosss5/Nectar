using System.Threading.Tasks;
using Nectar.Core.Enums;
using Nectar.Core.Models;

namespace Nectar.Services.Interfaces;

public interface IAccountingService
{
    public Task<Employee?> LoginAsync(string? login, string? password);

    public (string Hash, string Salt) HashPassword(string password);
    
    public Employee? CurrentUser { get; }
    
    public EmployeeRoles? CurrentRole { get; }
   
    public bool IsAuthenticated { get; }
    
    public bool HasRole(EmployeeRoles role);
    
    public bool HasAnyRole(params EmployeeRoles[] roles);
    
    public void SetCurrentUser(Employee employee);

    public bool VerifyPassword(string password, string storedHash, string storedSalt);
    
    public void Logout();
}