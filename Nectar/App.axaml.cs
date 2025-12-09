using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using HotAvalonia;
using Microsoft.Extensions.DependencyInjection;
using Nectar.Views.Windows;

namespace Nectar;

public partial class App : Application
{
    public override void Initialize()
    {
        this.EnableHotReload();
        
        base.Initialize();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var firstWindow = Program.ServiceProvider!.GetRequiredService<AuthorizationWindow>();
            desktop.MainWindow = firstWindow;
        }
        base.OnFrameworkInitializationCompleted();
    }
}