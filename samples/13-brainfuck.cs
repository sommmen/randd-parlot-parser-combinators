#!/usr/bin/env dotnet

#:package Parlot@1.5.7

using System.Text;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var source = args.Length > 0
    ? args[0]
    : """
      Hello World, the classic program:
      ++++++++[>++++[>++>+++>+++>+<<<<-]>+>+>->>+[<]<-]>>.>---.+++++++..+++.>>.<-.<.+++.------.--------.>>+.>++.
      """;

// Every character that is not one of the eight commands is a comment, so it is treated as whitespace.
var comment = Capture(ZeroOrMany(Literals.NoneOf("+-<>[].,")));

var program = Deferred<IReadOnlyList<Op>>();

var increment = Terms.Char('+').Then<Op>(static _ => new Add(1));
var decrement = Terms.Char('-').Then<Op>(static _ => new Add(-1));
var moveRight = Terms.Char('>').Then<Op>(static _ => new Move(1));
var moveLeft = Terms.Char('<').Then<Op>(static _ => new Move(-1));
var output = Terms.Char('.').Then<Op>(static _ => new Output());
var input = Terms.Char(',').Then<Op>(static _ => new Input());

var loop = Between(Terms.Char('['), program, Terms.Char(']'))
    .Then<Op>(static body => new Loop(body));

var command = OneOf(increment, decrement, moveRight, moveLeft, output, input, loop);

program.Parser = ZeroOrMany(command)
    .Then<IReadOnlyList<Op>>(static ops => ops);

var parser = program
    .WithWhiteSpaceParser(comment)
    .Eof();

Console.WriteLine("Sample 13: Brainfuck interpreter");
Console.WriteLine();

if (!parser.TryParse(source, out var ops, out var error))
{
    Console.WriteLine($"Parse failed: {error?.Message ?? "unbalanced loop or unexpected input"}");
    Environment.ExitCode = 1;
    return;
}

var machine = new Machine(Console.In);
machine.Run(ops!);

Console.WriteLine();

abstract record Op;

sealed record Add(int Amount) : Op;

sealed record Move(int Offset) : Op;

sealed record Output : Op;

sealed record Input : Op;

sealed record Loop(IReadOnlyList<Op> Body) : Op;

sealed class Machine(TextReader reader)
{
    private readonly byte[] _tape = new byte[30_000];
    private int _pointer;

    public void Run(IReadOnlyList<Op> ops)
    {
        foreach (var op in ops)
        {
            switch (op)
            {
                case Add add:
                    _tape[_pointer] = unchecked((byte)(_tape[_pointer] + add.Amount));
                    break;
                case Move move:
                    _pointer = checked(_pointer + move.Offset);
                    if (_pointer < 0 || _pointer >= _tape.Length)
                    {
                        throw new InvalidOperationException($"The pointer left the tape at {_pointer}.");
                    }

                    break;
                case Output:
                    Console.Write((char)_tape[_pointer]);
                    break;
                case Input:
                    var next = reader.Read();
                    _tape[_pointer] = next < 0 ? (byte)0 : (byte)next;
                    break;
                case Loop loop:
                    while (_tape[_pointer] != 0)
                    {
                        Run(loop.Body);
                    }

                    break;
            }
        }
    }
}
