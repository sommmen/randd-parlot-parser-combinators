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

        var openBlockStart = openOrClosedBlockStart
            // TODO: was exploring `Between(Terms.Text("{"), Not(commentEnd)).Or(commentEnd)` to bound the attributes JSON.
            .And(AnyCharBefore(commentEnd, canBeEmpty: true, consumeDelimiter: true).Optional())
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

        var openBlock = openBlockStart
            .And(SkipWhiteSpace(AnyCharBefore(blockEnd, consumeDelimiter: false)).Optional())
            .And(blockEnd)
            .Then(c =>
            {
                if (c.Item1.Name != c.Item3.BlockName)
                {
                    throw new InvalidOperationException($"Block start '{c.Item1.Name}' does not match block end '{c.Item3.BlockName}'");
                }

                return new
                {
                    c.Item1.Name, 
                    c.Item1.IsOpen, 
                    c.Item1.Attributes, 
                    InnerHtml = c.Item2
                };
            });

        var closedBlock = openOrClosedBlockStart
            // Without the When, an open block's "-->" is skipped and the scan runs into a later block's "/-->".
            .And(AnyCharBefore(commentEndSelfClosing, canBeEmpty: true, consumeDelimiter: false)
                .When((_, span) => !span.Span.Contains("-->", StringComparison.Ordinal))
                .Optional())
            .AndSkip(commentEndSelfClosing)
            .Then(c => new
            {
                Name = c.Item1,
                IsOpen = false,
                Attributes = c.Item2,
                InnerHtml = (IReadOnlyList<TextSpan>) []
            });

        var blockSingle = closedBlock.Or(openBlock)
            .Then(c =>
            {
                var attributes = c.Attributes.Any()
                    ? c.Attributes[0].ToString()
                    : null;

                var innerHtml = c.InnerHtml.Any()
                    ? c.InnerHtml[0].ToString()!.Trim('\r', '\n')
                    : null;

                return new GutenbergParserBlock
                {
                    Name = c.Name.ToString()!,
                    Attributes = !string.IsNullOrWhiteSpace(attributes)
                        ? JObject.Parse(attributes)
                        : null,
                    InnerHTML = innerHtml,
                    Children = []
                };
            });

        var primary = new Deferred<GutenbergParserBlock>();
        

        Block = Literals.WhiteSpace(includeNewLines: true)
            .ZeroOrMany()
            .SkipAnd(blockSingle)
            .OneOrMany();
    }
}
