using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Nectar.ViewModels.Pages;

namespace Nectar.Views.Pages;

public partial class MyProfilePageView : UserControl
{
    public MyProfilePageView()
    {
        InitializeComponent();
    }
    
    public MyProfilePageView(MyProfilePageViewModel viewModel) 
        : this()
    {
        DataContext = viewModel;
    }
}