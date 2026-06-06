#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

Console.WriteLine("Sample 02: Separated identifiers");
Console.WriteLine();

var comma = Terms.Char(',');
var identifier = Terms.Identifier();

var identifierList = Separated(comma, identifier)
    .Then(static items => items.Select(static span => span.ToString()).ToArray())
    .Eof();

var validInputs = new[]
{
    "alpha,beta,gamma",
    "alpha, beta, gamma",
    "customer_id, order_id, total"
};

var invalidInputs = new[]
{
    "alpha,,beta",
    "1alpha,beta",
    "alpha,beta,"
};

PrintCases("Valid", identifierList, validInputs);
PrintCases("Invalid", identifierList, invalidInputs);

Console.WriteLine();
Console.WriteLine("Combinators used: Identifier, Char, Separated, Then, Eof.");

static void PrintCases(string title, Parser<string[]> parser, string[] inputs)
{
    Console.WriteLine(title + " inputs");

    foreach (var input in inputs)
    {
        var success = parser.TryParse(input, out var result);
        var rendered = success && result is not null ? string.Join(", ", result) : "<parse failed>";
        Console.WriteLine($"- {input} => {rendered}");
    }

    Console.WriteLine();
}