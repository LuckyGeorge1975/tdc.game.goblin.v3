using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Goblin.Client.App;

public sealed class App(Func<ILocalMatch> startMatch) : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                var controller = new MatchController(startMatch());
                desktop.MainWindow = new Window
                {
                    Title = "G.O.B.L.I.N. – First Contact",
                    Width = 1280,
                    Height = 720,
                    Content = new MainView(controller),
                };
                desktop.Exit += (_, _) => controller.Dispose();
                break;
            case ISingleViewApplicationLifetime single:
                single.MainView = new MainView(new MatchController(startMatch()));
                break;
        }
        base.OnFrameworkInitializationCompleted();
    }
}
