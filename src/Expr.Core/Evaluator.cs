using System.Globalization;

namespace Expr.Core;

public interface IEvaluator
{
    decimal Evaluate(ParseNode root);
}

/// <summary>
/// Calculează valoarea arborelui în postordine. Operatorii vin dintr-un tabel,
/// deci se pot adăuga operatori noi fără a modifica logica de parcurgere.
/// </summary>
public sealed class Evaluator : IEvaluator
{
    private readonly IReadOnlyDictionary<TokenKind, Func<decimal, decimal, decimal>> _operators;

    public Evaluator() : this(DefaultOperators)
    {
    }

    public Evaluator(IReadOnlyDictionary<TokenKind, Func<decimal, decimal, decimal>> operators)
    {
        _operators = operators;
    }

    public static IReadOnlyDictionary<TokenKind, Func<decimal, decimal, decimal>> DefaultOperators { get; } =
        new Dictionary<TokenKind, Func<decimal, decimal, decimal>>
        {
            [TokenKind.Plus] = (a, b) => a + b,
            [TokenKind.Minus] = (a, b) => a - b,
            [TokenKind.Star] = (a, b) => a * b,
            [TokenKind.Slash] = (a, b) => b == 0
                ? throw new ExpressionException("Împărțire la zero.")
                : a / b
        };

    public decimal Evaluate(ParseNode node)
    {
        if (node.IsTerminal)
            return ParseNumber(node.Token!);

        var c = node.Children;
        return c.Count switch
        {
            1 => Evaluate(c[0]),                                   // E → T, T → F, F → n
            3 when c[0].IsTerminal => Evaluate(c[1]),              // F → ( E )
            3 => Apply(c[1].Token!, Evaluate(c[0]), Evaluate(c[2])), // E → E op T, T → T op F
            _ => throw new InvalidOperationException($"Nod neașteptat: {node.Symbol}.")
        };
    }

    private decimal Apply(Token op, decimal left, decimal right)
    {
        try
        {
            return _operators[op.Kind](left, right);
        }
        catch (OverflowException)
        {
            throw new ExpressionException("Depășire: rezultatul este prea mare.", op.Position);
        }
    }

    private static decimal ParseNumber(Token token) =>
        decimal.TryParse(token.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ExpressionException($"Numărul «{token.Text}» este prea mare.", token.Position);
}
