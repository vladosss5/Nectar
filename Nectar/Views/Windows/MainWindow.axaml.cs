using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.Services.Interfaces;
using Nectar.ViewModels.Windows;

namespace Nectar.Views.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    public MainWindow(
        MainWindowViewModel viewModel,
        IWindowService windowService)
        : this()
    {
        DataContext = viewModel;
        windowService.SetCurrentWindow(this);
    }
}