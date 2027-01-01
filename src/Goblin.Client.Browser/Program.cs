using System.Runtime.Versioning;
using Avalonia;
using Avalonia.Browser;

[assembly: SupportedOSPlatform("browser")]

namespace Goblin.Client.Browser;

internal static class Program
{
    public static Task Main()
    {
        return AppBuilder.Configure<App.App>(() => new App.App(FirstContactLocalMatch.Start)).StartBrowserAppAsync("app");
    }
}
