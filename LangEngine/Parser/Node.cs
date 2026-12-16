using LangEngine.Lexer;

namespace LangEngine.Parser
{
    internal abstract class AstNode { }

    internal class ProgramNode : AstNode
    {
        public List<ExpressionNode> Nodes { get; } = new List<ExpressionNode>();
    }

    internal abstract class ExpressionNode : AstNode { }

    internal class NumberNode : ExpressionNode
    {
        public string Value { get; }

        public NumberNode(string value)
        {
            Value = value;
        }
    }

    internal class IdentifierNode : ExpressionNode
    {
        public string Value { get; }

        public IdentifierNode(string value)
        {
            Value = value;
        }
    }

    internal class UnaryExpressionNode : ExpressionNode
    {
        public Token Op { get; }
        public ExpressionNode Node {  get; }

        public UnaryExpressionNode(Token op, ExpressionNode node)
        {
            Op = op;
            Node = node;
        }
    }

    internal class PostfixExpressionNode : ExpressionNode
    {
        public Token Op { get; }
        public ExpressionNode Node { get; }

        public PostfixExpressionNode(Token op, ExpressionNode node)
        {
            Op = op;
            Node = node;
        }
    }

    internal class BinaryExpressionNode : ExpressionNode
    {
        public Token Op { get; }
        public ExpressionNode Left { get; }
        public ExpressionNode Right { get; }

        public BinaryExpressionNode(Token op, ExpressionNode left, ExpressionNode right)
        {
            Op = op;
            Left = left;
            Right = right;
        }
    }

    internal class AssignmentExpressionNode : ExpressionNode
    {
        public Token Op { get; }
        public IdentifierNode Left { get; }
        public ExpressionNode Right { get; }

        public AssignmentExpressionNode(Token op, IdentifierNode left, ExpressionNode right)
        {
            Op = op;
            Left = left;
            Right = right;
        }
    }
}
