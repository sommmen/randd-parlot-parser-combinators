#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Globalization;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var parser = Terms.Identifier().Then(static span => span.ToString()).ElseError("Expected a setting name")
    .AndSkip(Terms.Char('=').ElseError("Expected '=' after the setting name"))
    .And(Terms.Decimal().ElseError("Expected a decimal value after '='"))
    .Then(static tuple => new Assignment(tuple.Item1, tuple.Item2))
    .Eof();

var cases = new[]
{
    "timeout = 2.5",
    "= 2.5",
    "timeout 2.5",
    "timeout ="
};

Console.WriteLine("Sample 07: ElseError diagnostics");

foreach (var input in cases)
{
    Console.WriteLine();
    Console.WriteLine($"Input: {input}");

    try
    {
        var assignment = parser.Parse(input);
        Console.WriteLine($"Parsed: {assignment.Name} = {assignment.Value.ToString(CultureInfo.InvariantCulture)}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

Console.WriteLine();
Console.WriteLine("ElseError keeps the grammar shape intact while making failures much more specific.");

readonly record struct Assignment(string Name, decimal Value);