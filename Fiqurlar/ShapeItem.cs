using System.Drawing.Drawing2D;
using System.Text.Json.Serialization;

namespace Fiqurlar;

public enum ShapeType
{
    Rectangle,
    Ellipse,
    Triangle,
    Line
}

/// <summary>Bir fiqurun bütün məlumatları (ölçü, rəng, qalınlıq). JSON olaraq saxlanılır.</summary>
public class ShapeItem
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ShapeType Type { get; set; }

    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public int OutlineArgb { get; set; } = Color.Black.ToArgb();
    public int FillArgb { get; set; } = Color.White.ToArgb();
    public bool Filled { get; set; }
    public int LineWidth { get; set; } = 3;

    /// <summary>Yalnız xətt üçün: true olsa sol-alt → sağ-üst çəkilir.</summary>
    public bool Flip { get; set; }

    [JsonIgnore]
    public Rectangle Bounds
    {
        get => new Rectangle(X, Y, Width, Height);
        set
        {
            X = value.X;
            Y = value.Y;
            Width = value.Width;
            Height = value.Height;
        }
    }

    [JsonIgnore]
    public Color OutlineColor
    {
        get => Color.FromArgb(OutlineArgb);
        set => OutlineArgb = value.ToArgb();
    }

    [JsonIgnore]
    public Color FillColor
    {
        get => Color.FromArgb(FillArgb);
        set => FillArgb = value.ToArgb();
    }

    private (Point, Point) GetLinePoints()
    {
        var r = Bounds;
        return Flip
            ? (new Point(r.Left, r.Bottom), new Point(r.Right, r.Top))
            : (new Point(r.Left, r.Top), new Point(r.Right, r.Bottom));
    }

    private Point[] GetTrianglePoints()
    {
        var r = Bounds;
        return new[]
        {
            new Point(r.Left + r.Width / 2, r.Top),
            new Point(r.Right, r.Bottom),
            new Point(r.Left, r.Bottom)
        };
    }

    public void Draw(Graphics g)
    {
        using var pen = new Pen(OutlineColor, LineWidth) { LineJoin = LineJoin.Round };
        using var brush = new SolidBrush(FillColor);
        var r = Bounds;

        switch (Type)
        {
            case ShapeType.Line:
                {
                    var (a, b) = GetLinePoints();
                    g.DrawLine(pen, a, b);
                    break;
                }
            case ShapeType.Rectangle:
                {
                    if (Filled) g.FillRectangle(brush, r);
                    g.DrawRectangle(pen, r);
                    break;
                }
            case ShapeType.Ellipse:
                {
                    if (Filled) g.FillEllipse(brush, r);
                    g.DrawEllipse(pen, r);
                    break;
                }
            case ShapeType.Triangle:
                {
                    var pts = GetTrianglePoints();
                    if (Filled) g.FillPolygon(brush, pts);
                    g.DrawPolygon(pen, pts);
                    break;
                }
        }
    }

    /// <summary>Mouse bu fiqurun üstündədirmi?</summary>
    public bool HitTest(Point p)
    {
        int tol = Math.Max(4, LineWidth / 2 + 3);
        var r = Bounds;

        switch (Type)
        {
            case ShapeType.Line:
                {
                    var (a, b) = GetLinePoints();
                    return DistanceToSegment(p, a, b) <= tol;
                }
            case ShapeType.Rectangle:
                {
                    var big = Rectangle.Inflate(r, tol, tol);
                    return big.Contains(p);
                }
            case ShapeType.Ellipse:
                {
                    using var path = new GraphicsPath();
                    path.AddEllipse(Rectangle.Inflate(r, tol, tol));
                    return path.IsVisible(p);
                }
            case ShapeType.Triangle:
                {
                    using var path = new GraphicsPath();
                    path.AddPolygon(GetTrianglePoints());
                    using var pen = new Pen(Color.Black, tol * 2);
                    return path.IsVisible(p) || path.IsOutlineVisible(p, pen);
                }
        }
        return false;
    }

    private static double DistanceToSegment(Point p, Point a, Point b)
    {
        double dx = b.X - a.X;
        double dy = b.Y - a.Y;
        double lenSq = dx * dx + dy * dy;
        if (lenSq == 0) return Math.Sqrt((p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y));

        double t = ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / lenSq;
        t = Math.Max(0, Math.Min(1, t));
        double px = a.X + t * dx;
        double py = a.Y + t * dy;
        return Math.Sqrt((p.X - px) * (p.X - px) + (p.Y - py) * (p.Y - py));
    }
}
