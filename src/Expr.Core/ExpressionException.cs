namespace Expr.Core;

/// <summary>Eroare de lexer, parser sau evaluator. Poziția (de la 1) e opțională.</summary>
public sealed class ExpressionException : Exception
{
    public int? Position { get; }

    public ExpressionException(string message, int? position = null) : base(message)
    {
        Position = position;
    }
}
