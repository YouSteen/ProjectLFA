namespace Expr.Core;

public sealed record Analysis(
    IReadOnlyList<Token> Tokens,
    ParseNode Tree,
    IReadOnlyList<DerivationStep> Derivation,
    decimal Value);

public interface IExpressionAnalyzer
{
    Analysis Analyze(string expression);
}

/// <summary>Leagă etapele: text → tokeni → arbore → derivare + valoare.</summary>
public sealed class ExpressionAnalyzer(
    ILexer lexer,
    IParser parser,
    IEvaluator evaluator,
    IDerivationBuilder derivationBuilder) : IExpressionAnalyzer
{
    public Analysis Analyze(string expression)
    {
        var tokens = lexer.Tokenize(expression);
        var tree = parser.Parse(tokens);
        var derivation = derivationBuilder.Build(tree);
        var value = evaluator.Evaluate(tree);

        return new Analysis(tokens, tree, derivation, value);
    }
}
