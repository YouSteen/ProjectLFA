namespace Expr.Core;

/// <param name="Form">Forma propozițională (simbolurile curente).</param>
/// <param name="ReplacedIndex">Indexul neterminalului înlocuit; null la forma finală.</param>
/// <param name="Rule">Regula aplicată; null la forma finală.</param>
public sealed record DerivationStep(IReadOnlyList<string> Form, int? ReplacedIndex, string? Rule);

public interface IDerivationBuilder
{
    IReadOnlyList<DerivationStep> Build(ParseNode root);
}

/// <summary>Construiește derivarea stângă din arbore: la fiecare pas se înlocuiește cel mai din stânga neterminal.</summary>
public sealed class DerivationBuilder : IDerivationBuilder
{
    public IReadOnlyList<DerivationStep> Build(ParseNode root)
    {
        var form = new List<ParseNode> { root };
        var steps = new List<DerivationStep>();

        while (true)
        {
            var index = form.FindIndex(n => !n.IsTerminal);
            var symbols = form.Select(n => n.Symbol).ToList();

            if (index < 0)
            {
                steps.Add(new DerivationStep(symbols, null, null));
                return steps;
            }

            var node = form[index];
            steps.Add(new DerivationStep(symbols, index, Describe(node)));

            form.RemoveAt(index);
            form.InsertRange(index, node.Children);
        }
    }

    private static string Describe(ParseNode node)
    {
        var right = string.Join(' ', node.Children.Select(Label));
        var rule = $"{node.Symbol} → {right}";

        // F → n: arătăm și numărul concret
        return node.Children is [{ Token.Kind: TokenKind.Number } number]
            ? $"{rule} ({number.Symbol})"
            : rule;
    }

    private static string Label(ParseNode child) =>
        child.Token?.Kind == TokenKind.Number ? "n" : child.Symbol;
}
