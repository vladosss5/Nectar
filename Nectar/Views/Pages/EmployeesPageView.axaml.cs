using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class EmployeesPageView : UserControl
{
    public EmployeesPageView()
    {
        InitializeComponent();
    }
    
    public EmployeesPageView(EmployeesPageViewModel viewModel)
        : this()
    {
        DataContext = viewModel;
    }
}