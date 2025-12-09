using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class OrderDetailPageView : UserControl
{
    public OrderDetailPageView()
    {
        InitializeComponent();
    }
    
    public OrderDetailPageView(OrderDetailPageViewModel viewModel) 
        : this()
    {
        DataContext = viewModel;
    }
}