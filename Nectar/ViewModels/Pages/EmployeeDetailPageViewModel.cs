using System;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Nectar.Core.Models;
using Nectar.Data.Context;
using Nectar.Services.Interfaces;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using RealtorTool.Desktop.Services.Interfaces;

namespace Nectar.ViewModels.Pages;

public class EmployeeDetailPageViewModel : AccountViewModelBase, IParameterReceiver
{
    private readonly DataContext _context;
    
    [Reactive] public Employee Employee { get; set; }
    [Reactive] public bool CanFire { get; set; }
    [Reactive] public bool CanRecover { get; set; }
    
    public ICommand FireCommand { get; }
    public ICommand RecoverCommand { get; }
    
    public EmployeeDetailPageViewModel(IAccountingService accountingService, DataContext context) : base(accountingService)
    {
        _context = context;
        
        FireCommand = ReactiveCommand.CreateFromTask(FireImpl);
        RecoverCommand = ReactiveCommand.CreateFromTask(RecoverImpl);
        
        GetDataFromMessageBus();
    }

    public void ReceiveParameter(object parameter)
    {
        if (parameter is string listingId)
        {
            _ = LoadEmployeeAsync(listingId);
        }
    }
    
    private async Task FireImpl()
    {
        try
        {
            Employee.Fired = true;
            CanFire = false;
            CanRecover = true;

            _context.Update(Employee);
        
            await _context.SaveChangesAsync();
            
            await MessageBoxManager
                .GetMessageBoxStandard("Успех", "Сотрудник уволен", ButtonEnum.Ok)
                .ShowAsync();
        }
        catch (Exception e)
        {
            await MessageBoxManager
                .GetMessageBoxStandard("Ошибка", e.InnerException.Message, ButtonEnum.Ok)
                .ShowAsync();
        }
    }
    
    private async Task RecoverImpl()
    {
        try
        {
            Employee.Fired = false;
            CanFire = true;
            CanRecover = false;

            _context.Attach(Employee);
        
            await _context.SaveChangesAsync();
            
            await MessageBoxManager
                .GetMessageBoxStandard("Успех", "Сотрудник восстановлен", ButtonEnum.Ok)
                .ShowAsync();
        }
        catch (Exception e)
        {
            await MessageBoxManager
                .GetMessageBoxStandard("Ошибка", e.InnerException.Message, ButtonEnum.Ok)
                .ShowAsync();
        }
    }

    private async Task LoadEmployeeAsync(string listingId)
    {
        try
        {
            Employee = await _context.Employees
                .Include(x => x.Photo)
                .FirstAsync(l => l.Id == listingId);

            if (Employee != null)
            {
                CanFire = !Employee.Fired;
                CanRecover = Employee.Fired;
            }
        }
        catch (Exception ex)
        {
            await MessageBoxManager
                .GetMessageBoxStandard("Ошибка", $"Не удалось загрузить сотрудника: {ex.Message}")
                .ShowAsync();
        }
    }

    private void GetDataFromMessageBus()
    {
        MessageBus.Current
            .Listen<string>("SelectedEmployeeId")
            .SelectMany(async listingId =>
            {
                await LoadEmployeeAsync(listingId);
                return Unit.Default;
            })
            .Subscribe();
    }
}