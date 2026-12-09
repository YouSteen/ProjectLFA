namespace Expr.Core;

/// <summary>Nod al arborelui de derivare: neterminal (E, T, F) sau terminal (frunză cu token).</summary>
public sealed class ParseNode
{
    public string Symbol { get; }
    public IReadOnlyList<ParseNode> Children { get; }
    public Token? Token { get; }
    public bool IsTerminal => Token is not null;

    public ParseNode(string symbol, IReadOnlyList<ParseNode> children)
    {
        Symbol = symbol;
        Children = children;
    }

    private ParseNode(Token token)
    {
        Symbol = token.Text;
        Children = Array.Empty<ParseNode>();
        Token = token;
    }

    public static ParseNode Terminal(Token token) => new(token);
}
