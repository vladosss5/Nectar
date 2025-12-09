using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.Core.Models;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class OrdersForGarconPageView : UserControl
{
    public OrdersForGarconPageView()
    {
        InitializeComponent();
    }
    
    public OrdersForGarconPageView(OrdersForGarconPageViewModel viewModel) 
        : this()
    {
        DataContext = viewModel;
    }

    public void OpenInfo(Order order)
    {
        (DataContext as OrdersForGarconPageViewModel).OpenInfoImpl(order);
    }
}