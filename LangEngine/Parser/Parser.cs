using LangEngine.Lexer;

namespace LangEngine.Parser
{
    using TokenType = Token.TokenType;

    internal class Parser
    {
        private List<Token> _tokens;
        private int _pos;

        public Parser(List<Token> tokens)
        {
            _tokens = tokens;
        }

        public ProgramNode Parse()
        {
            _pos = 0;
            return ParseProgram();
        }

        private ProgramNode ParseProgram()
        {
            var program = new ProgramNode();

            if (Read().Type != TokenType.LBrace)
            {
                throw new Exception("Expected '{'");
            }
            while (_pos < _tokens.Count)
            {
                var node = ParseExpression();
                program.Nodes.Add(node);
                if (Read().Type != TokenType.Semicolon)
                {
                    throw new Exception("Expected ';'");
                }
                if (Peek().Type == TokenType.RBrace)
                {
                    return program;
                }
            }
            throw new Exception("Expected '}'");
        }

        private ExpressionNode ParseExpression()
        {
            var token = Peek();
            var token1 = Peek(1);
            if ((token.Type is TokenType.Identifier)
                && (token1.Type is (TokenType.Assign or TokenType.PlusAssign or TokenType.MinusAssign
                or TokenType.MultiplyAssign or TokenType.DivideAssign or TokenType.ModuloAssign)))
            {
                return ParseAssignment();
            }
            else
            {
                return ParseAdditive();
            }
        }

        private ExpressionNode ParseAssignment()
        {
            var left = new IdentifierNode(Read().Value);
            var op = Read();
            if (op.Type is not (TokenType.Assign or TokenType.PlusAssign or TokenType.MinusAssign
                or TokenType.MultiplyAssign or TokenType.DivideAssign or TokenType.ModuloAssign))
            {
                throw new Exception("Expected '=', '+=', '-=', '*=', '/=' or '%='");
            }
            var right = ParseAdditive();
            return new AssignmentExpressionNode(op, left, right);
        }

        private ExpressionNode ParseAdditive()
        {
            var left = ParseMultiplicative();
            while (_pos < _tokens.Count)
            {
                var op = Peek();
                if (op.Type is not (TokenType.Plus or TokenType.Minus))
                {
                    break;
                }
                Read();
                var right = ParseMultiplicative();
                left = new BinaryExpressionNode(op, left, right);
            }
            return left;
        }

        private ExpressionNode ParseMultiplicative()
        {
            var left = ParseUnary();
            while (_pos < _tokens.Count)
            {
                var op = Peek();
                if (op.Type is not (TokenType.Multiply or TokenType.Divide or TokenType.Modulo))
                {
                    break;
                }
                Read();
                var right = ParseUnary();
                left = new BinaryExpressionNode(op, left, right);
            }
            return left;
        }

        private ExpressionNode ParseUnary()
        {
            if (Peek().Type is (TokenType.Increment or TokenType.Decrement or TokenType.Plus or TokenType.Minus))
            {
                var op = Read();
                var node = ParsePostfix();
                return new UnaryExpressionNode(op, node);
            }
            return ParsePostfix();
        }

        private ExpressionNode ParsePostfix()
        {
            var node = ParsePrimary();
            if (Peek().Type is (TokenType.Increment or TokenType.Decrement))
            {
                var op = Read();
                return new PostfixExpressionNode(op, node);
            }
            return node;
        }

        private ExpressionNode ParsePrimary()
        {
            var token = Read();
            if (token.Type is TokenType.Number)
            {
                return new NumberNode(token.Value);
            }
            else if (token.Type is TokenType.Identifier)
            {
                return new IdentifierNode(token.Value);
            }
            else if (token.Type is TokenType.LParen)
            {
                var additive = ParseAdditive();
                var op = Read();
                if (op.Type is not TokenType.RParen)
                {
                    throw new Exception("Expected ')'");
                }
                return additive;
            }
            throw new Exception("Expected '(', Identifier or Number");
        }

        private Token Peek(int count = 0)
        {
            if ((_pos + count) >= _tokens.Count)
            {
                return new Token(TokenType.None);
            }
            return _tokens[_pos + count];
        }

        private Token Read()
        {
            if (_pos >= _tokens.Count)
            {
                throw new Exception("Internal error: Read");
            }
            return _tokens[_pos++];
        }
    }
}
