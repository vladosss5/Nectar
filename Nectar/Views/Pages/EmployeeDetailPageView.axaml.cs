using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class EmployeeDetailPageView : UserControl
{
    public EmployeeDetailPageView()
    {
        InitializeComponent();
    }
    
    public EmployeeDetailPageView(EmployeeDetailPageViewModel viewModel)
        : this()
    {
        DataContext = viewModel;
    }
}