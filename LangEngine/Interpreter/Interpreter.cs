using LangEngine.Lexer;
using LangEngine.Parser;

namespace LangEngine.Interpreter
{
    using TokenType = Token.TokenType;

    internal class Interpreter
    {
        public Dictionary<string, int> Symbols { get; }

        private ProgramNode _node;

        public Interpreter(ProgramNode node)
        {
            _node = node;
            Symbols = new Dictionary<string, int>();
        }

        public void Interpret()
        {
            foreach (var node in _node.Nodes)
            {
                InterpretExpression(node);
            }
        }

        private int InterpretExpression(ExpressionNode node)
        {
            switch (node)
            {
                case AssignmentExpressionNode assign:
                    return InterpretAssignment(assign);
                case NumberNode number:
                    return InterpretNumber(number);
                case IdentifierNode identifier:
                    return InterpretIdentifier(identifier);
                case PostfixExpressionNode postfix:
                    return InterpretPostfix(postfix);
                case UnaryExpressionNode unary:
                    return InterpretUnary(unary);
                case BinaryExpressionNode binary:
                    return InterpretBinary(binary);
                default:
                    throw new Exception($"Invalid node type: {node.GetType()}");
            }
        }

        private int InterpretAssignment(AssignmentExpressionNode node)
        {
            var right = InterpretExpression(node.Right);
            switch (node.Op.Type)
            {
                case TokenType.Assign:
                    break;
                case TokenType.PlusAssign:
                    right = InterpretIdentifier(node.Left) + right;
                    break;
                case TokenType.MinusAssign:
                    right = InterpretIdentifier(node.Left) - right;
                    break;
                case TokenType.MultiplyAssign:
                    right = InterpretIdentifier(node.Left) * right;
                    break;
                case TokenType.DivideAssign:
                    if (right == 0)
                    {
                        throw new Exception($"Zero divide: {node.Left.Value} /= 0");
                    }
                    right = InterpretIdentifier(node.Left) / right;
                    break;
                case TokenType.ModuloAssign:
                    if (right == 0)
                    {
                        throw new Exception($"Zero divide: {node.Left.Value} %= 0");
                    }
                    right = InterpretIdentifier(node.Left) % right;
                    break;
            }
            if (Symbols.ContainsKey(node.Left.Value))
            {
                Symbols[node.Left.Value] = right;
            }
            else
            {
                Symbols.Add(node.Left.Value, right);
            }
            return InterpretIdentifier(node.Left);
        }

        private int InterpretNumber(NumberNode node)
        {
            if (int.TryParse(node.Value, out var number))
            {
                return number;
            }
            throw new Exception($"Invalid integer value: {node.Value}");
        }

        private int InterpretIdentifier(IdentifierNode node)
        {
            if (Symbols.TryGetValue(node.Value, out var value))
            {
                return value;
            }
            throw new Exception($"Unregistered identifier: {node.Value}");
        }

        private int InterpretPostfix(PostfixExpressionNode node)
        {
            switch (node.Op.Type)
            {
                case TokenType.Increment:
                    {
                        var identifier = (IdentifierNode)node.Node;
                        var result = InterpretIdentifier(identifier);
                        Symbols[identifier.Value] = result + 1;
                        return result;
                    }
                case TokenType.Decrement:
                    {
                        var identifier = (IdentifierNode)node.Node;
                        var result = InterpretIdentifier(identifier);
                        Symbols[identifier.Value] = result - 1;
                        return result;
                    }
                default:
                    throw new Exception($"Invalid postfix operator: {node.Op.Type}");
            }
        }

        private int InterpretUnary(UnaryExpressionNode node)
        {
            switch (node.Op.Type)
            {
                case TokenType.Increment:
                    {
                        var identifier = (IdentifierNode)node.Node;
                        var result = InterpretIdentifier(identifier) + 1;
                        Symbols[identifier.Value] = result;
                        return result;
                    }
                case TokenType.Decrement:
                    {
                        var identifier = (IdentifierNode)node.Node;
                        var result = InterpretIdentifier(identifier) - 1;
                        Symbols[identifier.Value] = result;
                        return result;
                    }
                case TokenType.Plus:
                    return InterpretExpression(node.Node);
                case  TokenType.Minus:
                    return -InterpretExpression(node.Node);
                default:
                    throw new Exception($"Invalid unary operator: {node.Op.Type}");
            }
        }

        private int InterpretBinary(BinaryExpressionNode node)
        {
            var right = InterpretExpression(node.Right);
            var left = InterpretExpression(node.Left);
            switch (node.Op.Type)
            {
                case TokenType.Plus:
                    return left + right;
                case TokenType.Minus:
                    return left - right;
                case TokenType.Multiply:
                    return left * right;
                case TokenType.Divide:
                    if (right == 0)
                    {
                        throw new Exception($"Zero divide: {left} / 0");
                    }
                    return left / right;
                case TokenType.Modulo:
                    if (right == 0)
                    {
                        throw new Exception($"Zero divide: {left} % 0");
                    }
                    return left % right;
                default:
                    throw new Exception($"Invalid binary operator: {node.Op.Type}");
            }
        }
    }
}
