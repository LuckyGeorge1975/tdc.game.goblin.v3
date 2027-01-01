using Avalonia;
using Avalonia.Browser;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using SkiaSharp;
using System.Runtime.InteropServices.JavaScript;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("browser")]
internal partial class Probe : Application
{
    static int size;
    static bool skia;
    [JSImport("globalThis.reportDraw")]
    internal static partial void Report(int seq, string kind, int col, int row, double zoom, double x, double y, int frame);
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
    readonly Dictionary<IPointer, Point> touches = new();
    Point start;
    bool moved;
    double zoom = 1;
    Vector pan;
    (int col, int row) selected = (-1, -1);
    int seq, frame;
    string kind = "init";
    Bitmap? terrain;
    Size cachedSize;
    double radius => Math.Min(Bounds.Width / (Math.Sqrt(3) * (size + .5)), Bounds.Height / (1.5 * size + .5));
    Point Center => new(Bounds.Width / 2, Bounds.Height / 2);
    Size Extent => new(Math.Sqrt(3) * (size + .5) * radius, (1.5 * size + .5) * radius);

    public Map(int size, bool skia)
    {
        this.size = size;
        this.skia = skia;
        PointerPressed += (_, e) =>
        {
            start = e.GetPosition(this);
            touches[e.Pointer] = start;
            moved = touches.Count > 1;
            e.Pointer.Capture(this);
        };
        PointerCaptureLost += (_, e) => { if (touches.Remove(e.Pointer)) moved = true; };
        PointerMoved += (_, e) =>
        {
            Point p = e.GetPosition(this);
            if (!touches.TryGetValue(e.Pointer, out var old))
            {
                if (touches.Count == 0) Change("hover", selected);
                return;
            }
            if (touches.Count == 2)
            {
                var other = touches.First(t => t.Key != e.Pointer).Value;
                var d = ((Vector)(old - other)).Length;
                if (d > 0) Zoom(other, ((Vector)(p - other)).Length / d, "pinch");
            }
            else if (touches.Count == 1 && (moved || ((Vector)(p - start)).Length > 5))
            {
                moved = true;
                pan += p - old;
                ClampPan();
                Change("drag", selected);
            }
            else if (touches.Count <= 2) return;
            touches[e.Pointer] = p;
        };
        PointerReleased += (_, e) =>
        {
            if (!touches.Remove(e.Pointer)) return;
            if (!moved)
                Change("tap", Pick(e.GetPosition(this)));
            if (touches.Count == 0 && kind == "pinch") Change("pinchEnd", selected);
            e.Pointer.Capture(null);
        };
        PointerWheelChanged += (_, e) =>
        {
            if (e.Delta.Y != 0) Zoom(e.GetPosition(this), e.Delta.Y > 0 ? 1.25 : .8, "wheel");
        };
    }

    void Change(string action, (int, int) cell)
    {
        seq++;
        kind = action;
        selected = cell;
        InvalidateVisual();
    }

    void Zoom(Point anchor, double factor, string action)
    {
        double next = Math.Clamp(zoom * factor, 1, 8);
        pan += (anchor - Center - pan) * (1 - next / zoom);
        zoom = next;
        ClampPan();
        Change(action, selected);
    }

    void ClampPan()
    {
        double dx = Math.Max(0, (Extent.Width * zoom - Bounds.Width) / 2);
        double dy = Math.Max(0, (Extent.Height * zoom - Bounds.Height) / 2);
        pan = new(Math.Clamp(pan.X, -dx, dx), Math.Clamp(pan.Y, -dy, dy));
    }

    Point Cell(int col, int row) => new(
        (Bounds.Width - Extent.Width) / 2 + Math.Sqrt(3) * radius * (col + .5 + .5 * (row & 1)),
        (Bounds.Height - Extent.Height) / 2 + radius * (1 + 1.5 * row));

    (int, int) Pick(Point p)
    {
        var local = Center + (p - Center - pan) / zoom;
        var origin = Cell(0, 0);
        int row = (int)Math.Round((local.Y - origin.Y) / (radius * 1.5));
        for (int j = Math.Max(0, row - 1); j <= Math.Min(size - 1, row + 1); j++)
        {
            int col = (int)Math.Round((local.X - Cell(0, j).X) / (radius * Math.Sqrt(3)));
            if (col < 0 || col >= size) continue;
            var v = local - Cell(col, j);
            if (Math.Abs(v.X) <= Math.Sqrt(3) * radius / 2 &&
                Math.Abs(v.Y) + Math.Abs(v.X) / Math.Sqrt(3) <= radius) return (col, j);
        }
        return (-1, -1);
    }

    public override void Render(DrawingContext dc)
    {
        if (Bounds.Width <= 0 || Bounds.Height <= 0) return;
        if (terrain == null || cachedSize != Bounds.Size)
        {
            terrain?.Dispose();
            terrain = BuildTerrain();
            cachedSize = Bounds.Size;
            ClampPan();
        }
        dc.FillRectangle(Brushes.MidnightBlue, new Rect(Bounds.Size));
        using (dc.PushTransform(Matrix.CreateScale(zoom, zoom) *
            Matrix.CreateTranslation((Vector)Center * (1 - zoom) + pan)))
        {
            dc.DrawImage(terrain, new Rect(Bounds.Size));
            if (selected.col >= 0)
            {
                using var offset = dc.PushTransform(Matrix.CreateTranslation((Vector)Cell(selected.col, selected.row)));
                dc.DrawGeometry(null, new Pen(Brushes.Cyan, Math.Max(.5, 2 / zoom)), Hex());
            }
        }
        dc.Custom(new Marker(new Rect(Bounds.Size), seq, kind, selected, zoom, pan, ++frame));
    }

    StreamGeometry Hex()
    {
        var geometry = new StreamGeometry();
        using var ctx = geometry.Open();
        for (int i = 0; i < 6; i++)
        {
            double a = Math.PI * (i / 3.0 + .5);
            var p = new Point(.95 * radius * Math.Cos(a), .95 * radius * Math.Sin(a));
            if (i == 0) ctx.BeginFigure(p, true);
            else ctx.LineTo(p);
        }
        ctx.EndFigure(true);
        return geometry;
    }

    Bitmap BuildTerrain()
    {
        int count = size == 20 ? 20 : size == 50 ? 100 : 250;
        var pixels = PixelSize.FromSize(Bounds.Size, 1);
        if (!skia)
        {
            var image = new RenderTargetBitmap(pixels, new Vector(96, 96));
            using var dc = image.CreateDrawingContext();
            var hex = Hex();
            for (int i = 0; i < size * size; i++)
            {
                using var offset = dc.PushTransform(Matrix.CreateTranslation((Vector)Cell(i % size, i / size)));
                dc.DrawGeometry(Brushes.SlateGray, null, hex);
                if (i * 7919 % (size * size) < count)
                    dc.DrawEllipse(Brushes.Gold, null, default(Point), radius * .55, radius * .55);
            }
            return image;
        }
        using var surface = SKSurface.Create(new SKImageInfo(pixels.Width, pixels.Height));
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        using var path = new SKPath();
        for (int i = 0; i < 6; i++)
        {
            double a = Math.PI * (i / 3.0 + .5);
            var p = new SKPoint((float)(.95 * radius * Math.Cos(a)), (float)(.95 * radius * Math.Sin(a)));
            if (i == 0) path.MoveTo(p); else path.LineTo(p);
        }
        path.Close();
        using var paint = new SKPaint { IsAntialias = true };
        for (int i = 0; i < size * size; i++)
        {
            var p = Cell(i % size, i / size);
            canvas.Save();
            canvas.Translate((float)p.X, (float)p.Y);
            paint.Color = SKColors.SlateGray;
            canvas.DrawPath(path, paint);
            paint.Color = SKColors.Gold;
            if (i * 7919 % (size * size) < count)
                canvas.DrawCircle(0, 0, (float)(radius * .55), paint);
            canvas.Restore();
        }
        using var snapshot = surface.Snapshot();
        using var data = snapshot.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = data.AsStream();
        return new Bitmap(stream);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        terrain?.Dispose();
        terrain = null;
        base.OnDetachedFromVisualTree(e);
    }
}

sealed class Marker(Rect bounds, int seq, string kind, (int col, int row) cell, double zoom, Vector pan, int frame)
    : ICustomDrawOperation
{
    public Rect Bounds => bounds;
    public bool HitTest(Point p) => false;
    public bool Equals(ICustomDrawOperation? other) => false;
    public void Dispose() { }
    public void Render(ImmediateDrawingContext context) =>
        Probe.Report(seq, kind, cell.col, cell.row, zoom, pan.X, pan.Y, frame);
}
