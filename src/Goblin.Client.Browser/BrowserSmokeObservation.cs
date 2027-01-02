#if BROWSER_SMOKE_TEST
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using Goblin.Client.App;
using Goblin.Contracts;

namespace Goblin.Client.Browser;

// Reads the same controls Avalonia renders into its canvas. No input or game commands.
internal static partial class BrowserSmokeObservation
{
    private static MainView? View =>
        (Application.Current?.ApplicationLifetime as ISingleViewApplicationLifetime)?.MainView as MainView;

    [JSExport]
    internal static string? Read()
    {
        if (View is not { } view || TopLevel.GetTopLevel(view) is not { } root) return null;
        var log = view.FindControl<TextBlock>("LogText")!;
        var expander = log.GetLogicalAncestors().OfType<Expander>().Single();
        return JsonSerializer.Serialize(new
        {
            header = view.FindControl<TextBlock>("Header")!.Text,
            unit = view.FindControl<TextBlock>("UnitInfo")!.Text,
            preview = view.FindControl<TextBlock>("PreviewInfo")!.Text,
            log = log.IsEffectivelyVisible ? log.Text : null,
            primary = ActionAt(view.FindControl<Button>("PrimaryButton")!, root),
            end = ActionAt(view.FindControl<Button>("EndPhaseButton")!, root),
            cancel = ActionAt(view.FindControl<Button>("CancelButton")!, root),
            protocol = Center(expander, new Point(expander.Bounds.Width / 2, 20), root),
        });
    }

    [JSExport]
    internal static string? Cell(int column, int row)
    {
        if (View is not { } view || TopLevel.GetTopLevel(view) is not { } root) return null;
        var map = view.FindControl<HexMap>("Map")!;
        var hex = new Hex(column - (row - (row & 1)) / 2, row);
        return JsonSerializer.Serialize(Center(map, map.CenterOf(hex), root));
    }

    private static object ActionAt(Button button, TopLevel root) => new
    {
        label = button.Content as string,
        enabled = button.IsEffectivelyEnabled && button.IsEffectivelyVisible,
        point = Center(button, new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), root),
    };

    private static object? Center(Control control, Point local, TopLevel root) =>
        control.TranslatePoint(local, root) is { } point ? new { x = point.X, y = point.Y } : null;
}
#endif
