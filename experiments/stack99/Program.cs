using Avalonia;
using Avalonia.Browser;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;
using System.Runtime.InteropServices.JavaScript;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("browser")] internal partial class Probe : Application
{
    static int size;
    static bool skia;
    [JSImport("globalThis.reportDraw")]
    internal static partial void Report(int frame);
    public static Task Main(string[] args)
    {
        size = int.Parse(args[0]);
        skia = args[1] == "skia";
        return AppBuilder.Configure<Probe>().StartBrowserAppAsync("app");
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is ISingleViewApplicationLifetime life)
            life.MainView = new Map(size, skia);
        base.OnFrameworkInitializationCompleted();
    }
}

sealed class Map : Control
{
    readonly int size;
    readonly bool skia;
    double zoom = 1;
    Point cursor;
    int frame;

    public Map(int size, bool skia)
    {
        this.size = size;
        this.skia = skia;
        PointerMoved += (_, e) => { cursor = e.GetPosition(this); InvalidateVisual(); };
        PointerPressed += (_, e) => { cursor = e.GetPosition(this); InvalidateVisual(); };
        PointerWheelChanged += (_, e) => { zoom = Math.Clamp(zoom + e.Delta.Y * .03, .8, 1.4); InvalidateVisual(); };
    }

    public override void Render(DrawingContext c)
    {
        var rect = new Rect(Bounds.Size);
        c.FillRectangle(Brushes.MidnightBlue, rect);
        var op = new Hexes(rect, size, zoom, cursor, ++frame);
        if (skia) c.Custom(op);
        else op.Draw(c, null);
    }
}

sealed class Hexes(Rect bounds, int n, double zoom, Point cursor, int frame) : ICustomDrawOperation
{
    public Rect Bounds => bounds;
    public bool HitTest(Point p) => bounds.Contains(p);
    public bool Equals(ICustomDrawOperation? other) => false;
    public void Dispose() { }
    public void Render(ImmediateDrawingContext context)
    {
        using var lease = context.TryGetFeature<ISkiaSharpApiLeaseFeature>()!.Lease();
        Draw(null, lease.SkCanvas);
    }

    public void Draw(DrawingContext? dc, SKCanvas? canvas)
    {
        float r = (float)(bounds.Height / (1.75 * n) * zoom);
        var units = n == 20 ? 20 : n == 50 ? 100 : 250;
        using var path = new SKPath();
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            for (int k = 0; k < 6; k++)
            {
                double a = k * Math.PI / 3;
                var p = new Point(.95 * r * Math.Cos(a), .95 * r * Math.Sin(a));
                if (k == 0) { ctx.BeginFigure(p, true); path.MoveTo((float)p.X, (float)p.Y); }
                else { ctx.LineTo(p); path.LineTo((float)p.X, (float)p.Y); }
            }
            ctx.EndFigure(true);
            path.Close();
        }
        using var paint = new SKPaint { IsAntialias = true };
        for (int i = 0; i < n * n; i++)
        {
            int col = i % n;
            float x = (float)(bounds.Width / 2 + (col - n / 2.0) * r * 1.5);
            float y = (float)((i / n + .5 + .5 * (col % 2)) * r * 1.732);
            bool near = Math.Pow(x - cursor.X, 2) + Math.Pow(y - cursor.Y, 2) < 3600;
            bool unit = i * 7919 % (n * n) < units;
            if (canvas != null)
            {
                canvas.Save();
                canvas.Translate(x, y);
                paint.Color = near ? SKColors.Teal : SKColors.SlateGray;
                canvas.DrawPath(path, paint);
                paint.Color = SKColors.Gold;
                if (unit) canvas.DrawCircle(0, 0, r * .55f, paint);
                canvas.Restore();
            }
            else
            {
                using var transform = dc!.PushTransform(Matrix.CreateTranslation(x, y));
                dc.DrawGeometry(near ? Brushes.Teal : Brushes.SlateGray, null, geometry);
                if (unit) dc.DrawEllipse(Brushes.Gold, null, default(Point), r * .55, r * .55);
            }
        }
        Probe.Report(frame);
    }
}
