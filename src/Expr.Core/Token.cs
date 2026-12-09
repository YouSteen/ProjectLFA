namespace Expr.Core;

public enum TokenKind
{
    Number,
    Plus,
    Minus,
    Star,
    Slash,
    LeftParen,
    RightParen,
    End
}

/// <param name="Position">Poziția în text, numerotată de la 1.</param>
public sealed record Token(TokenKind Kind, string Text, int Position);
