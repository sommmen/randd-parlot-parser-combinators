#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var sample = """
    # parser workshop settings
    retries = 3
    enabled = true
    endpoint = "https://api.example.test"
    timeout = 2.5
    """;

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

var identifier = Terms.Identifier().Then(static span => span.ToString());
var equals = Terms.Char('=');
var boolValue = Terms.Text("true").Then(static _ => ConfigValue.FromBool(true))
    .Or(Terms.Text("false").Then(static _ => ConfigValue.FromBool(false)));
var numberValue = Terms.Decimal().Then(static value => ConfigValue.FromDecimal(value));
var stringValue = Terms.String(StringLiteralQuotes.Double).Then(static span => ConfigValue.FromString(span.ToString()));

var value = boolValue
    .Or(numberValue)
    .Or(stringValue);

var assignment = identifier
    .AndSkip(equals)
    .And(value)
    .Then(static tuple => new Setting(tuple.Item1, tuple.Item2));

var parser = OneOrMany(assignment)
    .AndSkip(ZeroOrMany(Terms.WhiteSpace()))
    .WithWhiteSpaceParser(customWhitespace)
    .Eof();

var success = parser.TryParse(sample, out var settings);

Console.WriteLine("Sample 04: Config parser with comments");
Console.WriteLine();
Console.WriteLine(sample);
Console.WriteLine($"Parsed: {success}");

if (!success || settings is null)
{
    Environment.ExitCode = 1;
    return;
}

foreach (var setting in settings)
{
    Console.WriteLine($"- {setting.Key} = {setting.Value}");
}

Console.WriteLine();
Console.WriteLine("Combinators used: Identifier, Decimal, String, AndSkip, And, Then, OneOrMany, NoneOf, Capture, WithWhiteSpaceParser, Eof.");

readonly record struct Setting(string Key, ConfigValue Value);

readonly record struct ConfigValue(string Kind, object Value)
{
    public static ConfigValue FromBool(bool value) => new("bool", value);
    public static ConfigValue FromDecimal(decimal value) => new("decimal", value);
    public static ConfigValue FromString(string value) => new("string", value);

    public override string ToString() => Kind switch
    {
        "decimal" => Convert.ToDecimal(Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
        _ => Value.ToString() ?? string.Empty
    };
}