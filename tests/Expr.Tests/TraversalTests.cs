using Expr.Core;

namespace Expr.Tests;

public class TraversalTests
{
    private readonly IExpressionAnalyzer _analyzer = new ExpressionAnalyzer(
        new Lexer(), new Parser(), new Evaluator(), new DerivationBuilder());

    [Fact]
    public void Preorder_of_nonterminals_matches_derivation_rules()
    {
        var analysis = _analyzer.Analyze("2 + 3 * 4");

        var nonterminals = TreeTraversal.Preorder(analysis.Tree).Count(n => !n.IsTerminal);

        // fiecare neterminal e înlocuit exact o dată; ultimul rând al derivării nu are regulă
        Assert.Equal(analysis.Derivation.Count - 1, nonterminals);
    }

    [Fact]
    public void Postorder_ends_with_root_and_leaves_are_in_text_order()
    {
        var tree = _analyzer.Analyze("(1 + 2) * 3").Tree;

        Assert.Same(tree, TreeTraversal.Postorder(tree).Last());
        Assert.Equal("( 1 + 2 ) * 3", string.Join(' ', TreeTraversal.Leaves(tree).Select(l => l.Symbol)));
    }
}
