using Expr.Core;

namespace Expr.Tests;

public class LexerTests
{
    private readonly Lexer _lexer = new();

    [Fact]
    public void Tokenizes_numbers_operators_and_parentheses()
    {
        var kinds = _lexer.Tokenize("(12 + 3) * 4").Select(t => t.Kind);

        Assert.Equal(
            [TokenKind.LeftParen, TokenKind.Number, TokenKind.Plus, TokenKind.Number, TokenKind.RightParen,
             TokenKind.Star, TokenKind.Number, TokenKind.End],
            kinds);
    }

    [Fact]
    public void Ignores_whitespace_and_records_one_based_positions()
    {
        var tokens = _lexer.Tokenize("  7+ 8");

        Assert.Equal(3, tokens[0].Position);
        Assert.Equal(4, tokens[1].Position);
        Assert.Equal(6, tokens[2].Position);
    }

    [Fact]
    public void Unknown_character_reports_position()
    {
        var ex = Assert.Throws<ExpressionException>(() => _lexer.Tokenize("2 $ 3"));

        Assert.Equal(3, ex.Position);
        Assert.Contains("«$»", ex.Message);
    }
}
