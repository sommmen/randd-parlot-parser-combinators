#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using System.Text;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var source = args.Length > 0
    ? args[0]
    : """{"name": "Parlot", "tags": ["parser", "combinator"], "stars": 1.5e3, "archived": false, "license": null}""";

var json = Deferred<JsonValue>();

var jsonString = Terms.String(StringLiteralQuotes.Double)
    .Then(static span => span.ToString());

var digits = Literals.Pattern(static c => char.IsAsciiDigit(c));
var integerPart = OneOf(
    Capture(Literals.Char('0')),
    Capture(Literals.Pattern(static c => c is >= '1' and <= '9', 1, 1).And(ZeroOrOne(digits))));
var fractionPart = Literals.Char('.').And(digits);
var exponentPart = Literals.Pattern(static c => c is 'e' or 'E', 1, 1)
    .And(ZeroOrOne(Literals.Pattern(static c => c is '+' or '-', 1, 1)))
    .And(digits);

var jsonNumber = SkipWhiteSpace(Capture(
        ZeroOrOne(Literals.Char('-')).And(integerPart).And(ZeroOrOne(fractionPart)).And(ZeroOrOne(exponentPart))))
    .Then(static span => double.Parse(span.Span, NumberStyles.Float, CultureInfo.InvariantCulture))
    .When(static (_, value) => double.IsFinite(value))
    .Then<JsonValue>(static value => new JsonNumber(value));

var jsonLiteral = Terms.Text("true").Then<JsonValue>(static _ => new JsonBoolean(true))
    .Or(Terms.Text("false").Then<JsonValue>(static _ => new JsonBoolean(false)))
    .Or(Terms.Text("null").Then<JsonValue>(static _ => JsonNull.Instance));

var member = jsonString
    .AndSkip(Terms.Char(':'))
    .And(json)
    .Then(static pair => KeyValuePair.Create(pair.Item1, pair.Item2));

var jsonObject = Between(Terms.Char('{'), ZeroOrOne(Separated(Terms.Char(','), member)), Terms.Char('}'))
    .Then<JsonValue>(static members => new JsonObject(members ?? []));

var jsonArray = Between(Terms.Char('['), ZeroOrOne(Separated(Terms.Char(','), json)), Terms.Char(']'))
    .Then<JsonValue>(static items => new JsonArray(items ?? []));

json.Parser = jsonObject
    .Or(jsonArray)
    .Or(jsonString.Then<JsonValue>(static text => new JsonString(text)))
    .Or(jsonNumber)
    .Or(jsonLiteral);

var parser = json.AndSkip(ZeroOrOne(Literals.WhiteSpace(includeNewLines: true))).Eof();
var success = parser.TryParse(source, out var value);

Console.WriteLine("Sample 09: JSON");
Console.WriteLine($"Input: {source}");
Console.WriteLine($"Parsed: {success}");

if (!success || value is null)
{
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine($"Compact: {WriteCompact(value)}");
Console.WriteLine();
Console.WriteLine(WriteIndented(value, 0));
Console.WriteLine();
Console.WriteLine("The grammar is in grammars/json.ebnf. Terms skips the whitespace RFC 8259 allows between tokens.");

static string WriteCompact(JsonValue value) => value switch
{
    JsonObject obj => "{" + string.Join(",", obj.Members.Select(m => $"{Quote(m.Key)}:{WriteCompact(m.Value)}")) + "}",
    JsonArray array => "[" + string.Join(",", array.Items.Select(WriteCompact)) + "]",
    JsonString text => Quote(text.Value),
    JsonNumber number => number.Value.ToString(CultureInfo.InvariantCulture),
    JsonBoolean boolean => boolean.Value ? "true" : "false",
    JsonNull => "null",
    _ => throw new InvalidOperationException("Unsupported JSON value.")
};

static string WriteIndented(JsonValue value, int indent)
{
    var pad = new string(' ', indent * 2);
    var inner = new string(' ', (indent + 1) * 2);

    return value switch
    {
        JsonObject { Members.Count: > 0 } obj => "{\n"
            + string.Join(",\n", obj.Members.Select(m => $"{inner}{Quote(m.Key)}: {WriteIndented(m.Value, indent + 1)}"))
            + $"\n{pad}}}",
        JsonArray { Items.Count: > 0 } array => "[\n"
            + string.Join(",\n", array.Items.Select(item => inner + WriteIndented(item, indent + 1)))
            + $"\n{pad}]",
        _ => WriteCompact(value)
    };
}

static string Quote(string text)
{
    var builder = new StringBuilder("\"");

    foreach (var character in text)
    {
        builder.Append(character switch
        {
            '"' => "\\\"",
            '\\' => "\\\\",
            '\n' => "\\n",
            '\r' => "\\r",
            '\t' => "\\t",
            < ' ' => $"\\u{(int)character:x4}",
            _ => character.ToString()
        });
    }

    return builder.Append('"').ToString();
}

abstract record JsonValue;

sealed record JsonObject(IReadOnlyList<KeyValuePair<string, JsonValue>> Members) : JsonValue;

sealed record JsonArray(IReadOnlyList<JsonValue> Items) : JsonValue;

sealed record JsonString(string Value) : JsonValue;

sealed record JsonNumber(double Value) : JsonValue;

sealed record JsonBoolean(bool Value) : JsonValue;

sealed record JsonNull : JsonValue
{
    public static readonly JsonNull Instance = new();
}


