# Tiny Programming Language

- プログラム全体は `"{"` と `"}"` で囲む。
- 式の区切りは `";"`
- 代入式で左辺の識別子名の使用が初回の場合、変数を宣言する。
- 宣言していない変数の使用はエラー。
- 対応している演算子は
  - 二項演算子: `"+", "-", "*", "/", "%"`
  - 前置の単項演算子: `"++", "--", "+", "-"`
  - 後置の単項演算子: `"++", "--"`
  - 代入演算子: `"="`
  - 複合代入演算子: `"+=", "-=", "*=", "/=", "%="`
- `"("` と `")"` で囲まれた式を先に計算する。

## EBNF

```ebnf
program        = "{" { expression ";" } "}" ;
expression     = assignment | additive ;
assignment     = identifier ( "=" | "+=" | "-=" | "*=" | "%=" ) additive ;
additive       = multiplicative { ( "+" | "-" ) multiplicative } ;
multiplicative = unary { ( "*" | "/" | "%" ) unary } ;
unary          = ( [ "+" | "-" ] primary ) | ( [ "++" | "--" ] identifier ) | postfix ;
postfix        = identifier [ "++" | "--" ] ;
primary        = number | identifier | ( "(" additive ")" ) ;
number         = digit { digit } ;
identifier     = letter { letter | digit } ;
digit          = "0" | "1" | ... | "9" ;
letter         = "A" | "B" | ... | "Z" | "a" | "b" | ... | "z" | "_" ;
```

## Examples

```
$ ./LangEngine "{ a1 = 10 + 20 * (3 + 4) / 5; a2 = a1++; }"
a1 = 39
a2 = 38
```
```
$ ./LangEngine "{ a += 1; }"
Analyzer: Unregistered identifier: a
```
```
$ ./LangEngine "{ a = ++100; }"
Analyzer: Unary node expects IdentifierNode: LangEngine.Parser.NumberNode
```

## Process Flow

```mermaid
flowchart LR
start@{ shape: start } --> Lexer.Tokenize
Lexer.Tokenize --> Parser.Parse
Parser.Parse --> Analyzer.Analyze
Analyzer.Analyze --> Interpreter.Interpret
Interpreter.Interpret --> stop@{ shape: stop }
```

## Data Flow

```mermaid
flowchart LR
    input@{ shape: lean-r } --> |String| Lexer
    Lexer --> |Token List| Parser
    Parser --> |AST| Interpreter
    Interpreter --> |Variable List| output@{ shape: lean-r }
    Interpreter -.-> |Diagnostics| output
    Parser --> |AST| Analyzer
    Lexer -.-> |Diagnostics| output
    Parser -.-> |Diagnostics| output
    Analyzer -.-> |Diagnostics| output
```
