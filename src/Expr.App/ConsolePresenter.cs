using Expr.Core;

namespace Expr.App;

/// <summary>Afișează rezultatele analizei în consolă. Nu conține logică de calcul.</summary>
public sealed class ConsolePresenter(ITreeRenderer treeRenderer, TextWriter output)
{
    public void ShowAnalysis(Analysis analysis)
    {
        output.WriteLine("Tokeni:");
        output.WriteLine("  " + string.Join("  ", analysis.Tokens
            .Where(t => t.Kind != TokenKind.End)
            .Select(t => t.Kind == TokenKind.Number ? $"n({t.Text})" : t.Text)));

        output.WriteLine();
        output.WriteLine("Arbore de derivare:");
        foreach (var line in treeRenderer.Render(analysis.Tree).Split('\n'))
            output.WriteLine("  " + line.TrimEnd('\r'));

        output.WriteLine();
        output.WriteLine("Derivare stângă:");
        ShowDerivation(analysis.Derivation);

        output.WriteLine();
        output.WriteLine($"Rezultat: {analysis.Value}");
    }

    public void ShowError(string expression, ExpressionException error)
    {
        if (error.Position is { } position)
        {
            output.WriteLine("  " + expression);
            output.WriteLine("  " + new string(' ', Math.Max(0, position - 1)) + "^");
        }

        output.WriteLine($"Eroare: {error.Message}");
    }

    private void ShowDerivation(IReadOnlyList<DerivationStep> steps)
    {
        var width = steps.Max(s => string.Join(' ', s.Form).Length);

        for (var i = 0; i < steps.Count; i++)
        {
            var form = string.Join(' ', steps[i].Form).PadRight(width);
            var rule = steps[i].Rule ?? "(doar terminale: derivarea s-a încheiat)";
            output.WriteLine($"  {i + 1,2}. {form}   {rule}");
        }
    }
}
