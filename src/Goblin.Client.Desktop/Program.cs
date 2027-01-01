using Avalonia;

namespace Goblin.Client.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        AppBuilder.Configure<App.App>(() => new App.App(FirstContactLocalMatch.Start))
            .UsePlatformDetect()
            .StartWithClassicDesktopLifetime(args);
    }
}
