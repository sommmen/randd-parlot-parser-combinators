#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var source = args.Length > 0 ? args[0] : "price >= 100 and (category == \"books\" or inStock == true)";

var query = Deferred<QueryNode>();

var number = Terms.Decimal().Then<ValueNode>(static value => new NumberValue(value));
var boolean = Terms.Text("true").Then<ValueNode>(static _ => new BooleanValue(true))
    .Or(Terms.Text("false").Then<ValueNode>(static _ => new BooleanValue(false)));
var text = Terms.String(StringLiteralQuotes.Double)
    .Then<ValueNode>(static span => new StringValue(Unquote(span.ToString())));
var field = Terms.Identifier().Then<ValueNode>(static span => new FieldValue(span.ToString()));

var value = number.Or(boolean).Or(text).Or(field);

var equals = Terms.Text("==").Then(static _ => ComparisonOperator.Equal);
var notEquals = Terms.Text("!=").Then(static _ => ComparisonOperator.NotEqual);
var greaterThanOrEqual = Terms.Text(">=").Then(static _ => ComparisonOperator.GreaterThanOrEqual);
var lessThanOrEqual = Terms.Text("<=").Then(static _ => ComparisonOperator.LessThanOrEqual);
var greaterThan = Terms.Text(">").Then(static _ => ComparisonOperator.GreaterThan);
var lessThan = Terms.Text("<").Then(static _ => ComparisonOperator.LessThan);

var comparisonOperator = greaterThanOrEqual
    .Or(lessThanOrEqual)
    .Or(notEquals)
    .Or(equals)
    .Or(greaterThan)
    .Or(lessThan);

var grouped = Between(Terms.Char('('), query, Terms.Char(')'));

var comparison = field
    .And(comparisonOperator)
    .And(number.Or(boolean).Or(text))
    .Then(static tuple => (QueryNode)new ComparisonNode(tuple.Item1, tuple.Item2, tuple.Item3));

var primary = comparison.Or(grouped);

var unary = primary.Unary(
    (Terms.Keyword("not"), static operand => new NotNode(operand))
);

var andExpression = unary.LeftAssociative(
    (Terms.Keyword("and"), static (left, right) => new BinaryBooleanNode(BooleanOperator.And, left, right))
);

var orExpression = andExpression.LeftAssociative(
    (Terms.Keyword("or"), static (left, right) => new BinaryBooleanNode(BooleanOperator.Or, left, right))
);

query.Parser = orExpression;

var parser = query.Eof();
var success = parser.TryParse(source, out var ast);

Console.WriteLine("Sample 08: Query language");
Console.WriteLine($"Input: {source}");
Console.WriteLine($"Parsed: {success}");

if (!success || ast is null)
{
    Environment.ExitCode = 1;
    return;
}

var record = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
{
    ["price"] = 120m,
    ["category"] = "books",
    ["inStock"] = true,
    ["rating"] = 4.5m
};

Console.WriteLine($"AST: {Describe(ast)}");
Console.WriteLine($"Matches: {Evaluate(ast, record)}");
Console.WriteLine();
Console.WriteLine("This sample keeps precedence explicit: comparison before not, not before and, and before or.");

static bool Evaluate(QueryNode node, IReadOnlyDictionary<string, object> record) => node switch
{
    ComparisonNode comparison => EvaluateComparison(comparison, record),
    NotNode not => !Evaluate(not.Operand, record),
    BinaryBooleanNode { Operator: BooleanOperator.And, Left: var left, Right: var right } => Evaluate(left, record) && Evaluate(right, record),
    BinaryBooleanNode { Operator: BooleanOperator.Or, Left: var left, Right: var right } => Evaluate(left, record) || Evaluate(right, record),
    _ => throw new InvalidOperationException("Unsupported query node.")
};

static bool EvaluateComparison(ComparisonNode comparison, IReadOnlyDictionary<string, object> record)
{
    var left = ResolveValue(comparison.Left, record);
    var right = ResolveValue(comparison.Right, record);

    return (left, right) switch
    {
        (decimal l, decimal r) => comparison.Operator switch
        {
            ComparisonOperator.Equal => l == r,
            ComparisonOperator.NotEqual => l != r,
            ComparisonOperator.GreaterThan => l > r,
            ComparisonOperator.GreaterThanOrEqual => l >= r,
            ComparisonOperator.LessThan => l < r,
            ComparisonOperator.LessThanOrEqual => l <= r,
            _ => throw new InvalidOperationException("Unsupported numeric operator.")
        },
        (string l, string r) => comparison.Operator switch
        {
            ComparisonOperator.Equal => string.Equals(l, r, StringComparison.OrdinalIgnoreCase),
            ComparisonOperator.NotEqual => !string.Equals(l, r, StringComparison.OrdinalIgnoreCase),
            _ => throw new InvalidOperationException("Only == and != are supported for strings.")
        },
        (bool l, bool r) => comparison.Operator switch
        {
            ComparisonOperator.Equal => l == r,
            ComparisonOperator.NotEqual => l != r,
            _ => throw new InvalidOperationException("Only == and != are supported for booleans.")
        },
        _ => throw new InvalidOperationException("Operands must have matching comparable types.")
    };
}

static object ResolveValue(ValueNode value, IReadOnlyDictionary<string, object> record) => value switch
{
    NumberValue number => number.Value,
    StringValue text => text.Value,
    BooleanValue boolean => boolean.Value,
    FieldValue field => record.TryGetValue(field.Name, out var resolved)
        ? resolved
        : throw new InvalidOperationException($"Unknown field '{field.Name}'."),
    _ => throw new InvalidOperationException("Unsupported value node.")
};

static string Describe(QueryNode node) => node switch
{
    ComparisonNode comparison => $"({DescribeValue(comparison.Left)} {FormatOperator(comparison.Operator)} {DescribeValue(comparison.Right)})",
    NotNode not => $"(not {Describe(not.Operand)})",
    BinaryBooleanNode binary => $"({Describe(binary.Left)} {binary.Operator.ToString().ToLowerInvariant()} {Describe(binary.Right)})",
    _ => throw new InvalidOperationException("Unsupported query node.")
};

static string DescribeValue(ValueNode value) => value switch
{
    NumberValue number => number.Value.ToString(CultureInfo.InvariantCulture),
    StringValue text => $"\"{text.Value}\"",
    BooleanValue boolean => boolean.Value ? "true" : "false",
    FieldValue field => field.Name,
    _ => throw new InvalidOperationException("Unsupported value node.")
};

static string FormatOperator(ComparisonOperator comparisonOperator) => comparisonOperator switch
{
    ComparisonOperator.Equal => "==",
    ComparisonOperator.NotEqual => "!=",
    ComparisonOperator.GreaterThan => ">",
    ComparisonOperator.GreaterThanOrEqual => ">=",
    ComparisonOperator.LessThan => "<",
    ComparisonOperator.LessThanOrEqual => "<=",
    _ => throw new InvalidOperationException("Unsupported comparison operator.")
};

static string Unquote(string text) => text.Length >= 2 && text[0] == '"' && text[^1] == '"'
    ? text[1..^1]
    : text;

abstract record QueryNode;

sealed record ComparisonNode(ValueNode Left, ComparisonOperator Operator, ValueNode Right) : QueryNode;

sealed record NotNode(QueryNode Operand) : QueryNode;

sealed record BinaryBooleanNode(BooleanOperator Operator, QueryNode Left, QueryNode Right) : QueryNode;

abstract record ValueNode;

sealed record NumberValue(decimal Value) : ValueNode;

sealed record StringValue(string Value) : ValueNode;

sealed record BooleanValue(bool Value) : ValueNode;

sealed record FieldValue(string Name) : ValueNode;

enum ComparisonOperator
{
    Equal,
    NotEqual,
    GreaterThan,
    GreaterThanOrEqual,
    LessThan,
    LessThanOrEqual
}

enum BooleanOperator
{
    And,
    Or
}