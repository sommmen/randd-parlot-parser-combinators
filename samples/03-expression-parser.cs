#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var source = args.Length > 0 ? args[0] : "1 + 2 * (3 - 1)";

var expression = Deferred<Expr>();

var number = Terms.Decimal()
    .Then<Expr>(static value => new NumberExpr(value));

var plus = Terms.Char('+');
var minus = Terms.Char('-');
var times = Terms.Char('*');
var divide = Terms.Char('/');
var openParen = Terms.Char('(');
var closeParen = Terms.Char(')');

var grouped = Between(openParen, expression, closeParen);
var primary = number.Or(grouped);

var unary = primary.Unary(
    (minus, static value => new NegateExpr(value))
);

var multiplicative = unary.LeftAssociative(
    (times, static (left, right) => new BinaryExpr("*", left, right)),
    (divide, static (left, right) => new BinaryExpr("/", left, right))
);

var additive = multiplicative.LeftAssociative(
    (plus, static (left, right) => new BinaryExpr("+", left, right)),
    (minus, static (left, right) => new BinaryExpr("-", left, right))
);

expression.Parser = additive;

var parser = expression.Eof();
var success = parser.TryParse(source, out var ast);

Console.WriteLine("Sample 03: Expression parser");
Console.WriteLine($"Input: {source}");
Console.WriteLine($"Parsed: {success}");

if (!success || ast is null)
{
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine($"AST: {ast}");
Console.WriteLine($"Value: {ast.Evaluate().ToString(CultureInfo.InvariantCulture)}");
Console.WriteLine();
Console.WriteLine("This mirrors Parlot's calculator sample shape: primitives -> grouping -> unary -> multiplicative -> additive.");

abstract record Expr
{
    public abstract decimal Evaluate();
}

sealed record NumberExpr(decimal Value) : Expr
{
    public override decimal Evaluate() => Value;
    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}

sealed record NegateExpr(Expr Operand) : Expr
{
    public override decimal Evaluate() => -Operand.Evaluate();
    public override string ToString() => $"(-{Operand})";
}

sealed record BinaryExpr(string Operator, Expr Left, Expr Right) : Expr
{
    public override decimal Evaluate() => Operator switch
    {
        "+" => Left.Evaluate() + Right.Evaluate(),
        "-" => Left.Evaluate() - Right.Evaluate(),
        "*" => Left.Evaluate() * Right.Evaluate(),
        "/" => Left.Evaluate() / Right.Evaluate(),
        _ => throw new InvalidOperationException($"Unsupported operator '{Operator}'.")
    };

    public override string ToString() => $"({Left} {Operator} {Right})";
}