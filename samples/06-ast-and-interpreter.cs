#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var source = args.Length > 0 ? args[0] : "subtotal + tax * 2";

var expression = Deferred<Expr>();

var number = Terms.Decimal()
    .Then<Expr>(static value => new NumberLiteral(value));

var identifier = Terms.Identifier()
    .Then<Expr>(static span => new VariableReference(span.ToString()));

var plus = Terms.Char('+');
var minus = Terms.Char('-');
var times = Terms.Char('*');
var divide = Terms.Char('/');
var openParen = Terms.Char('(');
var closeParen = Terms.Char(')');

var grouped = Between(openParen, expression, closeParen);
var primary = number.Or(identifier).Or(grouped);

var unary = primary.Unary(
    (minus, static operand => new UnaryExpr("-", operand))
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

Console.WriteLine("Sample 06: AST and interpreter");
Console.WriteLine($"Input: {source}");
Console.WriteLine($"Parsed: {success}");

if (!success || ast is null)
{
    Environment.ExitCode = 1;
    return;
}

var environment = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
{
    ["subtotal"] = 120m,
    ["tax"] = 7.5m,
    ["discount"] = 10m
};

Console.WriteLine($"AST: {Describe(ast)}");
Console.WriteLine($"Value: {Interpret(ast, environment).ToString(CultureInfo.InvariantCulture)}");
Console.WriteLine();
Console.WriteLine("The parser builds syntax only. Interpretation happens later against a runtime environment.");

static decimal Interpret(Expr expr, IReadOnlyDictionary<string, decimal> environment) => expr switch
{
    NumberLiteral literal => literal.Value,
    VariableReference variable => environment.TryGetValue(variable.Name, out var value)
        ? value
        : throw new InvalidOperationException($"Unknown variable '{variable.Name}'."),
    UnaryExpr { Operator: "-", Operand: var operand } => -Interpret(operand, environment),
    BinaryExpr { Operator: "+", Left: var left, Right: var right } => Interpret(left, environment) + Interpret(right, environment),
    BinaryExpr { Operator: "-", Left: var left, Right: var right } => Interpret(left, environment) - Interpret(right, environment),
    BinaryExpr { Operator: "*", Left: var left, Right: var right } => Interpret(left, environment) * Interpret(right, environment),
    BinaryExpr { Operator: "/", Left: var left, Right: var right } => Interpret(left, environment) / Interpret(right, environment),
    _ => throw new InvalidOperationException("Unsupported expression node.")
};

static string Describe(Expr expr) => expr switch
{
    NumberLiteral literal => literal.Value.ToString(CultureInfo.InvariantCulture),
    VariableReference variable => variable.Name,
    UnaryExpr unary => $"({unary.Operator}{Describe(unary.Operand)})",
    BinaryExpr binary => $"({Describe(binary.Left)} {binary.Operator} {Describe(binary.Right)})",
    _ => throw new InvalidOperationException("Unsupported expression node.")
};

abstract record Expr;

sealed record NumberLiteral(decimal Value) : Expr;

sealed record VariableReference(string Name) : Expr;

sealed record UnaryExpr(string Operator, Expr Operand) : Expr;

sealed record BinaryExpr(string Operator, Expr Left, Expr Right) : Expr;