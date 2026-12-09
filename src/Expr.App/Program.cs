using System.Text;
using Expr.App;
using Expr.Core;

Console.OutputEncoding = Encoding.UTF8;

// Compoziția dependențelor, într-un singur loc.
IExpressionAnalyzer analyzer = new ExpressionAnalyzer(
    new Lexer(),
    new Parser(),
    new Evaluator(),
    new DerivationBuilder());
var presenter = new ConsolePresenter(new TextTreeRenderer(), Console.Out);

void Process(string expression)
{
    try
    {
        presenter.ShowAnalysis(analyzer.Analyze(expression));
    }
    catch (ExpressionException ex)
    {
        presenter.ShowError(expression, ex);
    }
}

// Mod 1: expresia vine ca argument.
if (args.Length > 0)
{
    Process(string.Join(' ', args));
    return;
}

// Mod 2: buclă interactivă.
Console.WriteLine("Calculator de expresii. Scrie o expresie (ex: 2 + 3 * 4) sau «q» pentru ieșire.");
while (true)
{
    Console.Write("\n> ");
    var line = Console.ReadLine();

    if (line is null || line.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
        break;

    Process(line);
}
