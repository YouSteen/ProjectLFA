using System.Text;

namespace Expr.Core;

public interface ITreeRenderer
{
    string Render(ParseNode root);
}

/// <summary>Desenează arborele ca text, cu linii de tip „tree”.</summary>
public sealed class TextTreeRenderer : ITreeRenderer
{
    public string Render(ParseNode root)
    {
        var sb = new StringBuilder();
        sb.AppendLine(root.Symbol);
        AppendChildren(root, "", sb);
        return sb.ToString().TrimEnd();
    }

    private static void AppendChildren(ParseNode node, string prefix, StringBuilder sb)
    {
        for (var i = 0; i < node.Children.Count; i++)
        {
            var isLast = i == node.Children.Count - 1;
            var child = node.Children[i];

            sb.Append(prefix).Append(isLast ? "└── " : "├── ").AppendLine(child.Symbol);
            AppendChildren(child, prefix + (isLast ? "    " : "│   "), sb);
        }
    }
}
