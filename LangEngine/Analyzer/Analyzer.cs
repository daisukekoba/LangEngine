using LangEngine.Lexer;
using LangEngine.Parser;

namespace LangEngine.Analyzer
{
    using TokenType = Token.TokenType;

    internal class Analyzer
    {
        private ProgramNode _node;
        private HashSet<string> _symbols;

        public Analyzer(ProgramNode node)
        {
            _node = node;
            _symbols = new HashSet<string>();
        }

        public void Analyze()
        {
            AnalyzeProgram(_node);
        }

        private void AnalyzeProgram(ProgramNode node)
        {
            foreach (var n in node.Nodes)
            {
                AnalyzeExpression(n);
            }
        }

        private void AnalyzeExpression(ExpressionNode node)
        {
            switch (node)
            {
                case AssignmentExpressionNode assign:
                    AnalyzeAssignment(assign);
                    return;
                case NumberNode number:
                    AnalyzeNumber(number);
                    return;
                case IdentifierNode identifier:
                    AnalyzeIdentifier(identifier);
                    return;
                case PostfixExpressionNode postfix:
                    AnalyzePostfix(postfix);
                    return;
                case UnaryExpressionNode unary:
                    AnalyzeUnary(unary);
                    return;
                case BinaryExpressionNode binary:
                    AnalyzeBinary(binary);
                    return;
                default:
                    throw new Exception($"Invalid node type: {node.GetType()}");
            }
        }

        private void AnalyzeAssignment(AssignmentExpressionNode node)
        {
            AnalyzeExpression(node.Right);
            switch (node.Op.Type)
            {
                case TokenType.Assign:
                    break;
                case TokenType.PlusAssign or TokenType.MinusAssign or TokenType.MultiplyAssign
                    or TokenType.DivideAssign or TokenType.ModuloAssign:
                    if (!_symbols.Contains(node.Left.Value))
                    {
                        throw new Exception($"Unregistered identifier: {node.Left.Value}");
                    }
                    break;
                default:
                    throw new Exception($"Invalid assignment operator: {node.Op.Value}");
            }
            _symbols.Add(node.Left.Value);
            AnalyzeIdentifier(node.Left);
        }

        private void AnalyzeNumber(NumberNode node)
        {
            if (!int.TryParse(node.Value, out _))
            {
                throw new Exception($"Invalid integer value: {node.Value}");
            }
        }

        private void AnalyzeIdentifier(IdentifierNode node)
        {
            if (!_symbols.Contains(node.Value))
            {
                throw new Exception($"Unregistered identifier: {node.Value}");
            }
        }
        private void AnalyzePostfix(PostfixExpressionNode node)
        {
            switch (node.Op.Type)
            {
                case TokenType.Increment or TokenType.Decrement:
                    if (node.Node is IdentifierNode)
                    {
                        AnalyzeExpression(node.Node);
                    }
                    else
                    {
                        throw new Exception($"Postfix node expects IdentifierNode: {node.Node.GetType()}");
                    }
                    break;
                default:
                    throw new Exception($"Invalid postfix operator: {node.Op.Value}");
            }
        }

        private void AnalyzeUnary(UnaryExpressionNode node)
        {
            switch (node.Op.Type)
            {
                case TokenType.Increment or TokenType.Decrement:
                    if (node.Node is IdentifierNode)
                    {
                        AnalyzeExpression(node.Node);
                    }
                    else
                    {
                        throw new Exception($"Unary node expects IdentifierNode: {node.Node.GetType()}");
                    }
                    break;
                case TokenType.Plus or TokenType.Minus:
                    AnalyzeExpression(node.Node);
                    break;
                default:
                    throw new Exception($"Invalid unary operator: {node.Op.Value}");
            }
        }

        private void AnalyzeBinary(BinaryExpressionNode node)
        {
            switch (node.Op.Type)
            {
                case TokenType.Plus or TokenType.Minus or TokenType.Multiply
                    or TokenType.Divide or TokenType.Modulo:
                    AnalyzeExpression(node.Right);
                    AnalyzeExpression(node.Left);
                    break;
                default:
                    throw new Exception($"Invalid binary operator: {node.Op.Value}");
            }
        }
    }
}
