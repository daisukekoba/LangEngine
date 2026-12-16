using LangEngine.Analyzer;
using LangEngine.Interpreter;
using LangEngine.Lexer;
using LangEngine.Parser;

List<Token> tokens;
ProgramNode node;

try {
    var lexer = new Lexer(args[0]);
    tokens = lexer.Tokenize();
}
catch (Exception ex)
{
    Console.WriteLine($"Lexer: {ex.Message}");
    return;
}

try {
    var parser = new Parser(tokens);
    node = parser.Parse();
}
catch (Exception ex)
{
    Console.WriteLine($"Parser: {ex.Message}");
    return;
}

try
{
    var analyzer = new Analyzer(node);
    analyzer.Analyze();
}
catch (Exception ex)
{
    Console.WriteLine($"Analyzer: {ex.Message}");
    return;
}

try
{
    var interpreter = new Interpreter(node);
    interpreter.Interpret();
    foreach (var s in interpreter.Symbols)
    {
        Console.WriteLine($"{s.Key} = {s.Value}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Interpreter: {ex.Message}");
    return;
}
