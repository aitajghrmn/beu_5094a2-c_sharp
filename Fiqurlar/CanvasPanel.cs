using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Fiqurlar;

public enum ToolType
{
    Select,
    Rectangle,
    Ellipse,
    Triangle,
    Line
}

/// <summary>Fiqurların çəkildiyi və mouse ilə dəyişdirildiyi panel.</summary>
public class CanvasPanel : Panel
{
    private const int HandleSize = 8;

    private enum DragMode { None, Creating, Moving, Resizing }

    public List<ShapeItem> Shapes { get; private set; } = new();
    public ShapeItem? Selected { get; private set; }
    public ToolType Tool { get; set; } = ToolType.Select;

    // Yeni çəkilən fiqurlar üçün standart dəyərlər
    public Color DefaultOutline { get; set; } = Color.Red;
    public Color DefaultFill { get; set; } = Color.White;
    public bool DefaultFilled { get; set; }
    public int DefaultWidth { get; set; } = 3;

    public event EventHandler? SelectionChanged;
    public event EventHandler? ToolFinished;
    public event EventHandler? Changed;

    private DragMode _mode = DragMode.None;
    private Point _startPoint;
    private Rectangle _origBounds;
    private int _activeHandle = -1;

    public CanvasPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    // ---------- Ümumi metodlar ----------

    public void LoadShapes(List<ShapeItem> shapes)
    {
        Shapes = shapes;
        SetSelected(null);
        Invalidate();
    }

    public void ClearAll()
    {
        Shapes.Clear();
        SetSelected(null);
        Invalidate();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void DeleteSelected()
    {
        if (Selected == null) return;
        Shapes.Remove(Selected);
        SetSelected(null);
        Invalidate();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void ApplyOutline(Color c)
    {
        DefaultOutline = c;
        if (Selected != null)
        {
            Selected.OutlineColor = c;
            Invalidate();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ApplyFill(Color c)
    {
        DefaultFill = c;
        if (Selected != null)
        {
            Selected.FillColor = c;
            Invalidate();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ApplyFilled(bool filled)
    {
        DefaultFilled = filled;
        if (Selected != null)
        {
            Selected.Filled = filled;
            Invalidate();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ApplyWidth(int width)
    {
        DefaultWidth = width;
        if (Selected != null)
        {
            Selected.LineWidth = width;
            Invalidate();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void ExportPng(string path)
    {
        using var bmp = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var s in Shapes) s.Draw(g);
        }
        bmp.Save(path, ImageFormat.Png);
    }

    // ---------- Seçim ----------

    private void SetSelected(ShapeItem? item)
    {
        if (Selected == item) return;
        Selected = item;
        Invalidate();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    // ---------- Çəkmə ----------

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (var s in Shapes) s.Draw(g);

        if (Selected != null)
        {
            var r = Selected.Bounds;
            using var dashed = new Pen(Color.RoyalBlue, 1) { DashStyle = DashStyle.Dash };
            g.DrawRectangle(dashed, Rectangle.Inflate(r, 3, 3));

            using var fill = new SolidBrush(Color.White);
            using var border = new Pen(Color.RoyalBlue, 1);
            foreach (var h in GetHandleRects(r))
            {
                g.FillRectangle(fill, h);
                g.DrawRectangle(border, h);
            }
        }
    }

    // ---------- Tutacaqlar (resize nöqtələri) ----------

    private static Rectangle[] GetHandleRects(Rectangle r)
    {
        int cx = r.Left + r.Width / 2;
        int cy = r.Top + r.Height / 2;
        var pts = new[]
        {
            new Point(r.Left, r.Top),   // 0 sol-yuxarı
            new Point(cx, r.Top),       // 1 yuxarı
            new Point(r.Right, r.Top),  // 2 sağ-yuxarı
            new Point(r.Right, cy),     // 3 sağ
            new Point(r.Right, r.Bottom), // 4 sağ-aşağı
            new Point(cx, r.Bottom),    // 5 aşağı
            new Point(r.Left, r.Bottom),  // 6 sol-aşağı
            new Point(r.Left, cy)       // 7 sol
        };
        return pts
            .Select(p => new Rectangle(p.X - HandleSize / 2, p.Y - HandleSize / 2, HandleSize, HandleSize))
            .ToArray();
    }

    private int HitHandle(Point p)
    {
        if (Selected == null) return -1;
        var rects = GetHandleRects(Selected.Bounds);
        for (int i = 0; i < rects.Length; i++)
        {
            if (Rectangle.Inflate(rects[i], 2, 2).Contains(p)) return i;
        }
        return -1;
    }

    private static Cursor CursorForHandle(int h) => h switch
    {
        0 or 4 => Cursors.SizeNWSE,
        2 or 6 => Cursors.SizeNESW,
        1 or 5 => Cursors.SizeNS,
        3 or 7 => Cursors.SizeWE,
        _ => Cursors.Default
    };

    private static Rectangle FromPoints(Point a, Point b)
    {
        return Rectangle.FromLTRB(
            Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
            Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
    }

    private static Rectangle ResizeRect(Rectangle o, int handle, Point m)
    {
        int l = o.Left, t = o.Top, r = o.Right, b = o.Bottom;
        switch (handle)
        {
            case 0: l = m.X; t = m.Y; break;
            case 1: t = m.Y; break;
            case 2: r = m.X; t = m.Y; break;
            case 3: r = m.X; break;
            case 4: r = m.X; b = m.Y; break;
            case 5: b = m.Y; break;
            case 6: l = m.X; b = m.Y; break;
            case 7: l = m.X; break;
        }
        return Rectangle.FromLTRB(
            Math.Min(l, r), Math.Min(t, b),
            Math.Max(l, r), Math.Max(t, b));
    }

    // ---------- Mouse hadisələri ----------

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;

        // 1) Yeni fiqur çəkmək
        if (Tool != ToolType.Select)
        {
            var type = Tool switch
            {
                ToolType.Rectangle => ShapeType.Rectangle,
                ToolType.Ellipse => ShapeType.Ellipse,
                ToolType.Triangle => ShapeType.Triangle,
                _ => ShapeType.Line
            };

            var item = new ShapeItem
            {
                Type = type,
                Bounds = new Rectangle(e.Location, Size.Empty),
                OutlineColor = DefaultOutline,
                FillColor = DefaultFill,
                Filled = DefaultFilled,
                LineWidth = DefaultWidth
            };
            Shapes.Add(item);
            SetSelected(item);
            _mode = DragMode.Creating;
            _startPoint = e.Location;
            return;
        }

        // 2) Seçilmiş fiqurun tutacağı → ölçünü dəyiş
        int h = HitHandle(e.Location);
        if (h >= 0 && Selected != null)
        {
            _mode = DragMode.Resizing;
            _activeHandle = h;
            _origBounds = Selected.Bounds;
            return;
        }

        // 3) Fiqur seç və yerini dəyiş
        var hit = Shapes.LastOrDefault(s => s.HitTest(e.Location));
        SetSelected(hit);
        if (hit != null)
        {
            _mode = DragMode.Moving;
            _startPoint = e.Location;
            _origBounds = hit.Bounds;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        switch (_mode)
        {
            case DragMode.Creating:
                if (Selected != null)
                {
                    Selected.Bounds = FromPoints(_startPoint, e.Location);
                    if (Selected.Type == ShapeType.Line)
                        Selected.Flip = (e.X < _startPoint.X) != (e.Y < _startPoint.Y);
                    Invalidate();
                }
                break;

            case DragMode.Moving:
                if (Selected != null)
                {
                    int dx = e.X - _startPoint.X;
                    int dy = e.Y - _startPoint.Y;
                    var r = _origBounds;
                    r.Offset(dx, dy);
                    Selected.Bounds = r;
                    Invalidate();
                }
                break;

            case DragMode.Resizing:
                if (Selected != null)
                {
                    Selected.Bounds = ResizeRect(_origBounds, _activeHandle, e.Location);
                    Invalidate();
                }
                break;

            default:
                UpdateCursor(e.Location);
                break;
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;

        var oldMode = _mode;
        _mode = DragMode.None;
        _activeHandle = -1;

        if (oldMode == DragMode.Creating)
        {
            // Çox kiçik (təsadüfi klik) fiqurları sil
            if (Selected != null && Selected.Width < 3 && Selected.Height < 3)
            {
                Shapes.Remove(Selected);
                SetSelected(null);
            }
            else
            {
                Changed?.Invoke(this, EventArgs.Empty);
            }
            Tool = ToolType.Select;
            ToolFinished?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
        else if (oldMode == DragMode.Moving || oldMode == DragMode.Resizing)
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void UpdateCursor(Point p)
    {
        if (Tool != ToolType.Select)
        {
            Cursor = Cursors.Cross;
            return;
        }

        int h = HitHandle(p);
        if (h >= 0)
        {
            Cursor = CursorForHandle(h);
            return;
        }

        Cursor = Shapes.Any(s => s.HitTest(p)) ? Cursors.SizeAll : Cursors.Default;
    }
}
