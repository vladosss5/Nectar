using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.Core.Enums;
using Nectar.Core.Models;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class OrdersForCookPageView : UserControl
{
    public OrdersForCookPageView()
    {
        InitializeComponent();
    }
    
    public OrdersForCookPageView(OrdersForCookPageViewModel viewModel) 
        : this()
    {
        DataContext = viewModel;
    }

    public async Task GiveAway(Order order)
    {
        await (DataContext as OrdersForCookPageViewModel).StatusPush(order, OrderStatuses.Ready);
    }

    public async Task TakeIntoCooking(Order order)
    {
        await (DataContext as OrdersForCookPageViewModel).StatusPush(order, OrderStatuses.Preparing);
    }
}