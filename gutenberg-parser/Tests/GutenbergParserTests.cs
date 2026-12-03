using System.Text.RegularExpressions;
using GutenbergParsing.Tests.Data;

namespace GutenbergParsing.Tests;

public class GutenbergParserTests
{
    [Fact]
    public void Block_simple_open()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:paragraph -->
                            <p>Text goes here.</p>
                            <!-- /wp:paragraph -->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("paragraph", block.Name);
        Assert.Equal("<p>Text goes here.</p>", block.InnerHTML);
    }

    [Fact]
    public void Block_simple_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:divi/placeholder /-->	
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("divi/placeholder", block.Name);
        Assert.Null(block.InnerHTML);
        Assert.Empty(block.Children);
    }

    [Fact]
    public void Block_with_attributes_open()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:heading {"level":3} -->
                            <h3 class="wp-block-heading">My Title</h3>
                            <!-- /wp:heading -->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("heading", block.Name);
        Assert.NotNull(block.Attributes);
        Assert.Equal(3, block.Attributes.Value<int>("level"));
        Assert.Equal("<h3 class=\"wp-block-heading\">My Title</h3>", block.InnerHTML);
    }

    [Fact]
    public void Block_with_attributes_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:acf/share-buttons {"name":"acf/share-buttons","align":"wide","mode":"auto"} /-->	
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("acf/share-buttons", block.Name);
        Assert.NotNull(block.Attributes);
        Assert.Equal("acf/share-buttons", block.Attributes.Value<string>("name"));
        Assert.Equal("wide", block.Attributes.Value<string>("align"));
        Assert.Equal("auto", block.Attributes.Value<string>("mode"));
        Assert.Null(block.InnerHTML);
    }

    [Fact]
    public void Block_WatIsOntspiegeldPlexiglas()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        var expectedNames = Regex.Matches(TestData.WatIsOntspiegeldPlexiglas, @"<!-- wp:(\S+)")
            .Select(m => m.Groups[1].Value)
            .ToList();

        // Act
        var result = parser.TryParse(TestData.WatIsOntspiegeldPlexiglas, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(expectedNames, blocks.Select(b => b.Name));
        var carousel = Assert.Single(blocks, b => b.Name == "acf/image-carousel");
        Assert.Equal("wide", carousel.Attributes?.Value<string>("align"));
        Assert.Null(carousel.InnerHTML);
    }

    [Fact]
    public void Block_multi_open()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:paragraph -->
                            <p>First text goes here.</p>
                            <!-- /wp:paragraph -->

                            <!-- wp:paragraph -->
                            <p>Second text goes here.</p>
                            <!-- /wp:paragraph -->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(2, blocks.Count);
    }


    [Fact]
    public void Block_multi_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:divi/placeholder /-->
                            <!-- wp:divi/placeholder /-->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(2, blocks.Count);
    }

    [Fact]
    public void Block_multi_open_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:paragraph -->
                            <p>First text goes here.</p>
                            <!-- /wp:paragraph -->

                            <!-- wp:divi/placeholder /-->	
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(2, blocks.Count);
    }

    [Fact]
    public void Block_with_nested_object_attributes_open()
    {
        const string data = """
                            <!-- wp:group {"style":{"spacing":{"padding":"1rem"}}} -->
                            <div>Text</div>
                            <!-- /wp:group -->
                            """;

        var result = GutenbergParser.Block.TryParse(data, out var blocks);

        Assert.True(result, "Parsing block");
        var block = Assert.Single(blocks!);
        Assert.Equal("1rem", block.Attributes?["style"]?["spacing"]?.Value<string>("padding"));
        Assert.Equal("<div>Text</div>", block.InnerHTML);
    }

    [Fact]
    public void Block_with_nested_object_attributes_closed_followed_by_open_block()
    {
        const string data = """
                            <!-- wp:acf/hero {"data":{"title":"A","size":{"w":1}}} /-->
                            <!-- wp:paragraph -->
                            <p>Text</p>
                            <!-- /wp:paragraph -->
                            """;

        var result = GutenbergParser.Block.TryParse(data, out var blocks);

        Assert.True(result, "Parsing block");
        Assert.Equal(["acf/hero", "paragraph"], blocks!.Select(b => b.Name));
        Assert.Equal("A", blocks![0].Attributes?["data"]?.Value<string>("title"));
    }

    [Fact]
    public void Block_with_non_json_attributes_is_rejected()
    {
        const string data = """
                            <!-- wp:paragraph not-json -->
                            <p>Text</p>
                            <!-- /wp:paragraph -->
                            """;

        var result = GutenbergParser.Block.TryParse(data, out _);

        Assert.False(result);
    }

    [Fact]
    public void Block_with_comment_end_inside_attribute_string()
    {
        const string data = """
                            <!-- wp:acf/note {"text":"a --> b"} /-->
                            """;

        var result = GutenbergParser.Block.TryParse(data, out var blocks);

        Assert.True(result, "Parsing block");
        Assert.Equal("a --> b", Assert.Single(blocks!).Attributes?.Value<string>("text"));
    }

    [Fact]
    public void Block_nested_children()
    {
        const string data = """
                            <!-- wp:group {"align":"wide"} -->
                            <div class="wp-block-group">
                            <!-- wp:paragraph -->
                            <p>First</p>
                            <!-- /wp:paragraph -->
                            <!-- wp:divi/placeholder /-->
                            </div>
                            <!-- /wp:group -->
                            """;

        var result = GutenbergParser.Block.TryParse(data, out var blocks);

        Assert.True(result, "Parsing block");
        var group = Assert.Single(blocks!);
        Assert.Equal("group", group.Name);
        Assert.Equal("wide", group.Attributes?.Value<string>("align"));
        Assert.Equal(["paragraph", "divi/placeholder"], group.Children.Select(c => c.Name));
        Assert.Equal("<p>First</p>", group.Children[0].InnerHTML);
        Assert.Equal("<div class=\"wp-block-group\">\n</div>", group.InnerHTML);
    }

    [Fact]
    public void Block_nested_deeply()
    {
        const string data = """
                            <!-- wp:columns -->
                            <!-- wp:column -->
                            <!-- wp:paragraph -->
                            <p>Deep</p>
                            <!-- /wp:paragraph -->
                            <!-- /wp:column -->
                            <!-- /wp:columns -->
                            """;

        var result = GutenbergParser.Block.TryParse(data, out var blocks);

        Assert.True(result, "Parsing block");
        var columns = Assert.Single(blocks!);
        var column = Assert.Single(columns.Children);
        var paragraph = Assert.Single(column.Children);
        Assert.Equal("column", column.Name);
        Assert.Equal("<p>Deep</p>", paragraph.InnerHTML);
        Assert.Null(columns.InnerHTML);
    }

    [Fact]
    public void Block_nested_followed_by_sibling()
    {
        const string data = """
                            <!-- wp:group -->
                            <!-- wp:paragraph -->
                            <p>Inner</p>
                            <!-- /wp:paragraph -->
                            <!-- /wp:group -->
                            <!-- wp:paragraph -->
                            <p>Outer</p>
                            <!-- /wp:paragraph -->
                            """;

        var result = GutenbergParser.Block.TryParse(data, out var blocks);

        Assert.True(result, "Parsing block");
        Assert.Equal(["group", "paragraph"], blocks!.Select(b => b.Name));
        Assert.Single(blocks![0].Children);
        Assert.Empty(blocks![1].Children);
    }
}