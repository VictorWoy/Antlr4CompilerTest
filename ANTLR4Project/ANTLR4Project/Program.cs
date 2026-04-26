using Antlr4.Runtime;
using ANTLR4Project;

var input = new AntlrInputStream("x = 3 + 5\nx * 2\n");
var lexer = new CalcLexer(input);
var tokens = new CommonTokenStream(lexer);

tokens.Fill();

Console.WriteLine("=== Tokens ===\n");
foreach (var token in tokens.GetTokens())
{
    if (token.Type == CalcLexer.Eof)
        continue;

    var tipo = CalcLexer.DefaultVocabulary.GetSymbolicName(token.Type);
    var texto = token.Text.Replace("\n", "\\n").Replace("\r", "\\r");

    Console.WriteLine($"Tipo: {tipo,-10} | Texto: '{texto,-6}' | Linha: {token.Line} | Coluna: {token.Column}");
}

Console.WriteLine("\n=== Resultado da avaliação ===\n");

tokens.Reset();

var parser = new CalcParser(tokens);
var tree = parser.prog();          
var visitor = new EvalVisitor();

foreach (var stat in tree.stat())
{
    var result = visitor.Visit(stat);
    Console.WriteLine(result);
}