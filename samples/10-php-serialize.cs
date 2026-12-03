#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var source = args.Length > 0
    ? args[0]
    : "a:4:{s:4:\"name\";s:6:\"Parlot\";s:5:\"stars\";i:1500;s:7:\"ratings\";a:2:{i:0;d:4.5;i:1;d:5;}s:8:\"archived\";b:0;}";

var value = Deferred<PhpValue>();

var nullValue = Literals.Text("N;").Then<PhpValue>(static _ => PhpNull.Instance);

var boolValue = Literals.Text("b:")
    .SkipAnd(Literals.Char('0').Or(Literals.Char('1')))
    .AndSkip(Literals.Char(';'))
    .Then<PhpValue>(static digit => new PhpBool(digit == '1'));

var intValue = Literals.Text("i:")
    .SkipAnd(Literals.Integer(NumberOptions.AllowLeadingSign))
    .AndSkip(Literals.Char(';'))
    .Then<PhpValue>(static number => new PhpInt(number));

var floatNumber = Literals.Number<double>(NumberOptions.Float)
    .Or(Literals.Text("NAN").Then(static _ => double.NaN))
    .Or(Literals.Text("-INF").Then(static _ => double.NegativeInfinity))
    .Or(Literals.Text("INF").Then(static _ => double.PositiveInfinity));

var floatValue = Literals.Text("d:")
    .SkipAnd(floatNumber)
    .AndSkip(Literals.Char(';'))
    .Then<PhpValue>(static number => new PhpFloat(number));

// The length prefix decides how many characters the body has, so the body parser is chosen after reading it.
var phpString = Literals.Text("s:")
    .SkipAnd(Literals.Integer())
    .AndSkip(Literals.Text(":\""))
    .Switch(static (_, length) =>
    {
        // Negative or oversized lengths map to int.MaxValue instead of wrapping; no real input can satisfy it, so the parse fails.
        var size = length is < 0 or > int.MaxValue ? int.MaxValue : (int)length;
        return size == 0
            ? Always(string.Empty)
            : Literals.Pattern(static _ => true, size, size).Then(static span => span.ToString());
    })
    .AndSkip(Literals.Text("\";"));

var stringValue = phpString.Then<PhpValue>(static text => new PhpString(text));

var key = intValue.Or(stringValue);

var entry = key
    .And(value)
    .Then(static pair => KeyValuePair.Create(pair.Item1, pair.Item2));

// The count in "a:<count>:{" is checked after parsing, because the entries themselves end at the closing brace.
var arrayValue = Literals.Text("a:")
    .SkipAnd(Literals.Integer())
    .AndSkip(Literals.Text(":{"))
    .And(ZeroOrMany(entry))
    .AndSkip(Literals.Char('}'))
    .Then<PhpValue>(static pair => new PhpArray(pair.Item1, pair.Item2));

value.Parser = nullValue
    .Or(boolValue)
    .Or(intValue)
    .Or(floatValue)
    .Or(stringValue)
    .Or(arrayValue);

var parser = value.Eof();
var success = parser.TryParse(source, out var result);

Console.WriteLine("Sample 10: PHP serialize format");
Console.WriteLine($"Input: {source}");
Console.WriteLine($"Parsed: {success}");

if (!success || result is null)
{
    Environment.ExitCode = 1;
    return;
}

if (FindCountMismatch(result) is { } mismatch)
{
    Console.WriteLine($"Invalid: {mismatch}");
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine();
Print(result, 0);
Console.WriteLine();
Console.WriteLine("The grammar is in grammars/php-serialize.ebnf. WordPress stores options and post meta in this format.");
Console.WriteLine("String lengths count characters here; PHP counts bytes, so only ASCII input matches PHP exactly.");

static string? FindCountMismatch(PhpValue node)
{
    if (node is not PhpArray array)
    {
        return null;
    }

    if (array.DeclaredCount != array.Entries.Count)
    {
        return $"array declares {array.DeclaredCount} entries but contains {array.Entries.Count}";
    }

    return array.Entries.Select(entry => FindCountMismatch(entry.Value)).FirstOrDefault(static message => message is not null);
}

static void Print(PhpValue node, int depth)
{
    var pad = new string(' ', depth * 2);

    switch (node)
    {
        case PhpArray array:
            Console.WriteLine($"{pad}array({array.Entries.Count})");
            foreach (var entry in array.Entries)
            {
                Console.WriteLine($"{pad}  [{Describe(entry.Key)}] =>");
                Print(entry.Value, depth + 2);
            }

            break;
        default:
            Console.WriteLine($"{pad}{Describe(node)}");
            break;
    }
}

static string Describe(PhpValue node) => node switch
{
    PhpNull => "null",
    PhpBool boolean => $"bool({(boolean.Value ? "true" : "false")})",
    PhpInt number => $"int({number.Value.ToString(CultureInfo.InvariantCulture)})",
    PhpFloat number => $"float({number.Value.ToString(CultureInfo.InvariantCulture)})",
    PhpString text => $"string({text.Value.Length}) \"{text.Value}\"",
    PhpArray => "array",
    _ => throw new InvalidOperationException("Unsupported PHP value.")
};

abstract record PhpValue;

sealed record PhpNull : PhpValue
{
    public static readonly PhpNull Instance = new();
}

sealed record PhpBool(bool Value) : PhpValue;

sealed record PhpInt(long Value) : PhpValue;

sealed record PhpFloat(double Value) : PhpValue;

sealed record PhpString(string Value) : PhpValue;

sealed record PhpArray(long DeclaredCount, IReadOnlyList<KeyValuePair<PhpValue, PhpValue>> Entries) : PhpValue;
