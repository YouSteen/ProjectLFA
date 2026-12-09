# Calculator de expresii cu arbore de derivare

Proiect de laborator (Limbaje Formale și Automate), în C# / .NET 8.

Gramatica:

```
E → E + T | E - T | T
T → T * F | T / F | F
F → ( E ) | n
```

## Structura

| Proiect | Rol |
|---|---|
| `src/Expr.Core` | Lexer, Parser recursiv-descendent, Evaluator, DerivationBuilder (fără interfață grafică) |
| `src/Expr.Web` | Interfață Blazor WebAssembly: arborele se construiește și se evaluează pas cu pas |
| `src/Expr.App` | Aplicație consolă |
| `tests/Expr.Tests` | Teste xUnit |

## Rulare

Interfața web (local sau în Codespaces):

```
dotnet run --project src/Expr.Web
```

apoi deschide http://localhost:5080.

Consola și testele:

```
dotnet run --project src/Expr.App -- "2 + 3 * 4"
dotnet test
```

## Publicare

La fiecare push pe `main`, workflow-ul `pages.yml` publică interfața web pe GitHub Pages
(în Settings → Pages, sursa trebuie să fie „GitHub Actions”).
