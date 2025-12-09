using System.Threading.Tasks;
using Avalonia.Controls;
using Nectar.Core.Models;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class ProductControlPageView : UserControl
{
    public ProductControlPageView()
    {
        InitializeComponent();
    }

    public async Task DeleteProduct(Product product)
    {
        await (DataContext as ProductControlPageViewModel).DeleteProductAsync(product);
    }
}