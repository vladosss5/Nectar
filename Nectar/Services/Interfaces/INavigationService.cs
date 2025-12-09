using System;
using System.Threading.Tasks;
using Nectar.ViewModels;
using Nectar.ViewModels.Pages;

namespace Nectar.Services.Interfaces;

public interface INavigationService
{
    public Task NavigateToAsync<TViewModel>() where TViewModel : ViewModelBase;
    public Task NavigateToAsync<TViewModel>(object parameter) where TViewModel : ViewModelBase;
    public Task GoBackAsync();
    public void GoBack();
    public void NavigateTo(PageViewModelBase page);
    public event Action<PageViewModelBase> OnNavigationRequested;
}