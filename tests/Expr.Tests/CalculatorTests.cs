using Expr.Core;

namespace Expr.Tests;

public class CalculatorTests
{
    private readonly IExpressionAnalyzer _analyzer = new ExpressionAnalyzer(
        new Lexer(), new Parser(), new Evaluator(), new DerivationBuilder());

    [Theory]
    [InlineData("2 + 3 * 4", 14)]
    [InlineData("(2 + 3) * 4", 20)]
    [InlineData("8 - 3 - 2", 3)]
    [InlineData("100 / 10 / 5", 2)]
    [InlineData("2 * (3 + 4) * 5", 70)]
    [InlineData("((7))", 7)]
    [InlineData("42", 42)]
    public void Evaluates_valid_expressions(string expression, decimal expected)
    {
        Assert.Equal(expected, _analyzer.Analyze(expression).Value);
    }

    [Theory]
    [InlineData("", "Introduceți o expresie")]
    [InlineData("2 +", "La sfârșitul expresiei")]
    [InlineData("(2 + 3", "Lipsește «)» pentru paranteza deschisă la poziția 1")]
    [InlineData("2 3", "Poziția 3: aștept un operator")]
    [InlineData("2 $ 3", "Caracter necunoscut «$»")]
    [InlineData(") 2", "Poziția 1: aștept un număr sau «(»")]
    [InlineData("2 )", "Poziția 3")]
    [InlineData("5 / 0", "Împărțire la zero")]
    [InlineData("99999999999999999999999999999999", "prea mare")]
    public void Reports_clear_errors(string expression, string expectedFragment)
    {
        var ex = Assert.Throws<ExpressionException>(() => _analyzer.Analyze(expression));

        Assert.Contains(expectedFragment, ex.Message);
    }

    [Fact]
    public void Multiplication_is_deeper_in_tree_than_addition()
    {
        var tree = _analyzer.Analyze("2 + 3 * 4").Tree;

        // E → E + T, iar T-ul din dreapta conține înmulțirea
        Assert.Equal("E", tree.Symbol);
        Assert.Equal("+", tree.Children[1].Symbol);
        Assert.Equal(3, tree.Children[2].Children.Count);
        Assert.Equal("*", tree.Children[2].Children[1].Symbol);
    }

    [Fact]
    public void Derivation_matches_the_worked_example()
    {
        var steps = _analyzer.Analyze("2 + 3 * 4").Derivation;

        Assert.Equal(9, steps.Count);
        Assert.Equal("E → E + T", steps[0].Rule);
        Assert.Equal("F → n (2)", steps[3].Rule);
        Assert.Equal("T → T * F", steps[4].Rule);
        Assert.Equal("2 + 3 * 4", string.Join(' ', steps[^1].Form));
        Assert.Null(steps[^1].Rule);
    }

    [Fact]
    public void Tree_renderer_draws_all_nodes()
    {
        var tree = _analyzer.Analyze("1+2").Tree;

        var text = new TextTreeRenderer().Render(tree);

        Assert.StartsWith("E", text);
        Assert.Contains("└── T", text);
        Assert.Contains("├── +", text);
    }
}
