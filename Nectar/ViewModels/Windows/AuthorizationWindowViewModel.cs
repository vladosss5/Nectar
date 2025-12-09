using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Nectar.Services.Interfaces;
using Nectar.Views.Windows;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Nectar.ViewModels.Windows;

public class AuthorizationWindowViewModel : ViewModelBase
{
    private readonly IWindowService _windowService;
    private readonly IAccountingService _accountingService;
    
    /// <summary>
    /// Поле логина.
    /// </summary>
    [Reactive] public string? Login { get; set; }
        
    /// <summary>
    /// Поле пароля.
    /// </summary>
    [Reactive] public string? Password { get; set; }
    
    /// <summary>
    /// Бинд для кнопки авторизации.
    /// </summary>
    public ReactiveCommand<Window, Unit> Auth { get; }
    
    /// <summary>
    /// Конструктор.
    /// </summary>
    public AuthorizationWindowViewModel(
        IWindowService windowService,
        IAccountingService accountingService)
    {
        _windowService = windowService;
        _accountingService = accountingService;
        Auth = ReactiveCommand.CreateFromTask<Window>(AuthAsync);
    }

    /// <summary>
    /// Конструктор по умолчанию
    /// </summary>
    public AuthorizationWindowViewModel(IAccountingService accountingService)
    {
        _accountingService = accountingService;
    }

    /// <summary>
    /// Метод проверки авторизации.
    /// </summary>
    private async Task AuthAsync(Window currentWindow)
    {
        var authPerson = await _accountingService.LoginAsync(Login, Password);

        if (authPerson == null)
        {
            await MessageBoxManager
                .GetMessageBoxStandard("Ошибка", "Логин или пароль не совпадают", ButtonEnum.Ok)
                .ShowAsync();
            
            return;
        }
        
        _accountingService.SetCurrentUser(authPerson);
        _windowService.ShowWindow<MainWindow>();
        MessageBus.Current.SendMessage(authPerson, "CurrentAuth");
        currentWindow.Close();
    }
}