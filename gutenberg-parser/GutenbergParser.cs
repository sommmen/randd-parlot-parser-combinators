using Newtonsoft.Json.Linq;
using Parlot;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

namespace GutenbergParsing;

public class GutenbergParserBlock
{
    public required string Name { get; set; }
    public JObject? Attributes { get; set; } = new();
    public string? InnerHTML { get; set; }
    public List<GutenbergParserBlock> Children { get; set; } = new();
}

/// <summary>
/// Parser for the data powering Gutenberg the WordPress block editor.
///
/// See: https://developer.wordpress.org/block-editor/explanations/architecture/data-flow/#delimiters-and-parsing-expression-grammar
/// See: https://wordpress.org/gutenberg/
/// See: https://github.com/sebastienros/fluid/blob/main/Fluid/FluidParser.cs
/// See: https://deanebarker.net/tech/fluid/parser-tags-blocks/
/// See: https://github.com/sebastienros/parlot/blob/main/docs/parsers.md
/// See: https://tyrrrz.me/blog/monadic-parser-combinators
/// </summary>
public static class GutenbergParser
{
    private sealed record BodyPart(string? Text, GutenbergParserBlock? Nested);

    private sealed record BlockParts(TextSpan Name, Option<string> Attributes, IReadOnlyList<BodyPart> Body);

    public static readonly Parser<IReadOnlyList<GutenbergParserBlock>> Block;

    static GutenbergParser()
    {
        var commentStart = Terms.Text("<!--").Named("comment-start");
        var commentEnd = Terms.Text("-->").Named("comment-end");
        var commentEndSelfClosing = Terms.Text("/-->").Named("comment-end-self-closing");
        //var commentEnded = SkipWhiteSpace(commentEnd).Or(SkipWhiteSpace(commentEndSelfClosing));

        var blockName = Literals.Identifier(extraPart: c => c is '/' or '-').Named("blockName");

        var openOrClosedBlockStart = commentStart
            .SkipAnd(Literals.WhiteSpace())
            .SkipAnd(Literals.Text("wp:")) // TODO use terms to auto skip whitespace
            .SkipAnd(blockName)
            .AndSkip(Literals.WhiteSpace());

        var jsonObject = Deferred<object?>();
        var jsonString = Literals.String(StringLiteralQuotes.Double);
        var jsonOther = Literals.Pattern(c => c is not ('{' or '}' or '"'));
        var jsonObjectBody = Literals.Char('{')
            .And(OneOf(jsonString.Then<object?>(_ => null), jsonOther.Then<object?>(_ => null), jsonObject).ZeroOrMany())
            .And(Literals.Char('}'))
            .Then<object?>(_ => null);
        jsonObject.Parser = jsonObjectBody;

        var attributes = Capture(jsonObject)
            .Then(c => c.ToString());

        var openBlockStart = openOrClosedBlockStart
            .And(attributes.Optional())
            .AndSkip(commentEnd)
            .Then(c => new
            {
                Name = c.Item1,
                Attributes = c.Item2,
                IsOpen = true
            });

        var blockEnd = commentStart
            .SkipAnd(Literals.WhiteSpace())
            .SkipAnd(Literals.Text("/wp:"))
            .SkipAnd(blockName)
            .AndSkip(Literals.WhiteSpace())
            .AndSkip(commentEnd)
            .Then(c => new
            {
                BlockName = c
            });

        var block = Deferred<GutenbergParserBlock>();

        var openOrSelfClosingDelimiter = openOrClosedBlockStart
            .And(attributes.Optional())
            .AndSkip(OneOf(commentEndSelfClosing, commentEnd));

        var anyDelimiter = OneOf(
            openOrSelfClosingDelimiter.Then(_ => true),
            blockEnd.Then(_ => true));

        var innerText = AnyCharBefore(anyDelimiter, consumeDelimiter: false)
            .Then(c => new BodyPart(c.ToString(), null));
        var innerBlock = block.Then(b => new BodyPart(null, b));
        var body = SkipWhiteSpace(OneOf(innerBlock, innerText)).ZeroOrMany();

        var openBlock = openBlockStart
            .And(body)
            .And(blockEnd)
            .Then(c =>
            {
                if (c.Item1.Name != c.Item3.BlockName)
                {
                    throw new InvalidOperationException($"Block start '{c.Item1.Name}' does not match block end '{c.Item3.BlockName}'");
                }

                return new BlockParts(c.Item1.Name, c.Item1.Attributes, c.Item2);
            });

        var closedBlock = openOrClosedBlockStart
            .And(attributes.Optional())
            .AndSkip(commentEndSelfClosing)
            .Then(c => new BlockParts(c.Item1, c.Item2, []));

        var blockSingle = closedBlock.Or(openBlock)
            .Then(c =>
            {
                var attributes = c.Attributes.HasValue
                    ? c.Attributes.Value
                    : null;

                var texts = c.Body
                    .Where(p => p.Text is not null)
                    .Select(p => p.Text!.Trim('\r', '\n'))
                    .Where(t => t.Length > 0)
                    .ToList();

                return new GutenbergParserBlock
                {
                    Name = c.Name.ToString()!,
                    Attributes = !string.IsNullOrWhiteSpace(attributes)
                        ? JObject.Parse(attributes)
                        : null,
                    InnerHTML = texts.Count > 0 ? string.Join("\n", texts) : null,
                    Children = c.Body
                        .Where(p => p.Nested is not null)
                        .Select(p => p.Nested!)
                        .ToList()
                };
            });

        block.Parser = blockSingle;
        Block = Literals.WhiteSpace(includeNewLines: true)
            .ZeroOrMany()
            .SkipAnd(block)
            .OneOrMany();
    }
}
