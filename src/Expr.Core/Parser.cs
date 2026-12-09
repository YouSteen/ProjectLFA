namespace Expr.Core;

public interface IParser
{
    ParseNode Parse(IReadOnlyList<Token> tokens);
}

/// <summary>
/// Parser recursiv-descendent pentru gramatica:
///   E → E + T | E - T | T
///   T → T * F | T / F | F
///   F → ( E ) | n
/// Recursivitatea la stânga e implementată ca buclă, dar arborele rezultat
/// respectă gramatica originală (asociativitate la stânga).
/// </summary>
public sealed class Parser : IParser
{
    public ParseNode Parse(IReadOnlyList<Token> tokens) => new Run(tokens).Execute();

    // Starea (poziția curentă) e într-un obiect separat, ca Parser să rămână fără stare.
    private sealed class Run(IReadOnlyList<Token> tokens)
    {
        private int _index;
        private Token Current => tokens[_index];

        public ParseNode Execute()
        {
            if (Current.Kind == TokenKind.End)
                throw new ExpressionException("Introduceți o expresie.");

            var root = ParseE();

            if (Current.Kind == TokenKind.RightParen)
                throw new ExpressionException(
                    $"Poziția {Current.Position}: paranteza «)» nu are pereche.", Current.Position);

            if (Current.Kind != TokenKind.End)
                throw new ExpressionException(
                    $"Poziția {Current.Position}: aștept un operator, am găsit «{Current.Text}».", Current.Position);

            return root;
        }

        private ParseNode ParseE() => ParseLeftAssociative("E", ParseT, TokenKind.Plus, TokenKind.Minus);

        private ParseNode ParseT() => ParseLeftAssociative("T", ParseF, TokenKind.Star, TokenKind.Slash);

        private ParseNode ParseF()
        {
            var start = Current;

            if (start.Kind == TokenKind.Number)
            {
                Advance();
                return new ParseNode("F", [ParseNode.Terminal(start)]);
            }

            if (start.Kind == TokenKind.LeftParen)
            {
                Advance();
                var inner = ParseE();

                if (Current.Kind != TokenKind.RightParen)
                {
                    var message = Current.Kind == TokenKind.End
                        ? $"Lipsește «)» pentru paranteza deschisă la poziția {start.Position}."
                        : $"Poziția {Current.Position}: aștept un operator sau «)», am găsit «{Current.Text}».";
                    throw new ExpressionException(message, Current.Position);
                }

                var close = Advance();
                return new ParseNode("F", [ParseNode.Terminal(start), inner, ParseNode.Terminal(close)]);
            }

            var error = Current.Kind == TokenKind.End
                ? "La sfârșitul expresiei: aștept un număr sau «(»."
                : $"Poziția {Current.Position}: aștept un număr sau «(», am găsit «{Current.Text}».";
            throw new ExpressionException(error, Current.Position);
        }

        // X → X op Y | Y, scris ca iterație: un Y, apoi oricâte perechi (op, Y).
        private ParseNode ParseLeftAssociative(string symbol, Func<ParseNode> parseOperand, params TokenKind[] operators)
        {
            var node = new ParseNode(symbol, [parseOperand()]);

            while (operators.Contains(Current.Kind))
            {
                var op = ParseNode.Terminal(Advance());
                var right = parseOperand();
                node = new ParseNode(symbol, [node, op, right]);
            }

            return node;
        }

        private Token Advance() => tokens[_index++];
    }
}
