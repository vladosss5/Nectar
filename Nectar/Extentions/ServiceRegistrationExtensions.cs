using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nectar.Converters;
using Nectar.Data.Context;
using Nectar.Services.Implementations;
using Nectar.Services.Interfaces;
using Nectar.ViewModels.Pages;
using Nectar.ViewModels.Windows;
using Nectar.Views.Pages;
using Nectar.Views.Windows;

namespace Nectar.Extentions;

public static class ServiceRegistrationExtensions
{
    public static void AddDataBase(this IServiceCollection services)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
        
        var connectionString = configuration.GetConnectionString("DefaultConnection");
    
        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    
        services.AddDbContext<DataContext>(options => 
            options.UseNpgsql(connectionString),
            contextLifetime: ServiceLifetime.Transient);
    }
    
    public static void AddConvertors(this IServiceCollection services)
    {
        services.AddSingleton<DateTimeFormatConverter>();
        services.AddSingleton<StatusToColorConverter>();
        services.AddSingleton<MatchScoreToColorConverter>();
        services.AddSingleton<MatchScoreToBackgroundConverter>();
        services.AddSingleton<ByteArrayToImageConverter>();
        services.AddSingleton<BooleanToColorConverter>();
        services.AddSingleton<MatchesCountToColorConverter>();
        services.AddSingleton<TrueToFalseConverter>();
        services.AddSingleton<ObjectIsNotNullConverter>();
        services.AddSingleton<EnumDisplayConverter>();
    }
    
    public static void AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IWindowService, WindowService>();
        services.AddSingleton<IAccountingService, AccountingService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IPhotoService, PhotoService>();
        services.AddSingleton<ISalesReportService, SalesReportService>();
    }
    
    public static void AddViewModelsAndViews(this IServiceCollection services)
    {
        // Windows
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<MainWindow>();
        
        services.AddTransient<AuthorizationWindowViewModel>();
        services.AddTransient<AuthorizationWindow>();
        
        // Pages
        services.AddTransient<EmployeesPageViewModel>();
        services.AddTransient<EmployeesPageView>();
        
        services.AddTransient<EmployeeDetailPageViewModel>();
        services.AddTransient<EmployeeDetailPageView>();
        
        services.AddTransient<CreateOrderPageViewModel>();
        services.AddTransient<CreateOrderPageView>();
        
        services.AddTransient<ProductControlPageViewModel>();
        services.AddTransient<ProductControlPageView>();
        
        services.AddTransient<MyProfilePageViewModel>();
        services.AddTransient<MyProfilePageView>();
        
        services.AddTransient<OrderDetailPageViewModel>();
        services.AddTransient<OrderDetailPageView>();
        
        services.AddTransient<OrdersForCookPageViewModel>();
        services.AddTransient<OrdersForCookPageView>();
        
        services.AddTransient<OrdersForGarconPageViewModel>();
        services.AddTransient<OrdersForGarconPageView>();
    }
}