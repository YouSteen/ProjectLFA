using Expr.Core;
using Expr.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

// Compoziția dependențelor: componentele cer interfețe, nu clase concrete.
builder.Services.AddSingleton<ILexer, Lexer>();
builder.Services.AddSingleton<IParser, Parser>();
builder.Services.AddSingleton<IEvaluator, Evaluator>();
builder.Services.AddSingleton<IDerivationBuilder, DerivationBuilder>();
builder.Services.AddSingleton<IExpressionAnalyzer, ExpressionAnalyzer>();

await builder.Build().RunAsync();
