namespace Expr.Core;

/// <summary>Parcurgeri ale arborelui de derivare, folosite de interfață pentru animație.</summary>
public static class TreeTraversal
{
    /// <summary>Părintele înaintea copiilor. Pentru neterminale = ordinea derivării stângi.</summary>
    public static IEnumerable<ParseNode> Preorder(ParseNode node)
    {
        yield return node;
        foreach (var child in node.Children)
            foreach (var descendant in Preorder(child))
                yield return descendant;
    }

    /// <summary>Copiii înaintea părintelui. Ordinea în care se calculează valorile.</summary>
    public static IEnumerable<ParseNode> Postorder(ParseNode node)
    {
        foreach (var child in node.Children)
            foreach (var descendant in Postorder(child))
                yield return descendant;
        yield return node;
    }

    public static IEnumerable<ParseNode> Leaves(ParseNode node) =>
        Preorder(node).Where(n => n.IsTerminal);
}
