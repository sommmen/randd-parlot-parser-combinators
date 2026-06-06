#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using Parlot;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

Console.WriteLine("Sample 01: Terms vs Literals");
Console.WriteLine();
Console.WriteLine("Terms skip configured whitespace before matching. Literals do not.");
Console.WriteLine();

var termParser = Terms.Text("let").Eof();
var literalParser = Literals.Text("let").Eof();

var inputs = new[]
{
    "let",
    " let",
    "\tlet",
    "  let  "
};

foreach (var input in inputs)
{
    Describe("Terms.Text(\"let\")", termParser, input);
    Describe("Literals.Text(\"let\")", literalParser, input);
    Console.WriteLine();
}

Console.WriteLine("Rule of thumb:");
Console.WriteLine("- Use Terms when whitespace should be skipped before tokens.");
Console.WriteLine("- Use Literals when the parser must match exactly at the current position.");

static void Describe(string name, Parser<string> parser, string input)
{
    var success = parser.TryParse(input, out var result);
    var renderedInput = input
        .Replace("\t", "\\t", StringComparison.Ordinal)
        .Replace(" ", "·", StringComparison.Ordinal);
    var renderedValue = success && result is not null ? result : "<parse failed>";

    Console.WriteLine($"{name,-28} | input='{renderedInput}' | success={success,-5} | value='{renderedValue}'");
}