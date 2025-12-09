using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.Services.Interfaces;
using Nectar.ViewModels.Windows;

namespace Nectar.Views.Windows;

public partial class AuthorizationWindow : Window
{
    public AuthorizationWindow()
    {
        InitializeComponent();
    }
    
    public AuthorizationWindow(
        AuthorizationWindowViewModel viewModel,
        IWindowService windowService)
        : this()
    {
        DataContext = viewModel;
        windowService.SetCurrentWindow(this);
    }
}