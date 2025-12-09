using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Nectar.Core.Enums;
using Nectar.Core.Models;
using Nectar.Data.Context;
using Nectar.Services.Interfaces;
using Nectar.ViewModels.Pages;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Nectar.ViewModels.Windows;

public class MainWindowViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private readonly IWindowService _windowService;
    private readonly DataContext _context;
    
    private Employee? CurrentAuth { get; set; }
    private ObservableCollection<PageViewModelBase> PaneItems { get; set; }

    [Reactive] public PageViewModelBase SelectedPageItem { get; set; }

    public ICommand OpenMyProfilePage { get; private set; }
    public ICommand OpenEmployeesPage { get; private set; }
    public ICommand LogoutCommand { get; private set; }
    public ICommand OpenCreateOrderPage { get; private set; }
    public ICommand OpenProductControlPage { get; private set; }
    public ICommand OpenOrdersForGarcon { get; private set; }
    public ICommand OpenOrdersForCook { get; private set; }
    public ICommand GenerateSalesReport { get; private set; }
    public ICommand GenerateRevenueReport { get; private set; }

    [Reactive] public bool AuthIsAdmin { get; private set; }
    [Reactive] public bool AuthIsCook { get; private set; }
    [Reactive] public bool AuthIsGarcon { get; private set; }


    public MainWindowViewModel(
        EmployeesPageViewModel employeesPageViewModel,
        CreateOrderPageViewModel createOrderPageViewModel,
        ProductControlPageViewModel productControlPageViewModel,
        MyProfilePageViewModel myProfilePageViewModel,
        OrdersForGarconPageViewModel ordersForGarconPageViewModel,
        OrdersForCookPageViewModel ordersForCookPageViewModel,
        INavigationService navigationService, 
        IWindowService windowService, 
        DataContext context)
    {
        _navigationService = navigationService;
        _windowService = windowService;
        _context = context;

        PaneItems =
        [
            employeesPageViewModel,
            createOrderPageViewModel,
            productControlPageViewModel,
            myProfilePageViewModel,
            ordersForGarconPageViewModel,
            ordersForCookPageViewModel
        ];
        SelectedPageItem = PaneItems[3];
        
        _navigationService.OnNavigationRequested += OnNavigationRequested;
        
        GetDataFromMessageBus();
        InitialButtons();
    }
    
    
    private void InitialButtons()
    {
        OpenMyProfilePage = ReactiveCommand.Create(OpenMyProfilePageImpl);
        OpenEmployeesPage = ReactiveCommand.Create(OpenEmployeesPageImpl);
        OpenCreateOrderPage = ReactiveCommand.Create(OpenCreateOrderPageImpl);
        LogoutCommand = ReactiveCommand.Create(LogoutImpl);
        OpenProductControlPage = ReactiveCommand.Create(OpenProductControlPageImpl);
        OpenOrdersForGarcon = ReactiveCommand.Create(OpenOrdersForGarconImpl);
        OpenOrdersForCook = ReactiveCommand.Create(OpenOrdersForCookImpl);
        GenerateSalesReport = ReactiveCommand.CreateFromTask(GenerateSalesReportAsync);
        GenerateRevenueReport = ReactiveCommand.CreateFromTask(GenerateRevenueReportAsync);
    }
    

    private void OpenEmployeesPageImpl() => SelectedPageItem = PaneItems[0];
    private void OpenCreateOrderPageImpl() => SelectedPageItem = PaneItems[1];
    private void OpenProductControlPageImpl() => SelectedPageItem = PaneItems[2];
    private void OpenMyProfilePageImpl() => SelectedPageItem = PaneItems[3];
    private void OpenOrdersForGarconImpl() => SelectedPageItem = PaneItems[4];
    private void OpenOrdersForCookImpl() => SelectedPageItem = PaneItems[5];
    
    
    private Task GenerateRevenueReportAsync()
    {
        throw new NotImplementedException();
    }

    private Task GenerateSalesReportAsync()
    {
        throw new NotImplementedException();
    }

    
    
    private void OnNavigationRequested(PageViewModelBase page)
    {
        if (page != null)
        {
            SelectedPageItem = page;
        }
    }

    private void LogoutImpl()
    {
        CurrentAuth = null;
        MessageBus.Current.SendMessage<Employee?>(null, "CurrentAuth");
        
        _windowService.Logout();
    }
    
    private void GetDataFromMessageBus()
    {
        MessageBus.Current
            .Listen<Employee>("CurrentAuth")
            .Subscribe(x =>
            {
                if (x != null)
                {
                    CurrentAuth = _context.Employees.FirstOrDefault(p => p.Id ==x.Id);
                
                    switch (CurrentAuth!.Role)
                    {
                        case EmployeeRoles.Administrator:
                            AuthIsAdmin = true;
                            break;
                        case EmployeeRoles.Cook:
                            AuthIsCook = true;
                            break;
                        case EmployeeRoles.Garcon:
                            AuthIsGarcon = true;
                            break;
                    }   
                }
            });
        
        MessageBus.Current
            .Listen<PageViewModelBase>("NavigateToPage")
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(page => 
            {
                if (page != null)
                {
                    SelectedPageItem = page;
                }
            });
    }
}