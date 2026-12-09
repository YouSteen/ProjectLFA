using System.Globalization;
using Expr.Core;

namespace Expr.Web;

/// <summary>
/// Calculează pozițiile nodurilor: frunzele primesc x consecutiv, de la stânga la dreapta,
/// iar fiecare părinte se centrează deasupra copiilor. y = adâncimea × distanța dintre niveluri.
/// Se calculează o singură dată pe arborele complet, deci nodurile nu se mută în timpul animației.
/// </summary>
public sealed class TreeLayout
{
    public const double NodeW = 58;
    public const double NodeH = 44;
    private const double XGap = 72;
    private const double YGap = 80;
    private const double Padding = 16;

    private readonly Dictionary<ParseNode, (double X, double Y)> _positions = new();
    private int _leafIndex;
    private int _maxDepth;

    public TreeLayout(ParseNode root)
    {
        Place(root, 0);
        Width = Padding * 2 + NodeW + (_leafIndex - 1) * XGap;
        Height = Padding * 2 + NodeH + _maxDepth * YGap;
    }

    public IReadOnlyDictionary<ParseNode, (double X, double Y)> Positions => _positions;
    public double Width { get; }
    public double Height { get; }

    private double Place(ParseNode node, int depth)
    {
        _maxDepth = Math.Max(_maxDepth, depth);

        double x;
        if (node.Children.Count == 0)
        {
            x = _leafIndex++ * XGap;
        }
        else
        {
            var childXs = node.Children.Select(c => Place(c, depth + 1)).ToList();
            x = (childXs[0] + childXs[^1]) / 2;
        }

        _positions[node] = (Padding + NodeW / 2 + x, Padding + NodeH / 2 + depth * YGap);
        return x;
    }
}

public static class Format
{
    public static string Number(decimal value) => value.ToString("G29", CultureInfo.InvariantCulture);

    public static string Coord(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
