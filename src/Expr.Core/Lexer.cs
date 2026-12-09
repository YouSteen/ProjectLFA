namespace Expr.Core;

public interface ILexer
{
    IReadOnlyList<Token> Tokenize(string text);
}

/// <summary>Transformă textul într-o listă de tokeni, terminată cu tokenul End.</summary>
public sealed class Lexer : ILexer
{
    private static readonly IReadOnlyDictionary<char, TokenKind> Symbols = new Dictionary<char, TokenKind>
    {
        ['+'] = TokenKind.Plus,
        ['-'] = TokenKind.Minus,
        ['*'] = TokenKind.Star,
        ['/'] = TokenKind.Slash,
        ['('] = TokenKind.LeftParen,
        [')'] = TokenKind.RightParen
    };

    public IReadOnlyList<Token> Tokenize(string text)
    {
        var tokens = new List<Token>();
        var i = 0;

        while (i < text.Length)
        {
            var c = text[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else if (char.IsAsciiDigit(c))
            {
                var start = i;
                while (i < text.Length && char.IsAsciiDigit(text[i])) i++;
                tokens.Add(new Token(TokenKind.Number, text[start..i], start + 1));
            }
            else if (Symbols.TryGetValue(c, out var kind))
            {
                tokens.Add(new Token(kind, c.ToString(), i + 1));
                i++;
            }
            else
            {
                throw new ExpressionException($"Caracter necunoscut «{c}» la poziția {i + 1}.", i + 1);
            }
        }

        tokens.Add(new Token(TokenKind.End, "", text.Length + 1));
        return tokens;
    }
}
