#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var sample = "mode:fast retries:3 dryrun verbose trace";

var colon = Terms.Char(':');
var identifier = Terms.Identifier().Then(static span => span.ToString());

var key = identifier.WhenFollowedBy(colon);
var value = Terms.Text("fast")
    .Or(Terms.Text("slow"))
    .Or(Terms.Decimal().Then(static number => number.ToString(System.Globalization.CultureInfo.InvariantCulture)));

var setting = key
    .AndSkip(colon)
    .And(value)
    .Then(static tuple => (Directive)new SettingDirective(tuple.Item1, tuple.Item2));

var flag = identifier
    .WhenNotFollowedBy(colon)
    .Then<Directive>(static name => new FlagDirective(name));

var parser = OneOrMany(
        setting.Or(flag)
    )
    .Eof();

var success = parser.TryParse(sample, out var directives);

Console.WriteLine("Sample 05: Lookahead routing");
Console.WriteLine($"Input: {sample}");
Console.WriteLine($"Parsed: {success}");

if (!success || directives is null)
{
    Environment.ExitCode = 1;
    return;
}

foreach (var directive in directives)
{
    Console.WriteLine($"- {directive}");
}

Console.WriteLine();
Console.WriteLine("Lookahead lets the grammar inspect the next token boundary without consuming it.");
Console.WriteLine("- WhenFollowedBy(:) recognizes assignment keys.");
Console.WriteLine("- WhenNotFollowedBy(:) recognizes bare flags.");

abstract record Directive;

sealed record SettingDirective(string Name, string Value) : Directive
{
    public override string ToString() => $"setting {Name} = {Value}";
}

sealed record FlagDirective(string Name) : Directive
{
    public override string ToString() => $"flag {Name}";
}