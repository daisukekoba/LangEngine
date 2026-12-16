using System.Text;

namespace LangEngine.Lexer
{
    using TokenType = Token.TokenType;

    internal class Lexer
    {
        private string _source;
        private int _pos;

        public Lexer(string source)
        {
            _source = source;
        }

        public List<Token> Tokenize()
        {
            _pos = 0;
            var tokens = new List<Token>();

            while (_pos < _source.Length)
            {
                var c = Read();
                switch (c)
                {
                    case ' '  or '\t':
                        break;
                    case ';':
                        tokens.Add(new Token(TokenType.Semicolon, ";"));
                        break;
                    case '{':
                        tokens.Add(new Token(TokenType.LBrace, "{"));
                        break;
                    case '}':
                        tokens.Add(new Token(TokenType.RBrace, "}"));
                        break;
                    case '(':
                        tokens.Add(new Token(TokenType.LParen, "("));
                        break;
                    case ')':
                        tokens.Add(new Token(TokenType.RParen, ")"));
                        break;
                    case '=':
                        tokens.Add(new Token(TokenType.Assign, "="));
                        break;
                    case '+':
                        tokens.Add(GeneratePlusToken());
                        break;
                    case '-':
                        tokens.Add(GenerateMinusToken());
                        break;
                    case '*':
                        tokens.Add(GenerateMultiplyToken());
                        break;
                    case '/':
                        tokens.Add(GenerateDivideToken());
                        break;
                    case '%':
                        tokens.Add(GenerateModuloToken());
                        break;
                    case >= '0' and <= '9':
                        tokens.Add(GenerateNumberToken(c));
                        break;
                    case (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or '_':
                        tokens.Add(GenerateIdentifierToken(c));
                        break;
                    default:
                        throw new Exception($"Invalid character: {c} (pos = {_pos})");
                }
            }
            return tokens;
        }

        private Token GeneratePlusToken()
        {
            switch (Peek())
            {
                case '+':
                    Read();
                    return new Token(TokenType.Increment, "++");
                case '=':
                    Read();
                    return new Token(TokenType.PlusAssign, "+=");
                default:
                    return new Token(TokenType.Plus, "+");
            }
        }

        private Token GenerateMinusToken()
        {
            switch (Peek())
            {
                case '-':
                    Read();
                    return new Token(TokenType.Decrement, "--");
                case '=':
                    Read();
                    return new Token(TokenType.MinusAssign, "-=");
                default:
                    return new Token(TokenType.Minus, "-");
            }
        }

        private Token GenerateMultiplyToken()
        {
            switch (Peek())
            {
                case '=':
                    Read();
                    return new Token(TokenType.MultiplyAssign, "*=");
                default:
                    return new Token(TokenType.Multiply, "*");
            }
        }

        private Token GenerateDivideToken()
        {
            switch (Peek())
            {
                case '=':
                    Read();
                    return new Token(TokenType.DivideAssign, "/=");
                default:
                    return new Token(TokenType.Divide, "/");
            }
        }

        private Token GenerateModuloToken()
        {
            switch (Peek())
            {
                case '=':
                    Read();
                    return new Token(TokenType.ModuloAssign, "%=");
                default:
                    return new Token(TokenType.Modulo, "%");
            }
        }

        private Token GenerateNumberToken(char c)
        {
            var sb = new StringBuilder(c.ToString());
            while (Peek() is (>= '0' and <= '9'))
            {
                sb.Append(Read());
            }
            return new Token(TokenType.Number, sb.ToString());
        }

        private Token GenerateIdentifierToken(char c)
        {
            var sb = new StringBuilder(c.ToString());
            while (Peek() is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or '_' or (>= '0' and <= '9'))
            {
                sb.Append(Read());
            }
            return new Token(TokenType.Identifier, sb.ToString());
        }

        private char Peek()
        {
            if (_pos >= _source.Length)
            {
                throw new Exception("Internal error: Peek");
            }
            return _source[_pos];
        }

        private char Read()
        {
            if (_pos >= _source.Length)
            {
                throw new Exception("Internal error: Read");
            }
            return _source[_pos++];
        }
    }
}
