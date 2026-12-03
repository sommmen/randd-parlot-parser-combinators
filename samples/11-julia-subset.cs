#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var sample = """
    # greatest common divisor, Euclid style
    function gcd(a, b)
        while b != 0
            t = b
            b = a % b
            a = t
        end
        a
    end

    x = gcd(48, 18)
    if x > 5
        println("gcd is ", x)
    else
        println("gcd is small")
    end
    """;

var source = args.Length > 0 ? args[0] : sample;

var expression = Deferred<Expr>();
var statement = Deferred<Stmt>();

var singleLineComment = Capture(
    Literals.Char('#')
        .And(ZeroOrMany(Literals.NoneOf("\r\n")))
);

var customWhitespace = Capture(
    ZeroOrMany(
        OneOf(
            Literals.WhiteSpace(includeNewLines: true),
            singleLineComment
        )
    )
);

var name = Terms.Identifier()
    .When(static (_, span) => !Keywords.Reserved.Contains(span.ToString()))
    .Then(static span => span.ToString());

var number = Terms.Decimal().Then<Expr>(static value => new Literal(value));
var text = Terms.String(StringLiteralQuotes.Double).Then<Expr>(static span => new Literal(span.ToString()));
var boolean = Terms.Keyword("true").Then<Expr>(static _ => new Literal(true))
    .Or(Terms.Keyword("false").Then<Expr>(static _ => new Literal(false)));

var variable = name.Then<Expr>(static identifier => new Variable(identifier));
var grouped = Between(Terms.Char('('), expression, Terms.Char(')'));

var primary = number.Or(text).Or(boolean).Or(grouped).Or(variable);

var arguments = Between(Terms.Char('('), ZeroOrOne(Separated(Terms.Char(','), expression)), Terms.Char(')'));

var call = primary.And(ZeroOrMany(arguments))
    .Then(static pair => pair.Item2.Aggregate(pair.Item1, static (callee, args) => new Call(callee, args ?? [])));

var unary = call.Unary(
    (Terms.Char('-'), static operand => new Unary("-", operand)),
    (Terms.Char('!'), static operand => new Unary("!", operand))
);

var multiplicative = unary.LeftAssociative(
    (Terms.Char('*'), static (left, right) => new Binary("*", left, right)),
    (Terms.Char('/'), static (left, right) => new Binary("/", left, right)),
    (Terms.Char('%'), static (left, right) => new Binary("%", left, right))
);

var additive = multiplicative.LeftAssociative(
    (Terms.Char('+'), static (left, right) => new Binary("+", left, right)),
    (Terms.Char('-'), static (left, right) => new Binary("-", left, right))
);

var comparison = additive.LeftAssociative(
    (Terms.Text("=="), static (left, right) => new Binary("==", left, right)),
    (Terms.Text("!="), static (left, right) => new Binary("!=", left, right)),
    (Terms.Text("<="), static (left, right) => new Binary("<=", left, right)),
    (Terms.Text(">="), static (left, right) => new Binary(">=", left, right)),
    (Terms.Text("<"), static (left, right) => new Binary("<", left, right)),
    (Terms.Text(">"), static (left, right) => new Binary(">", left, right))
);

expression.Parser = comparison;

var block = ZeroOrMany(statement)
    .Then(static statements => (IReadOnlyList<Stmt>)statements);

var assign = name
    .AndSkip(Terms.Char('=').WhenNotFollowedBy(Literals.Char('=')))
    .And(expression)
    .Then<Stmt>(static pair => new Assign(pair.Item1, pair.Item2));

var whileLoop = Terms.Keyword("while")
    .SkipAnd(expression)
    .And(block)
    .AndSkip(Terms.Keyword("end"))
    .Then<Stmt>(static pair => new While(pair.Item1, pair.Item2));

var elseBranch = ZeroOrOne(Terms.Keyword("else").SkipAnd(block))
    .Then(static branch => branch ?? []);

var ifStatement = Terms.Keyword("if")
    .SkipAnd(expression)
    .And(block)
    .And(elseBranch)
    .AndSkip(Terms.Keyword("end"))
    .Then<Stmt>(static triple => new If(triple.Item1, triple.Item2, triple.Item3));

var parameters = Between(Terms.Char('('), ZeroOrOne(Separated(Terms.Char(','), name)), Terms.Char(')'));

var function = Terms.Keyword("function")
    .SkipAnd(name)
    .And(parameters)
    .And(block)
    .AndSkip(Terms.Keyword("end"))
    .Then<Stmt>(static triple => new Function(triple.Item1, triple.Item2 ?? [], triple.Item3));

var expressionStatement = expression.Then<Stmt>(static expr => new ExprStmt(expr));

statement.Parser = function
    .Or(ifStatement)
    .Or(whileLoop)
    .Or(assign)
    .Or(expressionStatement);

var parser = block
    .AndSkip(customWhitespace)
    .Eof()
    .WithWhiteSpaceParser(customWhitespace);

var success = parser.TryParse(source, out var program);

Console.WriteLine("Sample 11: Julia subset");
Console.WriteLine();
Console.WriteLine(source);
Console.WriteLine();
Console.WriteLine($"Parsed: {success}");

if (!success || program is null)
{
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine($"Top-level statements: {program.Count}");
Console.WriteLine();
Console.WriteLine("Output:");

try
{
    var interpreter = new Interpreter();
    interpreter.Run(program);
}
catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or OverflowException)
{
    Console.WriteLine($"Runtime error: {exception.Message}");
    Environment.ExitCode = 1;
}

Console.WriteLine();
Console.WriteLine("The grammar is in grammars/julia-subset.ebnf. Julia's array literals, indexing, and newline-sensitive statements are left out.");

static class Keywords
{
    public static readonly HashSet<string> Reserved = new(["function", "if", "else", "while", "end", "true", "false"]);
}

sealed class Interpreter
{
    private const int MaxCallDepth = 200;

    private readonly Dictionary<string, Function> _functions = new();
    private readonly Stack<Dictionary<string, object>> _frames = new([new Dictionary<string, object>()]);

    public object? Run(IReadOnlyList<Stmt> statements)
    {
        object? result = null;

        foreach (var statement in statements)
        {
            result = Execute(statement);
        }

        return result;
    }

    private object? Execute(Stmt statement)
    {
        switch (statement)
        {
            case Function function:
                _functions[function.Name] = function;
                return null;
            case Assign assign:
                _frames.Peek()[assign.Name] = Evaluate(assign.Value);
                return null;
            case While loop:
                while (IsTrue(Evaluate(loop.Condition)))
                {
                    Run(loop.Body);
                }

                return null;
            case If branch:
                return Run(IsTrue(Evaluate(branch.Condition)) ? branch.Then : branch.Else);
            case ExprStmt expression:
                return Evaluate(expression.Value);
            default:
                throw new InvalidOperationException("Unsupported statement.");
        }
    }

    private object Evaluate(Expr expression) => expression switch
    {
        Literal literal => literal.Value,
        Variable variable => _frames.Peek().TryGetValue(variable.Name, out var value)
            ? value
            : throw new InvalidOperationException($"Undefined variable '{variable.Name}'."),
        Unary { Operator: "-" } unary => -ToNumber(Evaluate(unary.Operand)),
        Unary unary => !IsTrue(Evaluate(unary.Operand)),
        Binary binary => EvaluateBinary(binary),
        Call call => EvaluateCall(call),
        _ => throw new InvalidOperationException("Unsupported expression.")
    };

    private object EvaluateBinary(Binary binary)
    {
        var left = Evaluate(binary.Left);
        var right = Evaluate(binary.Right);

        return binary.Operator switch
        {
            "==" => Equals(left, right),
            "!=" => !Equals(left, right),
            "+" when left is string || right is string => Format(left) + Format(right),
            "+" => ToNumber(left) + ToNumber(right),
            "-" => ToNumber(left) - ToNumber(right),
            "*" => ToNumber(left) * ToNumber(right),
            "/" => ToNumber(left) / ToDivisor(right),
            "%" => ToNumber(left) % ToDivisor(right),
            "<" => ToNumber(left) < ToNumber(right),
            "<=" => ToNumber(left) <= ToNumber(right),
            ">" => ToNumber(left) > ToNumber(right),
            ">=" => ToNumber(left) >= ToNumber(right),
            _ => throw new InvalidOperationException($"Unsupported operator '{binary.Operator}'.")
        };
    }

    private object EvaluateCall(Call call)
    {
        if (call.Callee is not Variable callee)
        {
            throw new InvalidOperationException("Only named functions can be called.");
        }

        var values = call.Arguments.Select(Evaluate).ToArray();

        if (callee.Name == "println")
        {
            Console.WriteLine(string.Concat(values.Select(Format)));
            return values.Length == 0 ? string.Empty : values[^1];
        }

        if (!_functions.TryGetValue(callee.Name, out var function))
        {
            throw new InvalidOperationException($"Undefined function '{callee.Name}'.");
        }

        if (function.Parameters.Count != values.Length)
        {
            throw new InvalidOperationException($"'{function.Name}' expects {function.Parameters.Count} arguments.");
        }

        if (_frames.Count > MaxCallDepth)
        {
            throw new InvalidOperationException($"Call depth exceeded {MaxCallDepth}.");
        }

        _frames.Push(function.Parameters.Zip(values).ToDictionary(static pair => pair.First, static pair => pair.Second));

        try
        {
            return Run(function.Body) ?? string.Empty;
        }
        finally
        {
            _frames.Pop();
        }
    }

    private static decimal ToNumber(object value) => value is decimal number
        ? number
        : throw new InvalidOperationException($"Expected a number but found '{Format(value)}'.");

    private static decimal ToDivisor(object value) => ToNumber(value) is var number && number != 0
        ? number
        : throw new InvalidOperationException("Division by zero.");

    private static bool IsTrue(object value) => value is bool flag
        ? flag
        : throw new InvalidOperationException($"Expected a boolean but found '{Format(value)}'.");

    private static string Format(object value) => value switch
    {
        bool flag => flag ? "true" : "false",
        decimal number => number.ToString(CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty
    };
}

abstract record Expr;

sealed record Literal(object Value) : Expr;

sealed record Variable(string Name) : Expr;

sealed record Unary(string Operator, Expr Operand) : Expr;

sealed record Binary(string Operator, Expr Left, Expr Right) : Expr;

sealed record Call(Expr Callee, IReadOnlyList<Expr> Arguments) : Expr;

abstract record Stmt;

sealed record ExprStmt(Expr Value) : Stmt;

sealed record Assign(string Name, Expr Value) : Stmt;

sealed record While(Expr Condition, IReadOnlyList<Stmt> Body) : Stmt;

sealed record If(Expr Condition, IReadOnlyList<Stmt> Then, IReadOnlyList<Stmt> Else) : Stmt;

sealed record Function(string Name, IReadOnlyList<string> Parameters, IReadOnlyList<Stmt> Body) : Stmt;


