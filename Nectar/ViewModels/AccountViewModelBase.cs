using Nectar.Core.Enums;
using Nectar.Services.Interfaces;
using Nectar.ViewModels.Pages;

namespace Nectar.ViewModels;

public class AccountViewModelBase : PageViewModelBase
{
    protected readonly IAccountingService AccountingService;

    public AccountViewModelBase(IAccountingService accountingService)
    {
        AccountingService = accountingService;
    }

    // Свойства для удобства привязки в XAML
    public bool IsGarcon => AccountingService.HasRole(EmployeeRoles.Garcon);
    public bool IsAdministrator => AccountingService.HasRole(EmployeeRoles.Administrator);
    public bool IsCook => AccountingService.HasRole(EmployeeRoles.Cook);
    
    public bool IsAdminOrHigher => AccountingService.HasAnyRole(
        EmployeeRoles.Administrator
    );
}