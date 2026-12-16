namespace LangEngine.Lexer
{
    internal class Token
    {
        internal enum TokenType
        {
            None,

            Number,
            Identifier,

            Plus,
            Minus,
            Multiply,
            Divide,
            Modulo,
            Assign,
            PlusAssign,
            MinusAssign,
            MultiplyAssign,
            DivideAssign,
            ModuloAssign,
            Increment,
            Decrement,

            LParen,
            RParen,
            LBrace,
            RBrace,
            Semicolon,
        }

        public TokenType Type {  get; }
        public string Value { get; set; }

        public Token(TokenType type, string value = "")
        {
            Type = type;
            Value = value;
        }
    }
}
