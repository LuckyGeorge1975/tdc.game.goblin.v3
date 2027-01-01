using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Goblin.Client.Core;
using Goblin.Contracts;

namespace Goblin.Client.App;

/// <summary>Pointy-top axial hex board: a static terrain layer below a dynamic overlay layer.</summary>
public sealed class HexMap : Panel
{
    private const double Size = 24;
    private const double DragThreshold = 6;
    private static readonly double Width3 = Math.Sqrt(3) * Size;

    private readonly Layer _terrain;
    private readonly Layer _overlay;
    private readonly Dictionary<IPointer, Point> _pointers = [];
    private Dictionary<Hex, TerrainCell> _cells = [];
    private MatchController? _controller;
    private Seq<TerrainCell>? _shownCells;
    private double _zoom = 1;
    private Vector _offset;
    private GameFlow? _focusFlow;
    private bool _fitted;
    private bool _dragged;
    private Point _pressed;

    public HexMap()
    {
        ClipToBounds = true;
        Focusable = true;
        Background = Brushes.Black;
        _terrain = new Layer(DrawTerrain);
        _overlay = new Layer(DrawOverlay);
        Children.Add(_terrain);
        Children.Add(_overlay);
    }

    public Hex? FocusedHex { get; private set; }

    /// <summary>Raised for a tap, click or Enter on an existing cell.</summary>
    public event Action<Hex>? Activated;

    /// <summary>Screen position of a cell centre in this control; a hook for UI tests.</summary>
    public Point CenterOf(Hex hex) => World(hex) * _zoom + _offset;

    public Hex? HexAt(Point screen)
    {
        if (!new Rect(Bounds.Size).Contains(screen)) return null;
        var world = (screen - _offset) / _zoom;
        var r = world.Y / (1.5 * Size);
        var q = world.X / Width3 - r / 2;
        var s = -q - r;
        double rq = Math.Round(q), rr = Math.Round(r), rs = Math.Round(s);
        double dq = Math.Abs(rq - q), dr = Math.Abs(rr - r), ds = Math.Abs(rs - s);
        if (dq > dr && dq > ds) rq = -rr - rs;
        else if (dr > ds) rr = -rq - rs;
        var hex = new Hex((int)rq, (int)rr);
        return _cells.ContainsKey(hex) ? hex : null;
    }

    public void Show(MatchController controller)
    {
        _controller = controller;
        if (controller.Flow.View is { } view && !Equals(view.Cells, _shownCells))
        {
            _shownCells = view.Cells;
            _cells = view.Cells.ToDictionary(c => c.Hex);
            Invalidate();
        }
        if (controller.Flow.View is { } current && (!ReferenceEquals(_focusFlow, controller.Flow) || FocusedHex is null))
        {
            _focusFlow = controller.Flow;
            FocusedHex = current.Units
                .Where(unit => unit.Owner is Fact<SeatId>.KnownCase(var owner) && owner == current.SeatId && !Units.IsDestroyed(unit))
                .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)
                .Select(unit => unit.Location is Fact<UnitLocation>.KnownCase(UnitLocation.MapCellCase(var hex)) ? (Hex?)hex : null)
                .FirstOrDefault(hex => hex is not null);
        }
        _overlay.InvalidateVisual();
    }

    public void Fit()
    {
        if (_cells.Count == 0 || Bounds.Width <= 0 || Bounds.Height <= 0) return;
        var points = _cells.Keys.Select(World).ToArray();
        var min = new Point(points.Min(p => p.X) - Width3 / 2, points.Min(p => p.Y) - Size);
        var max = new Point(points.Max(p => p.X) + Width3 / 2, points.Max(p => p.Y) + Size);
        _zoom = Math.Min(Bounds.Width / (max.X - min.X), Bounds.Height / (max.Y - min.Y));
        _offset = new Vector(Bounds.Width / 2, Bounds.Height / 2) - new Vector(min.X + max.X, min.Y + max.Y) / 2 * _zoom;
        _fitted = true;
        Redraw();
    }

    public void ZoomAt(Point anchor, double factor)
    {
        var next = Math.Clamp(_zoom * factor, 0.3, 4);
        _offset = (Vector)anchor - ((Vector)anchor - _offset) * (next / _zoom);
        _zoom = next;
        Redraw();
    }

    private void Invalidate()
    {
        if (!_fitted) Fit();
        Redraw();
    }

    private void Redraw()
    {
        _terrain.InvalidateVisual();
        _overlay.InvalidateVisual();
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        Fit();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Focus();
        var position = e.GetPosition(this);
        if (_pointers.Count == 0)
        {
            _pressed = position;
            _dragged = false;
        }
        else _dragged = true;
        _pointers[e.Pointer] = position;
        e.Pointer.Capture(this);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!_pointers.TryGetValue(e.Pointer, out var last)) return;
        var position = e.GetPosition(this);
        if (_pointers.Count == 2)
        {
            var other = _pointers.First(p => p.Key != e.Pointer).Value;
            var before = Point.Distance(last, other);
            if (before > 0) ZoomAt(other + (position - other) / 2, Point.Distance(position, other) / before);
        }
        else if (_dragged || Point.Distance(position, _pressed) > DragThreshold)
        {
            _offset += position - (_dragged ? last : _pressed);
            _dragged = true;
            Redraw();
        }
        _pointers[e.Pointer] = position;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_pointers.Remove(e.Pointer)) return;
        e.Pointer.Capture(null);
        if (!_dragged && e.InitialPressMouseButton == MouseButton.Left && HexAt(e.GetPosition(this)) is { } hex)
            Activate(hex);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _pointers.Remove(e.Pointer);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        ZoomAt(e.GetPosition(this), Math.Pow(1.15, e.Delta.Y));
        e.Handled = true;
    }

    public void Activate(Hex hex)
    {
        FocusedHex = hex;
        _overlay.InvalidateVisual();
        Activated?.Invoke(hex);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var focus = FocusedHex ?? _cells.Keys.FirstOrDefault();
        if (focus is null) return;
        var center = new Point(Bounds.Width / 2, Bounds.Height / 2);
        switch (e.Key)
        {
            case Key.Left: Move(new Hex(focus.Q - 1, focus.R)); break;
            case Key.Right: Move(new Hex(focus.Q + 1, focus.R)); break;
            // Same odd-r column in the neighbouring row.
            case Key.Up: Move(new Hex(focus.Q + ((focus.R & 1) == 0 ? 1 : 0), focus.R - 1)); break;
            case Key.Down: Move(new Hex(focus.Q - ((focus.R & 1) == 0 ? 0 : 1), focus.R + 1)); break;
            case Key.Enter: Activate(focus); break;
            case Key.Add or Key.OemPlus: ZoomAt(center, 1.2); break;
            case Key.Subtract or Key.OemMinus: ZoomAt(center, 1 / 1.2); break;
            case Key.D0 or Key.NumPad0: Fit(); break;
            default: return;
        }
        e.Handled = true;
    }

    private void Move(Hex next)
    {
        if (!_cells.ContainsKey(next)) return;
        FocusedHex = next;
        var screen = CenterOf(next);
        if (!new Rect(Bounds.Size).Deflate(Size * _zoom).Contains(screen))
        {
            _offset += new Point(Bounds.Width / 2, Bounds.Height / 2) - screen;
            _terrain.InvalidateVisual();
        }
        _overlay.InvalidateVisual();
    }

    private static Point World(Hex hex) => new(Width3 * (hex.Q + hex.R / 2.0), 1.5 * Size * hex.R);

    private static StreamGeometry Shape(Point center, double radius)
    {
        var geometry = new StreamGeometry();
        using var context = geometry.Open();
        for (var i = 0; i < 6; i++)
        {
            var angle = Math.PI / 180 * (60 * i - 30);
            var point = center + new Point(radius * Math.Cos(angle), radius * Math.Sin(angle));
            if (i == 0) context.BeginFigure(point, true);
            else context.LineTo(point);
        }
        context.EndFigure(true);
        return geometry;
    }

    private static void Text(DrawingContext context, string text, Point center, double size, IBrush brush)
    {
        var formatted = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            Typeface.Default, size, brush);
        context.DrawText(formatted, center - new Point(formatted.Width / 2, formatted.Height / 2));
    }

    private void DrawTerrain(DrawingContext context)
    {
        var edge = new Pen(Brushes.Black, 1);
        using var camera = context.PushTransform(Camera);
        foreach (var cell in _cells.Values)
        {
            var id = cell.TerrainId.Value;
            var (color, mark) = id[(id.LastIndexOf('-') + 1)..] switch
            {
                "forest" => (Color.Parse("#2f5d34"), "Wald"),
                "ridge" => (Color.Parse("#7a684c"), "Kamm"),
                "urban" => (Color.Parse("#6b6b75"), "Stadt"),
                "marsh" => (Color.Parse("#3d6b6b"), "Sumpf"),
                _ => (Color.Parse("#8c9a63"), ""),
            };
            var center = World(cell.Hex);
            context.DrawGeometry(new SolidColorBrush(color), edge, Shape(center, Size));
            if (mark.Length > 0) Text(context, mark, center + new Point(0, Size * 0.6), 7, Brushes.White);
        }
    }

    private void DrawOverlay(DrawingContext context)
    {
        if (_controller?.Flow is not { View: { } view } flow) return;
        using var camera = context.PushTransform(Camera);

        var area = _controller.Overlay switch
        {
            AreaResult.MovementCase movement => movement.Cells.Select(c => c.Hex),
            AreaResult.WeaponRangeCase range => range.Cells,
            _ => [],
        };
        var fill = new SolidColorBrush(_controller.Overlay is AreaResult.WeaponRangeCase
            ? Color.Parse("#55ff6a4d") : Color.Parse("#554db8ff"));
        foreach (var hex in area) context.DrawGeometry(fill, null, Shape(World(hex), Size - 2));

        if (flow.Preview is ActionPreview.Move { Legality: MovementLegality.LegalCase legal })
        {
            var pen = new Pen(Brushes.Yellow, 4);
            // The host path starts at the first entered cell, not at the unit's origin.
            var from = view.Units.FirstOrDefault(u => u.Id == flow.SelectedUnit) is { } mover ? Units.HexOf(mover) : null;
            foreach (var to in legal.Preview.Path)
            {
                if (from is not null) context.DrawLine(pen, World(from), World(to));
                from = to;
            }
            context.DrawEllipse(Brushes.Yellow, null, World(legal.Preview.End), 5, 5);
        }

        foreach (var wreck in view.Wrecks) Text(context, "Wrack", World(wreck.Hex), 9, Brushes.Black);

        foreach (var group in view.Units.Where(u => !Units.IsDestroyed(u) && Units.HexOf(u) is not null)
            .GroupBy(u => Units.HexOf(u)!))
        {
            var unit = group.FirstOrDefault(u => u.Id == flow.SelectedUnit) ?? group.First();
            var center = World(group.Key);
            var body = Units.OwnerOf(unit) == MatchController.SeatA ? Color.Parse("#1f4fa8") : Color.Parse("#a8321f");
            context.DrawEllipse(new SolidColorBrush(body),
                new Pen(unit.Id == flow.SelectedUnit ? Brushes.Yellow : Brushes.White,
                    unit.Id == flow.SelectedUnit ? 4 : 1), center, Size * 0.62, Size * 0.62);
            var label = Texts.Short(unit) + (Units.IsDisabled(unit) ? " D" : "") + (group.Count() > 1 ? $" +{group.Count() - 1}" : "");
            Text(context, label, center, 11, Brushes.White);
        }

        if (flow.Preview?.Command is Command.AttackCase { Target: TargetRef.UnitCase target }
            && view.Units.FirstOrDefault(u => u.Id == target.UnitId) is { } aimed && Units.HexOf(aimed) is { } at)
            context.DrawGeometry(null, new Pen(Brushes.OrangeRed, 4), Shape(World(at), Size - 1));

        if (FocusedHex is { } focus)
            context.DrawGeometry(null, new Pen(Brushes.White, 2, DashStyle.Dash), Shape(World(focus), Size - 4));
    }

    private Matrix Camera => Matrix.CreateScale(_zoom, _zoom) * Matrix.CreateTranslation(_offset.X, _offset.Y);

    private sealed class Layer : Control
    {
        private readonly Action<DrawingContext> _draw;

        public Layer(Action<DrawingContext> draw)
        {
            _draw = draw;
            IsHitTestVisible = false;
        }

        public override void Render(DrawingContext context) => _draw(context);
    }
}
