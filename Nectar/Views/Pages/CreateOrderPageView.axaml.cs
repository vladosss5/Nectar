using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.Core.Models;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class CreateOrderPageView : UserControl
{
    public CreateOrderPageView()
    {
        InitializeComponent();
    }
    
    public CreateOrderPageView(CreateOrderPageViewModel viewModel)
        : this()
    {
        DataContext = viewModel;
    }
    
    public void CountPlus(Product product)
    {
        (DataContext as CreateOrderPageViewModel)!.EditCountDishImpl(product, '+');
    }
    
    public void CountMinus(Product product)
    {
        (DataContext as CreateOrderPageViewModel)!.EditCountDishImpl(product, '-');
    }

    public void DeleteDish(Product product)
    {
        (DataContext as CreateOrderPageViewModel).DeleteDishInCartImpl(product);
    }
}